using System;
using CardGame.Core;

namespace CardGame.AI
{
    /// <summary>Puntúa un estado desde el punto de vista de un jugador. La unidad es "puntos de vida".</summary>
    public static class Evaluator
    {
        private const float Horizon = 3f;

        public static float Score(MatchState state, int p, RivalDef style)
        {
            if (state.Outcome == Outcome.Draw) return 0;
            if (state.Outcome != Outcome.Ongoing) return (state.Outcome == Outcome.Player0Wins) == (p == 0) ? 1000 : -1000;

            Unit me = state.MainOf(p), foe = state.MainOf(1 - p);
            int life = Life(state, me), rivalLife = Life(state, foe);
            float score = life - rivalLife * style.Aggression;
            // Con poca vida, cada punto propio vale más.
            score -= 60f / Math.Max(1, life) - 60f / Math.Max(1, rivalLife);
            score += Horizon * style.Adaptation * (Threat(state, me, foe) - Threat(state, foe, me));
            score += Material(state, p) - Material(state, 1 - p);

            int distance = me.Cell.DistanceTo(foe.Cell);
            // Cada robot busca la distancia a la que pega más fuerte.
            var rules = state.Catalog.Rules;
            if (me.Main.Passive == Passive.Gravity) score -= Math.Max(0, distance - 2) * 0.6f * style.Aggression;
            else if (me.Main.Passive == Passive.Sight) score -= (Math.Max(0, distance - rules.SightRange - 1) * 0.6f + Math.Max(0, rules.SightRange - distance) * 0.5f) * style.Aggression;
            else score -= Math.Max(0, distance - Math.Min(me.Main.Passive == Passive.Ram ? 2 : 3, Stats.BasicAttack(state, me).Range)) * 0.6f * style.Aggression;
            return score;
        }

        /// <summary>Vida que falta sacar, contando el renacer que todavía no se usó.</summary>
        private static int Life(MatchState state, Unit main) =>
            main.Hp + (Stats.HasPassive(main, Passive.Rebirth) && !main.Reborn ? state.Catalog.Rules.RebirthHp : 0);

        /// <summary>Daño por turno esperable de uno a otro, según las piezas y tropas a la vista.</summary>
        private static float Threat(MatchState state, Unit from, Unit to)
        {
            var weapon = Stats.BasicAttack(state, from);
            float aim = weapon.Aim != Aim.Guided ? 0.55f : weapon.Range <= 1 ? 0.4f : 0.75f;
            float total = aim * Damage(weapon.Damage + Stats.WeaponLevelDamage(state, from) + Stats.Total(state, from, p => p.Damage), weapon.Type, weapon.Penetration) + weapon.Range * 0.12f;
            total += weapon.Drain * 0.6f + weapon.Finisher * 0.4f + (weapon.Push + weapon.Pull) * 0.3f + (weapon.Corrode + weapon.Slow) * 0.4f;
            var rules = state.Catalog.Rules;
            // Lo que depende de cómo se juegue el turno cuenta en parte.
            if (Stats.Move(state, from) >= rules.ChargeSteps) total += weapon.Charge * 0.5f;
            total += weapon.Braced * 0.5f + Math.Min(weapon.Hoard, state.Players[from.Owner].Scrap / rules.HoardStep) * 0.6f;
            total += Stats.Total(state, from, p => p.StillDamage + (Stats.Move(state, from) >= rules.ChargeSteps ? p.DashDamage : 0)) * 0.5f;
            if (from.Main.Passive == Passive.Sight && weapon.Range >= rules.SightRange) total += rules.SightDamage * 0.5f;
            // Las formas se alternan: vale la que toca el turno que viene.
            if (Stats.SecondForm(state, from)) total += (Stats.HasPassive(from, Passive.Duality) ? rules.DualDamage : rules.SniperDamage) * 0.8f;
            else if (Stats.HasPassive(from, Passive.Duality)) total -= rules.DualCalm * 0.8f;
            total += from.Sum(SupportEffect.Torpedo) * aim;
            if (weapon.PerTroop > 0) foreach (var unit in state.Units) if (unit.Owner == from.Owner && !unit.IsMain) total += weapon.PerTroop * 0.6f;
            // Cartas de ataque genéricas: más balísticas que de energía.
            total += 0.35f * Damage(5, DamageType.Ballistic, 0) + 0.2f * Damage(6, DamageType.Energy, 0);
            foreach (var unit in state.Units)
                if (unit.Owner == from.Owner && !unit.IsMain && unit.Troop.Attack != null)
                    total += 0.45f * Damage(unit.Troop.Attack.Damage + unit.BonusDamage, unit.Troop.Attack.Type, 0);
            return total;

            int Damage(int amount, DamageType type, int penetration) =>
                Stats.FinalDamage(amount, Stats.Defense(state, to, type), penetration);
        }

        private static float Material(MatchState state, int p)
        {
            float total = state.Players[p].Scrap * 0.45f;
            foreach (var unit in state.Units)
            {
                if (unit.Owner != p) continue;
                if (state.Board.IsDepot(unit.Cell)) total += 1.2f;
                if (!unit.IsMain) total += 1.2f + unit.Hp * 0.12f + unit.Troop.AuraDamage + unit.Troop.AuraArmor + unit.Troop.AuraShield + unit.Troop.Energy * 1.5f + unit.Troop.Repair * 0.8f;
                foreach (var effect in unit.Effects) if (effect.Kind == SupportEffect.Regen) total += effect.Amount * (effect.LastTurn - state.Turn + 1) * 0.7f;
            }
            foreach (var mine in state.Mines) if (mine.Owner == p) total += 0.8f;
            var main = state.MainOf(p);
            if (Stats.Piece(state, main, Slot.Legs) != null) total += 1.5f;
            total += PlanValidator.PiecesMove(state, p, null);
            for (int slot = 0; slot < 3; slot++)
                if (Stats.Piece(state, main, (Slot)slot) is PieceDef piece)
                    total += (piece.Leaps ? 1f : 0) + (piece.Steady ? 0.5f : 0) + (piece.MineProof ? 0.3f : 0) + piece.Repair * 2f + piece.Income * 1.5f + piece.Energy * 1.8f
                        + piece.Thorns * 1.5f + piece.Soak * 1.8f + piece.Deploy * 0.5f + (piece.Firm + piece.Dash + piece.LastStand) * 0.6f + (piece.Escort + piece.Hoard) * 0.3f;
            return total;
        }
    }
}
