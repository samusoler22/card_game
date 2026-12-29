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
            float score = me.Hp - foe.Hp * style.Aggression;
            // Con poca vida, cada punto propio vale más.
            score -= 60f / Math.Max(1, me.Hp) - 60f / Math.Max(1, foe.Hp);
            score += Horizon * style.Adaptation * (Threat(state, me, foe) - Threat(state, foe, me));
            score += Material(state, p) - Material(state, 1 - p);

            int distance = me.Cell.DistanceTo(foe.Cell);
            // Cada robot busca la distancia a la que pega más fuerte.
            var rules = state.Catalog.Rules;
            if (me.Main.Passive == Passive.Sight) score -= (Math.Max(0, distance - rules.SightRange - 1) * 0.6f + Math.Max(0, rules.SightRange - distance) * 0.5f) * style.Aggression;
            else score -= Math.Max(0, distance - (me.Main.Passive == Passive.Ram ? 2 : 3)) * 0.6f * style.Aggression;
            return score;
        }

        /// <summary>Daño por turno esperable de uno a otro, según las piezas y tropas a la vista.</summary>
        private static float Threat(MatchState state, Unit from, Unit to)
        {
            var weapon = Stats.BasicAttack(state, from);
            float aim = weapon.Aim == Aim.Guided ? 0.75f : 0.55f;
            float total = aim * Damage(weapon.Damage, weapon.Type, weapon.Penetration) + weapon.Range * 0.12f;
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
                if (!unit.IsMain) total += 1.2f + unit.Hp * 0.12f + unit.Troop.AuraDamage + unit.Troop.Repair * 0.8f;
            }
            foreach (var mine in state.Mines) if (mine.Owner == p) total += 0.8f;
            var legs = Stats.Piece(state, state.MainOf(p), Slot.Legs);
            if (legs != null) total += 1.5f + legs.Move + (legs.Leaps ? 1f : 0) + (legs.Steady ? 0.5f : 0);
            var armor = Stats.Piece(state, state.MainOf(p), Slot.Armor);
            if (armor != null) total += armor.Repair * 2f;
            return total;
        }
    }
}
