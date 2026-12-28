using System;
using System.Collections.Generic;

namespace CardGame.Core
{
    /// <summary>Conducta automática de las tropas.</summary>
    public static class TroopBrain
    {
        /// <summary>Próxima casilla a la que quiere ir, o nulo si se queda.</summary>
        public static Cell? NextStep(MatchState state, Unit troop)
        {
            switch (troop.Troop.Behaviour)
            {
                case TroopBehaviour.HuntNearest:
                case TroopBehaviour.HuntMain:
                    if (AttackTarget(state, troop) is Unit inRange && (inRange.IsMain || troop.Troop.Behaviour == TroopBehaviour.HuntNearest))
                        return null;
                    var prey = troop.Troop.Behaviour == TroopBehaviour.HuntMain ? state.MainOf(1 - troop.Owner) : Nearest(state, troop, false);
                    return prey == null ? null : FirstStep(state, troop, cell => InReach(state, troop, cell, prey));
                case TroopBehaviour.SeekDepot:
                    return state.Board.IsDepot(troop.Cell) ? null : FirstStep(state, troop, state.Board.IsDepot);
                case TroopBehaviour.FollowMain:
                    var main = state.MainOf(troop.Owner);
                    return FirstStep(state, troop, cell => cell.DistanceTo(main.Cell) == 1);
                default:
                    return null;
            }
        }

        /// <summary>A quién dispara desde donde está, o nulo.</summary>
        public static Unit AttackTarget(MatchState state, Unit troop)
        {
            if (troop.Troop.Attack == null) return null;
            if (troop.Troop.Behaviour == TroopBehaviour.HuntMain)
            {
                var main = state.MainOf(1 - troop.Owner);
                if (InReach(state, troop, troop.Cell, main)) return main;
            }
            return Nearest(state, troop, true);
        }

        /// <summary>Aliado adyacente con más daño recibido, o nulo si nadie lo necesita.</summary>
        public static Unit RepairTarget(MatchState state, Unit troop)
        {
            Unit best = null;
            foreach (var unit in state.Units)
            {
                if (unit.Owner != troop.Owner || unit == troop || unit.Hp >= unit.MaxHp || unit.Cell.DistanceTo(troop.Cell) != 1) continue;
                int missing = unit.MaxHp - unit.Hp, bestMissing = best == null ? 0 : best.MaxHp - best.Hp;
                if (missing > bestMissing || (missing == bestMissing && IsPreferred(unit, best))) best = unit;
            }
            return best;
        }

        private static Unit Nearest(MatchState state, Unit troop, bool onlyInReach)
        {
            Unit best = null;
            foreach (var unit in state.Units)
            {
                if (unit.Owner == troop.Owner || (onlyInReach && !InReach(state, troop, troop.Cell, unit))) continue;
                int distance = unit.Cell.DistanceTo(troop.Cell), bestDistance = best?.Cell.DistanceTo(troop.Cell) ?? int.MaxValue;
                if (distance < bestDistance || (distance == bestDistance && IsPreferred(unit, best))) best = unit;
            }
            return best;
        }

        // Desempate: el principal, luego menos vida, luego más a la izquierda, luego más abajo.
        private static bool IsPreferred(Unit a, Unit b)
        {
            if (a.IsMain != b.IsMain) return a.IsMain;
            if (a.Hp != b.Hp) return a.Hp < b.Hp;
            return a.Cell.X != b.Cell.X ? a.Cell.X < b.Cell.X : a.Cell.Y < b.Cell.Y;
        }

        private static bool InReach(MatchState state, Unit troop, Cell from, Unit target) =>
            from.DistanceTo(target.Cell) <= Stats.Range(state, troop, troop.Troop.Attack)
            && (troop.Troop.Attack.IgnoresObstacles || state.Board.HasLineOfSight(from, target.Cell));

        /// <summary>Primer paso del camino libre más corto hasta una casilla que cumpla la condición.</summary>
        private static Cell? FirstStep(MatchState state, Unit troop, Predicate<Cell> isGoal)
        {
            if (isGoal(troop.Cell)) return null;
            var board = state.Board;
            var visited = new bool[board.Width * board.Height];
            var queue = new Queue<(Cell cell, Cell first)>();
            visited[troop.Cell.Y * board.Width + troop.Cell.X] = true;
            Expand(troop.Cell, null);
            while (queue.Count > 0)
            {
                var (cell, first) = queue.Dequeue();
                if (isGoal(cell)) return first;
                Expand(cell, first);
            }
            return null;

            void Expand(Cell from, Cell? first)
            {
                for (int i = 0; i < 4; i++)
                {
                    // El segundo jugador explora girado 180 grados, para que la arena sea simétrica.
                    var next = from.Step(Board.Directions[(i + troop.Owner * 2) % 4]);
                    if (!state.IsFree(next) || visited[next.Y * board.Width + next.X]) continue;
                    visited[next.Y * board.Width + next.X] = true;
                    queue.Enqueue((next, first ?? next));
                }
            }
        }
    }
}
