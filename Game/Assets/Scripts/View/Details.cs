using System;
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
                    lines.Add(Attack(c.Attack, "tu robot", r));
                    lines.Add("Es un ataque extra: no reemplaza al ataque básico.");
                    break;
                case CardKind.Mine:
                    lines.Add($"La ponés en una casilla libre a {r.DeployRange} o menos de tu robot. Hace {c.Attack.Damage} de {Texts.Damage(c.Attack.Type)} a la primera unidad rival que la pise{(c.Attack.Stops ? " y la frena: ese turno no camina más" : ", sin frenarla")}.");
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

        private static string Attack(AttackDef a, string from, Rules r)
        {
            string defense = a.Type == DamageType.Ballistic ? "la " + Words.Armor : "el " + Words.Shield;
            string cover = a.IgnoresObstacles ? ". Pasa por encima de los obstáculos" : " y sin obstáculos en medio";
            string text = $"Hace {a.Damage} de daño {(a.Type == DamageType.Ballistic ? Words.Ballistic : "de " + Words.Energy)}. Lo reduce {defense} del objetivo, pero siempre hace al menos 1.\n\n";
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
            if (a.Pull > 0) text += $"\n\nDespués del daño, acerca al objetivo hasta {a.Pull} casillas en línea recta, mientras estén libres.";
            if (a.Drain > 0) text += $"\n\nSi acierta, tu robot recupera {a.Drain} de vida, sin pasar del máximo.";
            if (a.Charge > 0) text += $"\n\nSi ese turno recorriste {r.ChargeSteps} casillas o más, hace +{a.Charge} de daño.";
            if (a.Braced > 0) text += $"\n\nSi ese turno no te moviste, hace +{a.Braced} de daño.";
            if (a.PerTroop > 0) text += $"\n\nHace +{a.PerTroop} de daño por cada tropa tuya que haya en la arena.";
            if (a.Hoard > 0) text += $"\n\nHace +1 de daño por cada {r.HoardStep} de chatarra que tengas sin gastar, hasta +{a.Hoard}.";
            if (a.Corrode > 0) text += $"\n\nEl objetivo tiene {a.Corrode} menos de {Words.Armor} y de {Words.Shield} durante el turno siguiente.";
            if (a.Slow > 0) text += $"\n\nEl objetivo se mueve {a.Slow} casilla menos el turno siguiente. Las Orugas lo resisten.";
            if (a.Finisher > 0) text += $"\n\nSi al objetivo le queda la mitad de la vida o menos, hace +{a.Finisher} de daño.";
            return text;
        }

        private static void Troop(List<string> lines, TroopDef t, Rules r)
        {
            string stats = $"Vida {t.Hp}. " + (t.Move > 0 ? $"Se mueve {t.Move} por turno." : "No se mueve.");
            if (t.Armor > 0) stats += $" {Words.ArmorTitle} {t.Armor}: cada golpe {Words.Ballistic} le hace {t.Armor} menos.";
            lines.Add(stats);
            lines.Add(Behaviour(t));
            if (t.Attack != null) lines.Add(Attack(t.Attack, "la tropa", r));
            lines.Add($"La ponés a {r.DeployRange} casillas o menos de tu robot. Juega sola y empieza a actuar el turno siguiente. Máximo {r.MaxTroops} tropas.");
        }

        private static string Behaviour(TroopDef t)
        {
            if (t.AuraDamage > 0) return $"Tu robot y tus tropas a {t.AuraRange} casillas o menos hacen +{t.AuraDamage} de daño. No ataca.";
            if (t.AuraRange > 0)
            {
                string defenses = t.AuraArmor > 0 && t.AuraShield > 0 ? $"+{t.AuraArmor} de {Words.Armor} y +{t.AuraShield} de {Words.Shield}" : t.AuraArmor > 0 ? $"+{t.AuraArmor} de {Words.Armor}" : $"+{t.AuraShield} de {Words.Shield}";
                return $"{(t.Behaviour == TroopBehaviour.FollowMain ? "Sigue a tu robot. " : "")}Tu robot y tus otras tropas a {t.AuraRange} {(t.AuraRange == 1 ? "casilla" : "casillas o menos")} tienen {defenses}. No ataca.";
            }
            if (t.Energy > 0) return $"Mientras siga en pie te da +{t.Energy} de energía por turno, sin pasar del máximo. No ataca.";
            if (t.Explodes) return "Corre hacia el enemigo más cercano y explota al quedar pegado: daña a todos los rivales de al lado y se destruye. El rival no cobra chatarra por esa baja.";
            if (t.HitsAll) return "Cada turno le pega a todos los enemigos que alcance, no a uno solo.";
            switch (t.Behaviour)
            {
                case TroopBehaviour.HuntNearest: return "Avanza hacia el enemigo más cercano y le dispara.";
                case TroopBehaviour.HuntMain:
                    return (t.Move > 0 ? "Avanza hacia el robot rival. " : "") + "Si tiene a tiro al robot rival le dispara a él, aunque haya tropas más cerca. Si no, dispara a la unidad más cercana.";
                case TroopBehaviour.SeekDepot: return "Va al depósito amarillo libre más cercano y lo ocupa, para darte chatarra extra. " + (t.Attack != null ? "Dispara al enemigo más cercano que tenga a tiro." : "No ataca.");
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
                case SupportEffect.Armor: return $"Cada golpe {Words.Ballistic} que reciba tu robot hace {c.Amount} menos (mínimo 1), {turns}. No sirve contra {Words.Energy}.";
                case SupportEffect.Shield: return $"Cada golpe de {Words.Energy} que reciba tu robot hace {c.Amount} menos (mínimo 1), {turns}. No sirve contra {Words.Ballistic}.";
                case SupportEffect.Decoy: return $"Todos los ataques guiados contra tu robot fallan, {turns}. Los fijos (casilla, línea y cruz) le pegan igual.";
                case SupportEffect.Repair: return $"Tu robot recupera {c.Amount} de vida, sin pasar del máximo. Se aplica antes del daño de este turno.";
                case SupportEffect.Penetration: return $"Todos los ataques de tu robot, el básico y las cartas, ignoran {c.Amount} de {Words.Armor} o {Words.Shield}, {turns}. No sirve si el rival no tiene defensas.";
                case SupportEffect.Overdrive: return $"Tu ataque básico hace +{c.Amount} de daño, {turns}. No suma a las cartas de ataque.";
                case SupportEffect.TroopModule: return $"Elegí una tropa tuya que ya esté en la arena: gana +{c.Amount} de vida y +1 de daño para siempre. El daño solo cuenta si esa tropa ataca.";
                case SupportEffect.Corrosion: return $"Elegí un rival a {c.Range} casillas o menos: pierde {c.Amount} de {Words.Armor} y {c.Amount} de {Words.Shield}, {turns}. No sirve si no tiene defensas. La distancia se mide antes de moverse.";
                case SupportEffect.Interference: return $"Los ataques guiados del robot rival y de sus tropas tienen {c.Amount} menos de alcance, {turns}. Los fijos no cambian.";
                case SupportEffect.Emp: return $"Elegí un rival a {c.Range} casillas o menos: se mueve {c.Amount} casillas menos, {turns}. Ideal antes de un ataque fijo. Lo resisten los Estabilizadores y las piernas que no se frenan, como las Orugas. La distancia se mide antes de moverse.";
                case SupportEffect.Fortify: return $"Cada golpe que reciba tu robot, {Words.Ballistic} o de {Words.Energy}, hace {c.Amount} menos (mínimo 1), {turns}.";
                case SupportEffect.FieldRepair: return $"Tu robot y cada una de tus tropas en la arena recuperan {c.Amount} de vida, sin pasar del máximo. Se aplica antes del daño de este turno.";
                case SupportEffect.Recycle: return $"Ganás {c.Amount} de chatarra. Podés gastarla desde el turno siguiente, porque las piezas se compran antes de esta fase.";
                case SupportEffect.Supplies: return $"Robás {c.Amount} cartas ahora mismo, además de la de fin de turno. Podés jugarlas desde el turno siguiente.";
                case SupportEffect.Stabilize: return $"A tu robot no lo pueden empujar, arrastrar ni quitarle movimiento, y tiene +{c.Amount} de {Words.Armor}, {turns}. Se aplica antes que las demás cartas, así que siempre resiste un Pulso EMP.";
                case SupportEffect.Rally: return $"Todas tus tropas que ataquen hacen +{c.Amount} de daño, {turns}. No cuenta para las que despliegues ahora, porque actúan recién el turno siguiente.";
                case SupportEffect.Thorns: return $"Cada vez que un ataque le pegue a tu robot, quien lo hizo recibe {c.Amount} de daño que ninguna defensa reduce, {turns}. Las minas no cuentan.";
                case SupportEffect.Sabotage: return $"El ataque básico del robot rival hace {c.Amount} menos de daño (mínimo 1), {turns}. Sus cartas y tropas no cambian.";
                case SupportEffect.Regen: return $"Tu robot recupera {c.Amount} de vida por turno, {turns}, sin pasar del máximo.";
                default: return "";
            }
        }

        public static string Piece(PieceDef p, Rules r)
        {
            var lines = new List<string> { $"{Texts.Slot(p.Slot)}, categoría {Texts.Tier(p.Tier)}. Cuesta {p.Cost} de chatarra." };
            if (p.Attack != null) lines.Add("Reemplaza a tu ataque básico, que es gratis todos los turnos.\n\n" + Attack(p.Attack, "tu robot", r));
            var effects = new List<string>();
            if (p.Armor > 0) effects.Add($"{Words.ArmorTitle} {p.Armor}: cada golpe {Words.Ballistic} te hace {p.Armor} menos (mínimo 1).");
            if (p.Shield > 0) effects.Add($"{Words.ShieldTitle} {p.Shield}: cada golpe de {Words.Energy} te hace {p.Shield} menos (mínimo 1).");
            if (p.Repair > 0) effects.Add($"Recuperás {p.Repair} de vida por turno.");
            if (p.Move != 0) effects.Add($"Te movés {(Math.Abs(p.Move) == 1 ? "1 casilla" : Math.Abs(p.Move) + " casillas")} {(p.Move > 0 ? "más" : "menos")} por turno.");
            if (p.Damage > 0) effects.Add($"Tu ataque básico hace {p.Damage} más.");
            if (p.DashDamage > 0) effects.Add($"Si recorriste {r.ChargeSteps} casillas o más, tu ataque básico hace {p.DashDamage} más.");
            if (p.StillDamage > 0) effects.Add($"Si no te moviste, tu ataque básico hace {p.StillDamage} más.");
            if (p.Dash > 0) effects.Add($"Si recorriste {r.ChargeSteps} casillas o más, tenés +{p.Dash} de {Words.Armor} y {Words.Shield} ese turno.");
            if (p.Firm > 0) effects.Add($"Si no te moviste, tenés +{p.Firm} de {Words.Armor} y {Words.Shield} ese turno.");
            if (p.LastStand > 0) effects.Add($"Con media vida o menos, tenés +{p.LastStand} de {Words.Armor} y {Words.Shield}.");
            if (p.Escort > 0) effects.Add($"+1 de {Words.Armor} y {Words.Shield} por cada tropa tuya en la arena, hasta +{p.Escort}.");
            if (p.Hoard > 0) effects.Add($"+1 de {Words.Armor} y {Words.Shield} por cada {r.GuardStep} de chatarra sin gastar, hasta +{p.Hoard}.");
            if (p.Soak > 0) effects.Add($"El ataque más fuerte que recibas cada turno te hace {p.Soak} menos (mínimo 1).");
            if (p.Thorns > 0) effects.Add($"Quien te ataca recibe {p.Thorns} de daño por cada golpe. Sus defensas no lo reducen.");
            if (p.Income > 0) effects.Add($"Ganás {p.Income} de chatarra más por turno.");
            if (p.Energy > 0) effects.Add($"Tenés {p.Energy} de energía más por turno, sin pasar de {r.MaxEnergy}.");
            if (p.Deploy > 0) effects.Add($"Desplegás tropas y minas {p.Deploy} casilla más lejos.");
            if (p.MineProof) effects.Add("Las minas rivales que pisás se rompen sin dañarte ni frenarte.");
            if (p.Steady) effects.Add("No te pueden empujar ni quitar movimiento.");
            if (p.Leaps) effects.Add("Pasás por encima de obstáculos, unidades y minas, pero no podés terminar el movimiento sobre un obstáculo ni una unidad.");
            if (effects.Count > 0) lines.Add(string.Join("\n", effects));
            lines.Add($"Se equipa al empezar el turno, así que ya sirve ese mismo turno. Una compra o mejora por turno. Si después la reemplazás, vuelve al hangar y te descuenta {p.Cost / 2} de la pieza nueva.");
            if (p.Upgrade.MaxLevel > 0)
            {
                var costs = new List<string>();
                for (int level = 0; level < p.Upgrade.MaxLevel; level++) costs.Add((r.UpgradeCost + r.UpgradeStep * level).ToString());
                lines.Add($"Mejora: puesta, podés subirla {(p.Upgrade.MaxLevel == 1 ? "1 nivel" : $"hasta {p.Upgrade.MaxLevel} niveles")} por {string.Join(" y ", costs)} de chatarra. Cada nivel da {Texts.Upgrade(p.Upgrade)}, y queda en la pieza aunque la cambies.");
            }
            return string.Join("\n\n", lines);
        }

        public static string StockWeapon(AttackDef weapon, Rules r) => "Tu ataque básico inicial. Es gratis todos los turnos.\n\n" + Attack(weapon, "tu robot", r);
    }
}
