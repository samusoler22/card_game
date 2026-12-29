using System.Collections.Generic;

namespace CardGame.Core
{
    /// <summary>
    /// Revisa un plan con lo que el jugador sabe al planear. No revisa alcances de ataque:
    /// dependen de dónde termine cada uno, y fallar es parte del juego.
    /// </summary>
    public static class PlanValidator
    {
        public static bool IsEquipped(MatchState state, int player, PieceDef piece) => state.Players[player].Equipped[(int)piece.Slot] == piece.Id;

        /// <summary>Si es una pieza puesta que todavía admite otro nivel.</summary>
        public static bool CanUpgrade(MatchState state, int player, PieceDef piece) =>
            IsEquipped(state, player, piece) && state.Players[player].LevelOf(piece.Id) < piece.Upgrade.MaxLevel;

        /// <summary>Movimiento que dan las piezas, contando sus niveles y lo que se esté comprando.</summary>
        public static int PiecesMove(MatchState state, int player, string buying)
        {
            int total = 0;
            for (int slot = 0; slot < 3; slot++)
            {
                var piece = Stats.Planned(state, player, (Slot)slot, buying);
                if (piece == null) continue;
                int level = state.Players[player].LevelOf(piece.Id) + (buying == piece.Id && IsEquipped(state, player, piece) ? 1 : 0);
                total += piece.Move + level * piece.Upgrade.Move;
            }
            return total;
        }

        /// <summary>Lo que cuesta comprar una pieza, descontando la devolución de la que reemplaza, o mejorarla si ya está puesta.</summary>
        public static int NetCost(MatchState state, int player, PieceDef piece)
        {
            // Taller: paga menos por cada pieza, pero nunca gana chatarra al cambiar.
            int discount = state.MainOf(player).Main.Passive == Passive.Salvage ? state.Catalog.Rules.SalvageDiscount : 0;
            var rules = state.Catalog.Rules;
            if (IsEquipped(state, player, piece)) return System.Math.Max(0, rules.UpgradeCost + rules.UpgradeStep * state.Players[player].LevelOf(piece.Id) - discount);
            var old = state.Players[player].Equipped[(int)piece.Slot];
            int refund = old == null ? 0 : state.Catalog.Pieces[old].Cost / 2;
            return discount == 0 ? piece.Cost - refund : System.Math.Max(0, piece.Cost - refund - discount);
        }

        /// <summary>Devuelve el primer problema del plan, o nulo si es válido.</summary>
        public static string Validate(MatchState state, int player, PlayerPlan plan)
        {
            if (state.Outcome != Outcome.Ongoing) return "La partida terminó";
            var own = state.Players[player];
            var main = state.MainOf(player);

            PieceDef bought = null;
            if (plan.BuyPiece != null)
            {
                if (!state.Catalog.Pieces.TryGetValue(plan.BuyPiece, out bought)) return "Pieza desconocida: " + plan.BuyPiece;
                if (IsEquipped(state, player, bought))
                {
                    if (!CanUpgrade(state, player, bought)) return "La pieza ya está al máximo";
                }
                else if (!own.Hangar.Contains(plan.BuyPiece)) return "La pieza no está en el hangar: " + plan.BuyPiece;
                if (NetCost(state, player, bought) > own.Scrap) return "No alcanza la chatarra";
            }

            int energy = 0, troops = state.TroopCount(player), extraMove = 0;
            var usedCards = new HashSet<int>();
            var deployed = new HashSet<Cell>();
            foreach (var play in plan.Cards)
            {
                if (play.HandIndex < 0 || play.HandIndex >= own.Hand.Count) return "Carta fuera de la mano";
                if (!usedCards.Add(play.HandIndex)) return "Carta usada dos veces";
                var card = state.Catalog.Cards[own.Hand[play.HandIndex]];
                energy += card.Energy;
                if (energy > own.Energy) return "No alcanza la energía";
                var error = CheckCard(state, player, main, card, play.Target, deployed, plan.BuyPiece);
                if (error != null) return error;
                if (card.Kind == CardKind.Troop && ++troops > state.Catalog.Rules.MaxTroops) return "Demasiadas tropas";
                if (card.Effect == SupportEffect.Move) extraMove += card.Amount;
            }

            if (plan.BasicAttack.HasValue)
            {
                var weapon = bought?.Attack ?? Stats.BasicAttack(state, main);
                var error = CheckAim(state, player, weapon, plan.BasicAttack.Value);
                if (error != null) return error;
            }
            return CheckPath(state, main, bought, plan.Path, extraMove);
        }

        private static string CheckCard(MatchState state, int player, Unit main, CardDef card, Target target, HashSet<Cell> deployed, string buying)
        {
            switch (card.Kind)
            {
                case CardKind.Attack:
                    return CheckAim(state, player, card.Attack, target);
                case CardKind.Troop:
                case CardKind.Mine:
                    if (!state.IsFree(target.Cell) || state.HasMine(target.Cell) || state.Board.IsDepot(target.Cell))
                        return "No se puede desplegar en " + target.Cell;
                    if (main.Cell.DistanceTo(target.Cell) > Stats.DeployRange(state, main, buying)) return "Despliegue demasiado lejos";
                    return deployed.Add(target.Cell) ? null : "Dos despliegues en la misma casilla";
            }
            if (card.Effect == SupportEffect.TroopModule)
            {
                var ally = state.UnitById(target.UnitId);
                return ally != null && ally.Owner == player && !ally.IsMain ? null : "Necesita una tropa propia";
            }
            if (card.Effect == SupportEffect.Corrosion || card.Effect == SupportEffect.Emp)
            {
                var enemy = state.UnitById(target.UnitId);
                if (enemy == null || enemy.Owner == player) return "Necesita una unidad rival";
                if (main.Cell.DistanceTo(enemy.Cell) > card.Range) return "Objetivo fuera de alcance";
            }
            return null;
        }

        private static string CheckAim(MatchState state, int player, AttackDef attack, Target target)
        {
            switch (attack.Aim)
            {
                case Aim.Guided:
                    // Sin unidad, un ataque guiado apunta a una mina rival.
                    if (target.UnitId == 0) return state.HasRivalMine(player, target.Cell) ? null : "Necesita una unidad o mina rival";
                    var enemy = state.UnitById(target.UnitId);
                    return enemy != null && enemy.Owner != player ? null : "Necesita una unidad rival";
                case Aim.Line:
                    return target.Direction >= Direction.North && target.Direction <= Direction.West ? null : "Dirección inválida";
                default:
                    return state.Board.Contains(target.Cell) ? null : "Casilla fuera de la arena";
            }
        }

        private static string CheckPath(MatchState state, Unit main, PieceDef bought, List<Cell> path, int extraMove)
        {
            var legs = bought != null && bought.Slot == Slot.Legs ? bought : Stats.Piece(state, main, Slot.Legs);
            int move = Stats.BaseMove(state, main) + PiecesMove(state, main.Owner, bought?.Id) + extraMove;
            bool leaps = Stats.IsFlying(state, main) || (legs?.Leaps ?? false);
            if (path.Count > move) return "Recorrido demasiado largo";
            var previous = main.Cell;
            for (int i = 0; i < path.Count; i++)
            {
                var cell = path[i];
                if (!state.Board.Contains(cell) || previous.DistanceTo(cell) != 1) return "Recorrido cortado en " + cell;
                bool passing = leaps && i < path.Count - 1;
                if (!passing && state.Board.IsObstacle(cell)) return "Hay un obstáculo en " + cell;
                previous = cell;
            }
            return null;
        }
    }
}
