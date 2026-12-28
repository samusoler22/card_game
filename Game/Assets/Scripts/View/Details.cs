using System.Collections.Generic;
using CardGame.Core;

namespace CardGame.View
{
    /// <summary>Explicaciones completas de cartas y piezas, para el cartel que sale al pasar el mouse.</summary>
    public static class Details
    {
        public static string Card(CardDef c, Rules r)
        {
            var lines = new List<string> { $"Cuesta {c.Energy} de energía. Actúa en la fase {PhaseOf(c)}." };
            switch (c.Kind)
            {
                case CardKind.Attack:
                    lines.Add(Attack(c.Attack, "tu robot"));
                    lines.Add("Es un ataque extra: no reemplaza al ataque básico.");
                    break;
                case CardKind.Mine:
                    lines.Add($"La ponés en una casilla libre a {r.DeployRange} o menos de tu robot. Hace {c.Attack.Damage} de {Texts.Damage(c.Attack.Type)} a la primera unidad rival que la pise, sin frenarla.");
                    lines.Add("El rival la ve: puede rodearla o destruirla de un disparo.");
                    break;
                case CardKind.Troop:
                    Troop(lines, c.Troop, r);
                    break;
                default:
                    lines.Add(Support(c));
                    break;
            }
            return string.Join("\n\n", lines);
        }

        private static string PhaseOf(CardDef c) =>
            c.Kind == CardKind.Attack ? "5, Atacar: después de que todos se movieron"
            : c.Kind == CardKind.Support ? "2, Soporte: antes de moverse y atacar"
            : "3, Desplegar: antes de moverse";

        private static string Attack(AttackDef a, string from)
        {
            string defense = a.Type == DamageType.Ballistic ? "la armadura" : "el escudo";
            string cover = a.IgnoresObstacles ? ". Pasa por encima de los obstáculos" : " y sin obstáculos en medio";
            string text = $"Hace {a.Damage} de daño {(a.Type == DamageType.Ballistic ? "balístico" : "de energía")}. Lo reduce {defense} del objetivo, pero siempre hace al menos 1.\n\n";
            switch (a.Aim)
            {
                case Aim.Guided:
                    text += $"Guiado: sigue al objetivo aunque se mueva. Acierta si, después de moverse, queda a {a.Range} o menos de {from}{cover}.";
                    break;
                case Aim.Line:
                    text += $"Línea fija: elegís una dirección. Daña a todos los rivales en las {a.Range} casillas siguientes a donde termine {from}"
                        + (a.IgnoresObstacles ? ", por encima de los obstáculos." : " y se corta en un obstáculo.");
                    break;
                default:
                    text += $"{(a.Aim == Aim.Cross ? "Cruz fija: pega en la casilla elegida y en las 4 vecinas" : "Casilla fija: pega solo en la casilla elegida")}, esté quien esté. "
                        + $"No sigue al rival: apuntá adonde creas que va a terminar. La casilla tiene que quedar a {a.Range} o menos de {from}{cover}.";
                    break;
            }
            if (a.Penetration > 0) text += $"\n\nPenetración {a.Penetration}: ignora hasta {a.Penetration} de {defense}.";
            if (a.Push > 0) text += $"\n\nDespués del daño, empuja al objetivo {a.Push} casilla si la de atrás está libre.";
            return text;
        }

        private static void Troop(List<string> lines, TroopDef t, Rules r)
        {
            string stats = $"Vida {t.Hp}. " + (t.Move > 0 ? $"Se mueve {t.Move} por turno." : "No se mueve.");
            if (t.Armor > 0) stats += $" Armadura {t.Armor}: cada golpe balístico le hace {t.Armor} menos.";
            lines.Add(stats);
            lines.Add(Behaviour(t));
            if (t.Attack != null) lines.Add(Attack(t.Attack, "la tropa"));
            lines.Add($"La ponés a {r.DeployRange} casillas o menos de tu robot. Juega sola y empieza a actuar el turno siguiente. Máximo {r.MaxTroops} tropas.");
        }

        private static string Behaviour(TroopDef t)
        {
            if (t.AuraDamage > 0) return $"Tu robot y tus tropas a {t.AuraRange} casillas o menos hacen +{t.AuraDamage} de daño. No ataca.";
            switch (t.Behaviour)
            {
                case TroopBehaviour.HuntNearest: return "Avanza hacia el enemigo más cercano y le dispara.";
                case TroopBehaviour.HuntMain:
                    return (t.Move > 0 ? "Avanza hacia el robot rival. " : "") + "Si tiene a tiro al robot rival le dispara a él, aunque haya tropas más cerca. Si no, dispara a la unidad más cercana.";
                case TroopBehaviour.SeekDepot: return "Va al depósito amarillo libre más cercano y lo ocupa, para darte chatarra extra. No ataca.";
                case TroopBehaviour.FollowMain: return $"Sigue a tu robot. Cada turno repara {t.Repair} al aliado de al lado que más vida perdió. No ataca.";
                default: return t.Attack != null ? "Dispara al enemigo más cercano que tenga a tiro." : "Ocupa su casilla: nadie puede pasar, salvo saltando, y corta caminos.";
            }
        }

        private static string Support(CardDef c)
        {
            string turns = c.Turns > 1 ? $"este turno y {(c.Turns == 2 ? "el siguiente" : $"los {c.Turns - 1} siguientes")}" : "solo este turno";
            switch (c.Effect)
            {
                case SupportEffect.Move: return $"Tu robot puede moverse {c.Amount} casillas más, {turns}. Jugala antes de marcar el recorrido.";
                case SupportEffect.Armor: return $"Cada golpe balístico que reciba tu robot hace {c.Amount} menos (mínimo 1), {turns}. No sirve contra energía.";
                case SupportEffect.Shield: return $"Cada golpe de energía que reciba tu robot hace {c.Amount} menos (mínimo 1), {turns}. No sirve contra balístico.";
                case SupportEffect.Decoy: return $"Todos los ataques guiados contra tu robot fallan, {turns}. Los fijos (casilla, línea y cruz) le pegan igual.";
                case SupportEffect.Repair: return $"Tu robot recupera {c.Amount} de vida, sin pasar del máximo. Se aplica antes del daño de este turno.";
                case SupportEffect.Penetration: return $"Todos los ataques de tu robot, el básico y las cartas, ignoran {c.Amount} de armadura o escudo, {turns}. No sirve si el rival no tiene defensas.";
                case SupportEffect.Overdrive: return $"Tu ataque básico hace +{c.Amount} de daño, {turns}. No suma a las cartas de ataque.";
                case SupportEffect.TroopModule: return $"Elegí una tropa tuya que ya esté en la arena: gana +{c.Amount} de vida y +1 de daño para siempre. El daño solo cuenta si esa tropa ataca.";
                case SupportEffect.Corrosion: return $"Elegí un rival a {c.Range} casillas o menos: pierde {c.Amount} de armadura y {c.Amount} de escudo, {turns}. No sirve si no tiene defensas. La distancia se mide antes de moverse.";
                case SupportEffect.Interference: return $"Los ataques guiados del robot rival y de sus tropas tienen {c.Amount} menos de alcance, {turns}. Los fijos no cambian.";
                case SupportEffect.Emp: return $"Elegí un rival a {c.Range} casillas o menos: se mueve {c.Amount} casillas menos, {turns}. Ideal antes de un ataque fijo. Las Orugas lo resisten. La distancia se mide antes de moverse.";
                default: return "";
            }
        }

        public static string Piece(PieceDef p)
        {
            var lines = new List<string> { $"{Texts.Slot(p.Slot)}. Cuesta {p.Cost} de chatarra." };
            if (p.Attack != null) lines.Add("Reemplaza a tu ataque básico, que es gratis todos los turnos.\n\n" + Attack(p.Attack, "tu robot"));
            var effects = new List<string>();
            if (p.Armor > 0) effects.Add($"Armadura {p.Armor}: cada golpe balístico te hace {p.Armor} menos (mínimo 1).");
            if (p.Shield > 0) effects.Add($"Escudo {p.Shield}: cada golpe de energía te hace {p.Shield} menos (mínimo 1).");
            if (p.Repair > 0) effects.Add($"Recuperás {p.Repair} de vida por turno.");
            if (p.Move > 0) effects.Add($"Te movés {p.Move} casilla más por turno.");
            if (p.Steady) effects.Add("No te pueden empujar ni quitar movimiento.");
            if (p.Leaps) effects.Add("Pasás por encima de obstáculos, unidades y minas, pero no podés terminar el movimiento sobre un obstáculo ni una unidad.");
            if (effects.Count > 0) lines.Add(string.Join("\n", effects));
            lines.Add($"Se equipa al empezar el turno, así que ya sirve ese mismo turno. Una compra por turno. Si después la reemplazás, vuelve al hangar y te descuenta {p.Cost / 2} de la pieza nueva.");
            return string.Join("\n\n", lines);
        }

        public static string StockWeapon(AttackDef weapon) => "Tu ataque básico inicial. Es gratis todos los turnos.\n\n" + Attack(weapon, "tu robot");
    }
}
