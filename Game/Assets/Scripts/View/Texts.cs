using System.Collections.Generic;
using CardGame.Core;

namespace CardGame.View
{
    /// <summary>Textos en español generados a partir de los números, para que nunca se desfasen.</summary>
    public static class Texts
    {
        public static readonly string[] Phases = { "Equipar", "Soporte", "Desplegar", "Mover", "Atacar", "Cierre" };

        public static string Slot(Slot slot) => slot == Core.Slot.Weapon ? "Arma" : slot == Core.Slot.Armor ? "Armadura" : "Piernas";
        public static string Damage(DamageType type) => type == DamageType.Ballistic ? "balístico" : "energía";

        public static string Attack(AttackDef a)
        {
            string aim = a.Aim == Aim.Guided ? "Guiado" : a.Aim == Aim.Line ? "Línea fija" : a.Aim == Aim.Cross ? "Cruz fija" : "Casilla fija";
            string text = $"{a.Damage} {Damage(a.Type)}\n{aim}, alcance {a.Range}";
            if (a.Penetration > 0) text += $"\nPenetración {a.Penetration}";
            if (a.IgnoresObstacles) text += "\nIgnora obstáculos";
            if (a.Push > 0) text += $"\nEmpuja {a.Push}";
            return text;
        }

        public static string Piece(PieceDef p)
        {
            if (p.Attack != null) return Attack(p.Attack).Replace("\n", " · ");
            var parts = new List<string>();
            if (p.Armor > 0) parts.Add($"+{p.Armor} armadura");
            if (p.Shield > 0) parts.Add($"+{p.Shield} escudo");
            if (p.Move > 0) parts.Add($"+{p.Move} movimiento");
            if (p.Repair > 0) parts.Add($"repara {p.Repair} por turno");
            if (p.Steady) parts.Add("inmune a empujes y frenos");
            if (p.Leaps) parts.Add("salta obstáculos y unidades");
            return string.Join(" · ", parts);
        }

        public static string Passive(MainDef main, Rules r)
        {
            switch (main.Passive)
            {
                case Core.Passive.Trail: return $"Estela: si recorre {r.TrailSteps}+ casillas, el golpe más fuerte le hace {r.TrailReduction} menos.";
                case Core.Passive.Anchor: return $"Anclaje: si no se mueve, +{r.AnchorArmor} armadura y +{r.AnchorShield} escudo.";
                case Core.Passive.Sight: return $"Mira: sus ataques a {r.SightRange}+ casillas hacen +{r.SightDamage} de daño.";
                case Core.Passive.Ram: return $"Embestida: si recorre {r.RamSteps}+ casillas, sus ataques a rivales pegados hacen +{r.RamDamage} de daño.";
                case Core.Passive.Swarm: return $"Colonia: despliega {r.SwarmRange} casilla más lejos y sus tropas tienen +{r.SwarmHp} de vida.";
                case Core.Passive.Salvage: return $"Taller: cada pieza le cuesta {r.SalvageDiscount} menos de chatarra.";
                default: return "";
            }
        }

        public static string Card(CardDef c)
        {
            switch (c.Kind)
            {
                case CardKind.Attack: return Attack(c.Attack);
                case CardKind.Mine: return $"Se despliega. {c.Attack.Damage} {Damage(c.Attack.Type)} al rival que la pise";
                case CardKind.Troop: return Troop(c.Troop);
            }
            string turns = c.Turns > 1 ? $" por {c.Turns} turnos" : " este turno";
            switch (c.Effect)
            {
                case SupportEffect.Move: return $"+{c.Amount} movimiento{turns}";
                case SupportEffect.Armor: return $"+{c.Amount} armadura{turns}";
                case SupportEffect.Shield: return $"+{c.Amount} escudo{turns}";
                case SupportEffect.Decoy: return $"Los ataques guiados a tu robot fallan{turns}";
                case SupportEffect.Repair: return $"Repara {c.Amount} a tu robot";
                case SupportEffect.Penetration: return $"+{c.Amount} penetración{turns}";
                case SupportEffect.Overdrive: return $"+{c.Amount} al ataque básico{turns}";
                case SupportEffect.TroopModule: return $"Una tropa tuya: +{c.Amount} vida y +1 daño";
                case SupportEffect.Corrosion: return $"Rival a {c.Range}: -{c.Amount} armadura y escudo{turns}";
                case SupportEffect.Interference: return $"Guiados rivales: -{c.Amount} alcance{turns}";
                case SupportEffect.Emp: return $"Rival a {c.Range}: -{c.Amount} movimiento{turns}";
                default: return "";
            }
        }

        /// <summary>Lo que no se ve en los íconos de la carta. El detalle completo aparece al pasar el mouse.</summary>
        public static string CardBrief(CardDef c)
        {
            if (c.Kind == CardKind.Attack) return Attack(c.Attack).Substring(Attack(c.Attack).IndexOf('\n') + 1);
            if (c.Kind == CardKind.Mine) return "Se despliega. Daña al rival que la pise";
            if (c.Kind != CardKind.Troop) return Card(c);
            var t = c.Troop;
            return (t.Move > 0 ? $"Mov {t.Move}" : "") + (t.Attack != null ? $"{(t.Move > 0 ? " · " : "")}Alcance {t.Attack.Range}" : "")
                + (t.Move > 0 || t.Attack != null ? "\n" : "") + Behaviour(t);
        }

        public static string Troop(TroopDef t)
        {
            string text = $"Vida {t.Hp} · Mov {t.Move}";
            if (t.Armor > 0) text += $" · Armadura {t.Armor}";
            if (t.Attack != null) text += $"\n{t.Attack.Damage} {Damage(t.Attack.Type)}, alcance {t.Attack.Range}" + (t.Attack.IgnoresObstacles ? "\nIgnora obstáculos" : "");
            return text + "\n" + Behaviour(t);
        }

        public static string Behaviour(TroopDef t)
        {
            if (t.AuraDamage > 0) return $"Aliados a {t.AuraRange}: +{t.AuraDamage} daño";
            switch (t.Behaviour)
            {
                case TroopBehaviour.HuntNearest: return "Ataca al más cercano";
                case TroopBehaviour.HuntMain: return t.Move > 0 ? "Persigue al robot rival" : "Inmóvil: prioriza al robot rival";
                case TroopBehaviour.SeekDepot: return "Ocupa el depósito más cercano";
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
                case SupportEffect.Emp: return "Debuff";
                case SupportEffect.Penetration:
                case SupportEffect.Overdrive:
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
            return id == "arma_serie" ? "Arma de serie" : id;
        }

        /// <summary>Motivo de un fallo, para el registro.</summary>
        private static string Miss(GameEvent e, Catalog catalog)
        {
            string goal = e.TargetId != 0 ? "el objetivo" : "la casilla " + e.To;
            switch (e.Reason)
            {
                case MissReason.OutOfRange: return $"{goal} quedó a {e.Amount} casillas y alcanza {AttackOf(catalog, e.Ref).Range}";
                case MissReason.Interference: return $"la Interferencia le acortó el alcance ({goal} quedó a {e.Amount} casillas)";
                case MissReason.Obstacle: return $"un obstáculo tapaba {goal}";
                case MissReason.Decoy: return "lo desvió un Señuelo";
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
                default: return "Falla: vacío";
            }
        }

        /// <summary>Ataque de una carta, tropa, pieza o el arma de serie, según su identificador.</summary>
        public static AttackDef AttackOf(Catalog catalog, string id)
        {
            if (id == "arma_serie") return catalog.StockWeapon;
            if (catalog.Pieces.TryGetValue(id, out var piece)) return piece.Attack;
            return catalog.Cards[id].Attack ?? catalog.Cards[id].Troop.Attack;
        }

        /// <summary>Línea del registro, o nulo si el evento no se cuenta.</summary>
        public static string Event(GameEvent e, Catalog catalog, System.Func<int, string> unit, int viewer)
        {
            string cause = NameOf(catalog, e.Ref);
            string who = e.Player == viewer ? "Vos" : "Rival";
            switch (e.Type)
            {
                case EventType.PieceEquipped: return $"{who}: equipa {cause}";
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
                case EventType.Pushed: return $"{unit(e.TargetId)} es empujado a {e.To}";
                case EventType.Overload: return $"Sobrecarga de la arena: {unit(e.TargetId)} pierde {e.Amount}";
                case EventType.Destroyed: return $"{unit(e.UnitId)} destruido";
                case EventType.DepotControlled: return $"{who}: controla el depósito {e.To}";
                case EventType.ScrapGained: return $"{who}: +{e.Amount} de chatarra";
                case EventType.CardDrawn: return e.Player == viewer ? $"Robás {cause}" : null;
                default: return null;
            }
        }
    }
}
