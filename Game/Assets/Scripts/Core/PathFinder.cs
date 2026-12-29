using System.Collections.Generic;

namespace CardGame.Core
{
    public static class PathFinder
    {
        /// <summary>
        /// Recorridos más cortos a cada casilla donde el principal puede terminar, con las unidades donde están ahora.
        /// No incluye la casilla actual.
        /// </summary>
        public static Dictionary<Cell, List<Cell>> Reachable(MatchState state, Unit main, int move, bool leaps)
        {
            var paths = new Dictionary<Cell, List<Cell>> { [main.Cell] = new List<Cell>() };
            var queue = new Queue<Cell>();
            queue.Enqueue(main.Cell);
            while (queue.Count > 0)
            {
                var cell = queue.Dequeue();
                var path = paths[cell];
                if (path.Count == move) continue;
                foreach (var direction in Board.Directions)
                {
                    var next = cell.Step(direction);
                    if (paths.ContainsKey(next) || !state.Board.Contains(next) || (!leaps && !state.IsFree(next))) continue;
                    paths[next] = new List<Cell>(path) { next };
                    queue.Enqueue(next);
                }
            }
            paths.Remove(main.Cell);
            if (leaps)
                foreach (var cell in new List<Cell>(paths.Keys))
                    if (!state.IsFree(cell)) paths.Remove(cell);
            return paths;
        }

        /// <summary>Movimiento disponible con este plan: incluye piernas recién compradas e Impulsos.</summary>
        public static int PlannedMove(MatchState state, int player, PlayerPlan plan)
        {
            var legs = PlannedPiece(state, player, plan, Slot.Legs);
            int move = Stats.BaseMove(state, state.MainOf(player)) + PlanValidator.PiecesMove(state, player, plan.BuyPiece);
            bool steady = legs?.Steady ?? false;
            foreach (var play in plan.Cards)
            {
                var card = state.Catalog.Cards[state.Players[player].Hand[play.HandIndex]];
                if (card.Effect == SupportEffect.Move) move += card.Amount;
                if (card.Effect == SupportEffect.Stabilize) steady = true;
            }
            // Un freno que quedó del turno anterior ya se conoce al planear.
            return steady ? System.Math.Max(0, move) : System.Math.Max(0, move - state.MainOf(player).Sum(SupportEffect.Emp));
        }

        /// <summary>Si con este plan pasa por encima de obstáculos y unidades.</summary>
        public static bool PlannedLeaps(MatchState state, int player, PlayerPlan plan) =>
            Stats.IsFlying(state, state.MainOf(player)) || (PlannedPiece(state, player, plan, Slot.Legs)?.Leaps ?? false);

        /// <summary>Pieza que habrá en la ranura al resolver este plan.</summary>
        public static PieceDef PlannedPiece(MatchState state, int player, PlayerPlan plan, Slot slot) => Stats.Planned(state, player, slot, plan.BuyPiece);

        public static AttackDef PlannedWeapon(MatchState state, int player, PlayerPlan plan) =>
            PlannedPiece(state, player, plan, Slot.Weapon)?.Attack ?? state.Catalog.StockWeapon;
    }
}
