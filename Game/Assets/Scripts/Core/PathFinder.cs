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
            int move = state.MainOf(player).Main.Move + (PlannedPiece(state, player, plan, Slot.Legs)?.Move ?? 0);
            foreach (var play in plan.Cards)
            {
                var card = state.Catalog.Cards[state.Players[player].Hand[play.HandIndex]];
                if (card.Effect == SupportEffect.Move) move += card.Amount;
            }
            return move;
        }

        /// <summary>Pieza que habrá en la ranura al resolver este plan.</summary>
        public static PieceDef PlannedPiece(MatchState state, int player, PlayerPlan plan, Slot slot)
        {
            var bought = plan.BuyPiece == null ? null : state.Catalog.Pieces[plan.BuyPiece];
            return bought != null && bought.Slot == slot ? bought : Stats.Piece(state, state.MainOf(player), slot);
        }

        public static AttackDef PlannedWeapon(MatchState state, int player, PlayerPlan plan) =>
            PlannedPiece(state, player, plan, Slot.Weapon)?.Attack ?? state.Catalog.StockWeapon;
    }
}
