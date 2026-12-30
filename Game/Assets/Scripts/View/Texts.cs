using System.Collections.Generic;
using CardGame.Core;

namespace CardGame.View
{
    /// <summary>Textos en español generados a partir de los números, para que nunca se desfasen.</summary>
    public static class Texts
    {
        public static readonly string[] Phases = { "Equipar", "Soporte", "Desplegar", "Mover", "Atacar", "Cierre" };

        public static string Slot(Slot slot) => slot == Core.Slot.Weapon ? "Arma" : slot == Core.Slot.Armor ? "Armadura" : "Piernas";
        public static string Damage(DamageType type) => type == DamageType.Ballistic ? Words.Ballistic : Words.Energy;

        public static string Attack(AttackDef a)
        {
            string aim = a.Aim == Aim.Guided ? "Guiado" : a.Aim == Aim.Line ? "Línea fija" : a.Aim == Aim.Cross ? "Cruz fija" : "Casilla fija";
            string text = $"{a.Damage} {Damage(a.Type)}\n{aim}, alcance {a.Range}";
            if (a.Penetration > 0) text += $"\nPenetración {a.Penetration}";
            if (a.IgnoresObstacles) text += "\nIgnora obstáculos";
            if (a.Push > 0) text += $"\nEmpuja {a.Push}";
            if (a.Pull > 0) text += $"\nAcerca {a.Pull}";
            if (a.Drain > 0) text += $"\nTe repara {a.Drain}";
            if (a.Charge > 0) text += $"\n+{a.Charge} si corriste";
            if (a.Braced > 0) text += $"\n+{a.Braced} si no te moviste";
            if (a.PerTroop > 0) text += $"\n+{a.PerTroop} por tropa tuya";
            if (a.Hoard > 0) text += $"\nHasta +{a.Hoard} por chatarra guardada";
            if (a.Corrode > 0) text += $"\nCorroe {a.Corrode}";
            if (a.Slow > 0) text += $"\nFrena {a.Slow}";
            if (a.Finisher > 0) text += $"\n+{a.Finisher} si le queda media vida";
            return text;
        }

        public static string Piece(PieceDef p)
        {
            if (p.Attack != null) return Attack(p.Attack).Replace("\n", " · ");
            var parts = new List<string>();
            if (p.Armor > 0) parts.Add($"+{p.Armor} {Words.Armor}");
            if (p.Shield > 0) parts.Add($"+{p.Shield} {Words.Shield}");
            if (p.Move != 0) parts.Add($"{p.Move:+0;-0} movimiento");
            if (p.Damage > 0) parts.Add($"+{p.Damage} al ataque básico");
            if (p.DashDamage > 0) parts.Add($"+{p.DashDamage} al básico si corriste");
            if (p.StillDamage > 0) parts.Add($"+{p.StillDamage} al básico si no te moviste");
            if (p.Dash > 0) parts.Add($"+{p.Dash} defensas si corriste");
            if (p.Firm > 0) parts.Add($"+{p.Firm} defensas si no te moviste");
            if (p.LastStand > 0) parts.Add($"+{p.LastStand} defensas a media vida");
            if (p.Escort > 0) parts.Add(p.Escort == 1 ? "+1 defensas con una tropa" : $"+1 defensas por tropa, hasta {p.Escort}");
            if (p.Hoard > 0) parts.Add($"hasta +{p.Hoard} defensas por chatarra guardada");
            if (p.Soak > 0) parts.Add($"absorbe {p.Soak} del golpe más fuerte");
            if (p.Thorns > 0) parts.Add($"devuelve {p.Thorns} por ataque");
            if (p.Income > 0) parts.Add($"+{p.Income} chatarra por turno");
            if (p.Energy > 0) parts.Add($"+{p.Energy} energía por turno");
            if (p.Deploy > 0) parts.Add($"despliega a +{p.Deploy}");
            if (p.MineProof) parts.Add("inmune a minas");
            if (p.Repair > 0) parts.Add($"repara {p.Repair} por turno");
            if (p.Steady) parts.Add("inmune a empujes y frenos");
            if (p.Leaps) parts.Add("salta obstáculos y unidades");
            string text = string.Join(" · ", parts);
            return text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);
        }

        public static string Tier(Tier tier) => tier == Core.Tier.Elite ? "Élite" : tier == Core.Tier.Advanced ? "Avanzada" : "Básica";

        /// <summary>Lo que gana una pieza con esos niveles.</summary>
        public static string Upgrade(PieceUpgrade u, int levels = 1)
        {
            var parts = new List<string>();
            if (u.Damage > 0) parts.Add($"+{u.Damage * levels} de daño");
            if (u.Armor > 0) parts.Add($"+{u.Armor * levels} de {Words.Armor}");
            if (u.Shield > 0) parts.Add($"+{u.Shield * levels} de {Words.Shield}");
            if (u.Move > 0) parts.Add($"+{u.Move * levels} de movimiento");
            return string.Join(" y ", parts);
        }

        public static string Passive(MainDef main, Rules r)
        {
            switch (main.Passive)
            {
                case Core.Passive.Trail: return $"Estela: si recorre {r.TrailSteps}+ casillas, el golpe más fuerte le hace {r.TrailReduction} menos.";
                case Core.Passive.Anchor: return $"Anclaje: si no se mueve, +{r.AnchorArmor} {Words.Armor} y +{r.AnchorShield} {Words.Shield}.";
                case Core.Passive.Sight: return $"Mira: sus ataques a {r.SightRange}+ casillas hacen +{r.SightDamage} de daño.";
                case Core.Passive.Ram: return $"Embestida: si recorre {r.RamSteps}+ casillas, sus ataques a rivales pegados hacen +{r.RamDamage} de daño.";
                case Core.Passive.Swarm: return $"Colonia: despliega {r.SwarmRange} casilla más lejos y sus tropas tienen +{r.SwarmHp} de vida.";
                case Core.Passive.Duality: return $"Dualidad: un turno en Defensa (+{r.DualGuard} {Words.Armor} y {Words.Shield}, -{r.DualCalm} de daño) y el siguiente en Ataque (+{r.DualDamage} de daño).";
                case Core.Passive.Flight: return $"Vuelo rasante: un turno es avión (+{r.FlightMove} movimiento, pasa sobre todo) y el siguiente francotirador (+{r.SniperRange} de alcance, +{r.SniperDamage} de daño, -{r.SniperBrake} movimiento).";
                case Core.Passive.Dive: return $"Inmersión: si no ataca, se sumerge y los ataques guiados fallan. Al turno siguiente sale con un torpedo: +{r.TorpedoDamage} al ataque básico.";
                case Core.Passive.Reap: return $"Cosecha: lo que golpea y queda con {r.ReapLimit} de vida o menos, cae. Repara {r.ReapRepair} por cada unidad destruida, tuya o rival.";
                case Core.Passive.Bite: return $"Dentellada: al moverse muerde a cada rival que roza: {r.BiteDamage} de daño {Words.Ballistic}, una vez por turno.";
                case Core.Passive.Rebirth: return $"Renacer: la primera vez que cae, vuelve con {r.RebirthHp} de vida y hace {r.RebirthDamage} de {Words.Energy} a los rivales pegados.";
                case Core.Passive.Pounce: return $"Zarpazo: si su ataque básico golpea a {r.PounceRange} casillas o menos, salta al lado y lo frena {r.PounceSlow} el turno siguiente.";
                case Core.Passive.Web: return $"Telaraña: al moverse deja un Cepo donde estaba. Hasta {r.WebLimit} a la vez.";
                case Core.Passive.Gravity: return $"Gravedad: después de que todos se mueven, acerca 1 casilla a los rivales que estén a {r.GravityRange} o menos.";
                case Core.Passive.Echo: return $"Repetición: {(r.EchoTurns == 2 ? "en los turnos pares" : $"cada {r.EchoTurns} turnos")}, su primera carta de ataque se dispara dos veces.";
                case Core.Passive.Salvage: return $"Taller: cada pieza le cuesta {r.SalvageDiscount} menos de chatarra, y puede comprar o mejorar hasta {r.SalvageBuys} por turno.";
                default: return "";
            }
        }

        /// <summary>Modo actual de un robot de dos formas, o nulo.</summary>
        public static string Form(MatchState state, Unit unit) => Form(unit, Stats.SecondForm(state, unit));

        private static string Form(Unit unit, bool second)
        {
            if (Stats.HasPassive(unit, Core.Passive.Duality)) return second ? "Modo Ataque" : "Modo Defensa";
            return Stats.HasPassive(unit, Core.Passive.Flight) ? second ? "Francotirador" : "En vuelo" : null;
        }

        /// <summary>En qué anda la habilidad del robot este turno, o nulo si no cambia.</summary>
        public static string Status(MatchState state, Unit unit)
        {
            if (Stats.HasForms(unit)) return $"Ahora: {Form(state, unit)} · Después: {Form(unit, !Stats.SecondForm(state, unit))}";
            if (Stats.HasPassive(unit, Core.Passive.Rebirth)) return unit.Reborn ? "Ya renació" : "Renacer disponible";
            if (Stats.HasPassive(unit, Core.Passive.Echo)) return Stats.Echoes(state, unit) ? "Este turno repite" : null;
            if (Stats.HasPassive(unit, Core.Passive.Dive)) return Stats.CanSubmerge(unit) ? "Puede sumergirse" : "En la superficie";
            return null;
        }

        public static string Card(CardDef c)
        {
            switch (c.Kind)
            {
                case CardKind.Attack: return Attack(c.Attack);
                case CardKind.Mine: return $"Se despliega. {c.Attack.Damage} {Damage(c.Attack.Type)} al rival que la pise{(c.Attack.Stops ? " y lo frena" : "")}";
                case CardKind.Troop: return Troop(c.Troop);
            }
            string turns = c.Turns > 1 ? $" por {c.Turns} turnos" : " este turno";
            switch (c.Effect)
            {
                case SupportEffect.Move: return $"+{c.Amount} movimiento{turns}";
                case SupportEffect.Armor: return $"+{c.Amount} {Words.Armor}{turns}";
                case SupportEffect.Shield: return $"+{c.Amount} {Words.Shield}{turns}";
                case SupportEffect.Decoy: return $"Los ataques guiados a tu robot fallan{turns}";
                case SupportEffect.Repair: return $"Repara {c.Amount} a tu robot";
                case SupportEffect.Penetration: return $"+{c.Amount} penetración{turns}";
                case SupportEffect.Overdrive: return $"+{c.Amount} al ataque básico{turns}";
                case SupportEffect.TroopModule: return $"Una tropa tuya: +{c.Amount} vida y +1 daño";
                case SupportEffect.Corrosion: return $"Rival a {c.Range}: -{c.Amount} {Words.Armor} y {Words.Shield}{turns}";
                case SupportEffect.Interference: return $"Guiados rivales: -{c.Amount} alcance{turns}";
                case SupportEffect.Emp: return $"Rival a {c.Range}: -{c.Amount} movimiento{turns}";
                case SupportEffect.Fortify: return $"+{c.Amount} {Words.Armor} y {Words.Shield}{turns}";
                case SupportEffect.FieldRepair: return $"Repara {c.Amount} a tu robot y a cada tropa tuya";
                case SupportEffect.Recycle: return $"Ganás {c.Amount} de chatarra";
                case SupportEffect.Supplies: return $"Robás {c.Amount} cartas";
                case SupportEffect.Stabilize: return $"Inmune a empujes y frenos, +{c.Amount} {Words.Armor}{turns}";
                case SupportEffect.Rally: return $"Tus tropas: +{c.Amount} daño{turns}";
                case SupportEffect.Thorns: return $"Cada golpe que recibas devuelve {c.Amount}{turns}";
                case SupportEffect.Sabotage: return $"Ataque básico rival: -{c.Amount} daño{turns}";
                case SupportEffect.Regen: return $"Repara {c.Amount} por turno, {c.Turns} turnos";
                default: return "";
            }
        }

        /// <summary>Lo que no se ve en los íconos de la carta. El detalle completo aparece al pasar el mouse.</summary>
        public static string CardBrief(CardDef c)
        {
            if (c.Kind == CardKind.Attack) return Attack(c.Attack).Substring(Attack(c.Attack).IndexOf('\n') + 1);
            if (c.Kind == CardKind.Mine) return c.Attack.Stops ? "Se despliega. Daña y frena al rival que la pise" : "Se despliega. Daña al rival que la pise";
            if (c.Kind != CardKind.Troop) return Card(c);
            var t = c.Troop;
            return (t.Move > 0 ? $"Mov {t.Move}" : "") + (t.Attack != null ? $"{(t.Move > 0 ? " · " : "")}Alcance {t.Attack.Range}" : "")
                + (t.Move > 0 || t.Attack != null ? "\n" : "") + Behaviour(t);
        }

        public static string Troop(TroopDef t)
        {
            string text = $"Vida {t.Hp} · Mov {t.Move}";
            if (t.Armor > 0) text += $" · {Words.ArmorTitle} {t.Armor}";
            if (t.Attack != null) text += $"\n{t.Attack.Damage} {Damage(t.Attack.Type)}, alcance {t.Attack.Range}" + (t.Attack.IgnoresObstacles ? "\nIgnora obstáculos" : "");
            return text + "\n" + Behaviour(t);
        }

        public static string Behaviour(TroopDef t)
        {
            if (t.AuraDamage > 0) return $"Aliados a {t.AuraRange}: +{t.AuraDamage} daño";
            if (t.AuraRange > 0)
            {
                string defenses = t.AuraArmor == t.AuraShield ? $"+{t.AuraArmor} {Words.Armor} y {Words.Shield}" : t.AuraArmor > 0 ? $"+{t.AuraArmor} {Words.Armor}" : $"+{t.AuraShield} {Words.Shield}";
                return $"Aliados a {t.AuraRange}: {defenses}";
            }
            if (t.Energy > 0) return $"+{t.Energy} de energía por turno";
            if (t.Explodes) return "Explota junto al más cercano";
            if (t.HitsAll) return "Ataca a todos los que alcance";
            switch (t.Behaviour)
            {
                case TroopBehaviour.HuntNearest: return "Ataca al más cercano";
                case TroopBehaviour.HuntMain: return t.Move > 0 ? "Persigue al robot rival" : "Inmóvil: prioriza al robot rival";
                case TroopBehaviour.SeekDepot: return t.Attack != null ? "Ocupa depósitos y ataca" : "Ocupa el depósito más cercano";
                case TroopBehaviour.FollowMain: return $"Sigue a tu robot y repara {t.Repair}";
                default: return t.Attack != null ? "Inmóvil: ataca al más cercano" : "Bloquea su casilla";
            }
        }

        public static string Kind(CardDef c)
        {
            if (c.Kind == CardKind.Troop) return "Tropa";
            if (c.Kind == CardKind.Attack || c.Kind == CardKind.Mine) return "Ataque";
            switch (c.Effect)
            {
                case SupportEffect.Corrosion:
                case SupportEffect.Interference:
                case SupportEffect.Sabotage:
                case SupportEffect.Emp: return "Debuff";
                case SupportEffect.Penetration:
                case SupportEffect.Overdrive:
                case SupportEffect.Recycle:
                case SupportEffect.Supplies:
                case SupportEffect.Rally:
                case SupportEffect.TroopModule: return "Buff";
                default: return "Defensa";
            }
        }

        public static string NameOf(Catalog catalog, string id)
        {
            if (id == null) return "";
            if (catalog.Cards.TryGetValue(id, out var card)) return card.Name;
            if (catalog.Pieces.TryGetValue(id, out var piece)) return piece.Name;
            if (catalog.Mains.TryGetValue(id, out var main)) return main.Name;
            switch (id)
            {
                case "arma_serie": return "Arma de serie";
                case "inmersion": return "Inmersión";
                case "cosecha": return "Cosecha";
                case "dentellada": return "Dentellada";
                case "renacer": return "Renacer";
                case "gravedad": return "Gravedad";
                case "zarpazo": return "Zarpazo";
                default: return id;
            }
        }

        /// <summary>Motivo de un fallo, para el registro.</summary>
        private static string Miss(GameEvent e, Catalog catalog)
        {
            string goal = e.TargetId != 0 ? "el objetivo" : "la casilla " + e.To;
            switch (e.Reason)
            {
                case MissReason.OutOfRange: return $"{goal} quedó a {e.Amount} casillas y alcanza {e.Reach}";
                case MissReason.Interference: return $"la Interferencia le acortó el alcance ({goal} quedó a {e.Amount} casillas)";
                case MissReason.Obstacle: return $"un obstáculo tapaba {goal}";
                case MissReason.Decoy: return "lo desvió un Señuelo";
                case MissReason.Submerged: return $"{goal} estaba sumergido";
                case MissReason.MineGone: return "la mina ya no estaba";
                default: return AttackOf(catalog, e.Ref).Aim == Aim.Line ? "no había rivales en la línea" : "no había rivales donde apuntó";
            }
        }

        /// <summary>Versión corta, para mostrar sobre el tablero.</summary>
        public static string ShortMiss(MissReason reason)
        {
            switch (reason)
            {
                case MissReason.OutOfRange: return "Falla: lejos";
                case MissReason.Interference: return "Falla: Interferencia";
                case MissReason.Obstacle: return "Falla: tapado";
                case MissReason.Decoy: return "Falla: Señuelo";
                case MissReason.Submerged: return "Falla: sumergido";
                default: return "Falla: vacío";
            }
        }

        /// <summary>Ataque de una carta, tropa, pieza o el arma de serie, según su identificador. Nulo si daña sin atacar, como Espinas.</summary>
        public static AttackDef AttackOf(Catalog catalog, string id)
        {
            if (id == "arma_serie") return catalog.StockWeapon;
            if (catalog.Pieces.TryGetValue(id, out var piece)) return piece.Attack;
            return catalog.Cards[id].Attack ?? catalog.Cards[id].Troop?.Attack;
        }

        /// <summary>Línea del registro, o nulo si el evento no se cuenta.</summary>
        public static string Event(GameEvent e, Catalog catalog, System.Func<int, string> unit, int viewer)
        {
            string cause = NameOf(catalog, e.Ref);
            string who = e.Player == viewer ? "Vos" : "Rival";
            switch (e.Type)
            {
                case EventType.PieceEquipped: return $"{who}: equipa {cause}";
                case EventType.PieceUpgraded: return $"{who}: mejora {cause} a nivel {e.Amount}";
                case EventType.EffectApplied: return $"{who}: {cause} → {unit(e.TargetId)}";
                case EventType.EffectResisted: return $"{unit(e.TargetId)} resiste {cause}";
                case EventType.Repaired: return $"{unit(e.TargetId)} repara {e.Amount} ({cause})";
                case EventType.Deployed: return $"{who}: despliega {cause} en {e.To}";
                case EventType.DeployCancelled: return $"{who}: {cause} vuelve a la mano, choque en {e.To}";
                case EventType.MoveBlocked: return $"{unit(e.UnitId)} frena: {e.To} está bloqueada";
                case EventType.MineTriggered: return $"{unit(e.TargetId)} pisa una mina en {e.To}";
                case EventType.MineDestroyed: return $"{unit(e.UnitId)} destruye la mina de {e.To} ({cause})";
                case EventType.AttackMissed: return $"{unit(e.UnitId)} falla {cause}: {Miss(e, catalog)}";
                case EventType.Damaged: return $"{unit(e.TargetId)} recibe {e.Amount} ({cause})";
                case EventType.Pushed: return $"{unit(e.TargetId)} es desplazado a {e.To}{(e.Ref == null ? "" : $" ({cause})")}";
                case EventType.Reborn: return $"{unit(e.UnitId)} renace con {e.Amount} de vida";
                case EventType.Moved: return e.Ref == null ? null : $"{unit(e.UnitId)} salta a {e.To} ({cause})";
                case EventType.Overload: return $"Sobrecarga de la arena: {unit(e.TargetId)} pierde {e.Amount}";
                case EventType.Destroyed: return $"{unit(e.UnitId)} {(e.Amount > 0 ? "explota" : "destruido")}";
                case EventType.DepotControlled: return $"{who}: controla el depósito {e.To}";
                case EventType.ScrapGained: return $"{who}: +{e.Amount} de chatarra";
                case EventType.CardDrawn: return e.Player == viewer ? $"Robás {cause}" : null;
                default: return null;
            }
        }
    }
}
