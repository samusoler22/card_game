using System;

namespace CardGame.Core
{
    /// <summary>Valores finales de una unidad, sumando piezas, pasivas y efectos.</summary>
    public static class Stats
    {
        public static PieceDef Piece(MatchState state, Unit unit, Slot slot)
        {
            if (!unit.IsMain) return null;
            var id = state.Players[unit.Owner].Equipped[(int)slot];
            return id == null ? null : state.Catalog.Pieces[id];
        }

        public static int Defense(MatchState state, Unit unit, DamageType type)
        {
            bool armor = type == DamageType.Ballistic;
            int total = unit.Sum(armor ? SupportEffect.Armor : SupportEffect.Shield) - unit.Sum(SupportEffect.Corrosion);
            if (unit.IsMain)
            {
                for (int slot = 0; slot < 3; slot++)
                {
                    var piece = Piece(state, unit, (Slot)slot);
                    if (piece != null) total += armor ? piece.Armor : piece.Shield;
                }
                if (IsAnchored(state, unit)) total += armor ? state.Catalog.Rules.AnchorArmor : state.Catalog.Rules.AnchorShield;
            }
            else if (armor) total += unit.Troop.Armor;
            return Math.Max(0, total);
        }

        /// <summary>Anclaje: solo se sabe después de moverse.</summary>
        public static bool IsAnchored(MatchState state, Unit unit) =>
            unit.IsMain && unit.Main.Passive == Passive.Anchor && unit.Steps == 0;

        public static bool IsTrailing(MatchState state, Unit unit) =>
            unit.IsMain && unit.Main.Passive == Passive.Trail && unit.Steps >= state.Catalog.Rules.TrailSteps;

        /// <summary>Daño extra de un principal según desde dónde pega: Mira premia la distancia y Embestida, llegar corriendo.</summary>
        public static int PassiveDamage(MatchState state, Unit source, Cell target)
        {
            if (!source.IsMain) return 0;
            var rules = state.Catalog.Rules;
            int distance = source.Cell.DistanceTo(target);
            if (source.Main.Passive == Passive.Sight && distance >= rules.SightRange) return rules.SightDamage;
            if (source.Main.Passive == Passive.Ram && distance <= 1 && source.Steps >= rules.RamSteps) return rules.RamDamage;
            return 0;
        }

        /// <summary>Vida con la que entra una tropa; Colonia la aumenta.</summary>
        public static int TroopHp(MatchState state, int owner, TroopDef troop) =>
            troop.Hp + (state.MainOf(owner).Main.Passive == Passive.Swarm ? state.Catalog.Rules.SwarmHp : 0);

        /// <summary>Colonia: despliega más lejos.</summary>
        public static int DeployRange(MatchState state, Unit main) =>
            state.Catalog.Rules.DeployRange + (main.Main.Passive == Passive.Swarm ? state.Catalog.Rules.SwarmRange : 0);

        public static int Move(MatchState state, Unit unit)
        {
            int total = unit.IsMain ? unit.Main.Move : unit.Troop.Move;
            var legs = Piece(state, unit, Slot.Legs);
            if (legs != null) total += legs.Move;
            return Math.Max(0, total + unit.Sum(SupportEffect.Move) - unit.Sum(SupportEffect.Emp));
        }

        public static bool IsSteady(MatchState state, Unit unit) => Piece(state, unit, Slot.Legs)?.Steady ?? false;
        public static bool Leaps(MatchState state, Unit unit) => Piece(state, unit, Slot.Legs)?.Leaps ?? false;

        public static AttackDef BasicAttack(MatchState state, Unit unit) =>
            unit.IsMain ? Piece(state, unit, Slot.Weapon)?.Attack ?? state.Catalog.StockWeapon : unit.Troop.Attack;

        /// <summary>Alcance real: la Interferencia rival acorta los ataques guiados.</summary>
        public static int Range(MatchState state, Unit attacker, AttackDef attack)
        {
            if (attack.Aim != Aim.Guided) return attack.Range;
            return Math.Max(0, attack.Range - state.MainOf(attacker.Owner).Sum(SupportEffect.Interference));
        }

        public static int AuraDamage(MatchState state, Unit unit)
        {
            int total = 0;
            foreach (var other in state.Units)
                if (other.Owner == unit.Owner && other != unit && !other.IsMain && other.Troop.AuraDamage > 0
                    && other.DeployedTurn < state.Turn && other.Cell.DistanceTo(unit.Cell) <= other.Troop.AuraRange)
                    total += other.Troop.AuraDamage;
            return total;
        }

        public static int FinalDamage(int damage, int defense, int penetration) =>
            Math.Max(1, damage - Math.Max(0, defense - penetration));

        public static bool CanHit(MatchState state, Unit attacker, AttackDef attack, Cell target) =>
            attacker.Cell.DistanceTo(target) <= Range(state, attacker, attack)
            && (attack.IgnoresObstacles || state.Board.HasLineOfSight(attacker.Cell, target));
    }
}
