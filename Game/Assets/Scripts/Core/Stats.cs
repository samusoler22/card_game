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

        /// <summary>Pieza que habrá en la ranura si además se compra esa.</summary>
        public static PieceDef Planned(MatchState state, int player, Slot slot, string buying)
        {
            var bought = buying == null ? null : state.Catalog.Pieces[buying];
            return bought != null && bought.Slot == slot ? bought : Piece(state, state.MainOf(player), slot);
        }

        /// <summary>Suma algo de las tres piezas puestas.</summary>
        public static int Total(MatchState state, Unit unit, Func<PieceDef, int> value)
        {
            int total = 0;
            for (int slot = 0; slot < 3; slot++) if (Piece(state, unit, (Slot)slot) is PieceDef piece) total += value(piece);
            return total;
        }

        /// <summary>Armadura y escudo que una pieza da según cómo esté jugando su dueño.</summary>
        private static int Guard(MatchState state, Unit unit, PieceDef piece)
        {
            var rules = state.Catalog.Rules;
            int total = unit.Steps >= rules.ChargeSteps ? piece.Dash : unit.Steps == 0 ? piece.Firm : 0;
            if (unit.Hp * 2 <= unit.MaxHp) total += piece.LastStand;
            if (piece.Escort > 0) total += Math.Min(piece.Escort, state.TroopCount(unit.Owner));
            return total + Math.Min(piece.Hoard, state.Players[unit.Owner].Scrap / rules.GuardStep);
        }

        public static int Defense(MatchState state, Unit unit, DamageType type)
        {
            bool armor = type == DamageType.Ballistic;
            int total = unit.Sum(armor ? SupportEffect.Armor : SupportEffect.Shield) - unit.Sum(SupportEffect.Corrosion)
                + unit.Sum(SupportEffect.Fortify) + unit.Sum(SupportEffect.Stabilize);
            foreach (var other in state.Units)
                if (Supports(state, other, unit)) total += armor ? other.Troop.AuraArmor : other.Troop.AuraShield;
            if (unit.IsMain)
            {
                for (int slot = 0; slot < 3; slot++)
                {
                    var piece = Piece(state, unit, (Slot)slot);
                    if (piece == null) continue;
                    int level = state.Players[unit.Owner].LevelOf(piece.Id);
                    total += Guard(state, unit, piece);
                    total += armor ? piece.Armor + level * piece.Upgrade.Armor : piece.Shield + level * piece.Upgrade.Shield;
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

        /// <summary>Daño extra de un arma según cómo jugó su dueño este turno.</summary>
        public static int WeaponBonus(MatchState state, Unit source, AttackDef attack)
        {
            var rules = state.Catalog.Rules;
            int total = source.Steps >= rules.ChargeSteps ? attack.Charge : source.Steps == 0 ? attack.Braced : 0;
            if (attack.PerTroop > 0)
                foreach (var unit in state.Units) if (!unit.IsMain && unit.Owner == source.Owner) total += attack.PerTroop;
            return total + Math.Min(attack.Hoard, state.Players[source.Owner].Scrap / rules.HoardStep);
        }

        /// <summary>Daño que suma el nivel del arma puesta. Solo cuenta para el ataque básico.</summary>
        public static int WeaponLevelDamage(MatchState state, Unit main)
        {
            var weapon = Piece(state, main, Slot.Weapon);
            return weapon == null ? 0 : state.Players[main.Owner].LevelOf(weapon.Id) * weapon.Upgrade.Damage;
        }

        /// <summary>Daño que las piezas suman al ataque básico, según cuánto se movió.</summary>
        public static int PieceDamage(MatchState state, Unit main)
        {
            int charge = state.Catalog.Rules.ChargeSteps;
            return WeaponLevelDamage(state, main) + Total(state, main, p => p.Damage + (main.Steps >= charge ? p.DashDamage : main.Steps == 0 ? p.StillDamage : 0));
        }

        /// <summary>Vida con la que entra una tropa; Colonia la aumenta.</summary>
        public static int TroopHp(MatchState state, int owner, TroopDef troop) =>
            troop.Hp + (state.MainOf(owner).Main.Passive == Passive.Swarm ? state.Catalog.Rules.SwarmHp : 0);

        /// <summary>Colonia y algunas piernas despliegan más lejos. Cuenta la pieza que se esté comprando.</summary>
        public static int DeployRange(MatchState state, Unit main, string buying = null)
        {
            int total = state.Catalog.Rules.DeployRange + (main.Main.Passive == Passive.Swarm ? state.Catalog.Rules.SwarmRange : 0);
            for (int slot = 0; slot < 3; slot++) total += Planned(state, main.Owner, (Slot)slot, buying)?.Deploy ?? 0;
            return total;
        }

        public static int Move(MatchState state, Unit unit)
        {
            int total = unit.IsMain ? unit.Main.Move : unit.Troop.Move;
            total += Total(state, unit, p => p.Move + state.Players[unit.Owner].LevelOf(p.Id) * p.Upgrade.Move);
            return Math.Max(0, total + unit.Sum(SupportEffect.Move) - (IsSteady(state, unit) ? 0 : unit.Sum(SupportEffect.Emp)));
        }

        /// <summary>Inmune a empujes, arrastres y frenos.</summary>
        public static bool IsSteady(MatchState state, Unit unit) => (Piece(state, unit, Slot.Legs)?.Steady ?? false) || unit.Sum(SupportEffect.Stabilize) > 0;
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
                if (Supports(state, other, unit)) total += other.Troop.AuraDamage;
            return total;
        }

        /// <summary>Si esa tropa está dando su efecto de área a la unidad.</summary>
        private static bool Supports(MatchState state, Unit other, Unit unit) =>
            !other.IsMain && other.Troop.AuraRange > 0 && other.Owner == unit.Owner && other != unit
            && other.DeployedTurn < state.Turn && other.Cell.DistanceTo(unit.Cell) <= other.Troop.AuraRange;

        public static int FinalDamage(int damage, int defense, int penetration) =>
            Math.Max(1, damage - Math.Max(0, defense - penetration));

        public static bool CanHit(MatchState state, Unit attacker, AttackDef attack, Cell target) =>
            attacker.Cell.DistanceTo(target) <= Range(state, attacker, attack)
            && (attack.IgnoresObstacles || state.Board.HasLineOfSight(attacker.Cell, target));
    }
}
