using System;
using System.Collections.Generic;
using System.Linq;
using CardGame.Core;

namespace CardGame.AI
{
    /// <summary>Arma planes válidos y razonables, con variedad al azar.</summary>
    public static class PlanGenerator
    {
        public static PlayerPlan Create(MatchState state, int p, Random random)
        {
            var plan = new PlayerPlan();
            var player = state.Players[p];
            var main = state.MainOf(p);
            bool Valid() => PlanValidator.Validate(state, p, plan) == null;

            var shop = new List<string>(player.Hangar);
            foreach (var id in player.Equipped) if (id != null && PlanValidator.CanUpgrade(state, p, state.Catalog.Pieces[id])) shop.Add(id);
            if (shop.Count > 0 && random.Next(100) < 75)
            {
                plan.BuyPiece = shop[random.Next(shop.Count)];
                if (!Valid()) plan.BuyPiece = null;
                // Quien puede comprar dos veces prueba también con otra ranura.
                if (plan.BuyPiece != null && PlanValidator.BuyLimit(state, p) > 1 && random.Next(100) < 75)
                {
                    plan.ExtraPiece = shop[random.Next(shop.Count)];
                    if (!Valid()) plan.ExtraPiece = null;
                }
            }

            // El submarino a veces no ataca, para sumergirse.
            bool dive = Stats.CanSubmerge(main) && random.Next(100) < 40;
            var order = Enumerable.Range(0, player.Hand.Count).ToList();
            Observation.Shuffle(order, random);
            // Los impulsos van primero porque cambian hasta dónde se llega.
            foreach (int i in order)
                if (state.Catalog.Cards[player.Hand[i]].Effect == SupportEffect.Move && random.Next(2) == 0) TryPlay(i, default);

            var reachable = PathFinder.Reachable(state, main, PathFinder.PlannedMove(state, p, plan), PathFinder.PlannedLeaps(state, p, plan));
            if (reachable.Count > 0 && random.Next(100) < 85) plan.Path = reachable.Values.ElementAt(random.Next(reachable.Count));
            var from = plan.Path.Count > 0 ? plan.Path[plan.Path.Count - 1] : main.Cell;

            foreach (int i in order)
            {
                if (random.Next(100) < 12 || plan.Cards.Any(play => play.HandIndex == i)) continue;
                var card = state.Catalog.Cards[player.Hand[i]];
                if (card.Effect == SupportEffect.Move || dive && card.Kind == CardKind.Attack) continue;
                if (card.Effect == SupportEffect.Repair && main.MaxHp - main.Hp < card.Amount) continue;
                if (card.Effect == SupportEffect.Regen && main.MaxHp - main.Hp < card.Amount) continue;
                if (card.Effect == SupportEffect.FieldRepair && !state.Units.Any(u => u.Owner == p && u.MaxHp - u.Hp >= card.Amount)) continue;
                if (card.Effect == SupportEffect.Rally && !state.Units.Any(u => u.Owner == p && !u.IsMain && u.Troop.Attack != null)) continue;
                if (PickTarget(state, p, card, plan, from, random) is Target target) TryPlay(i, target);
            }

            if (dive) return plan;
            plan.BasicAttack = Aim(state, p, PathFinder.PlannedWeapon(state, p, plan), from, random);
            if (!Valid()) plan.BasicAttack = null;
            return plan;

            void TryPlay(int handIndex, Target target)
            {
                plan.Cards.Add(new CardPlay(handIndex, target));
                if (!Valid()) plan.Cards.RemoveAt(plan.Cards.Count - 1);
            }
        }

        private static Target? PickTarget(MatchState state, int p, CardDef card, PlayerPlan plan, Cell from, Random random)
        {
            var main = state.MainOf(p);
            switch (card.Kind)
            {
                case CardKind.Attack:
                    return Aim(state, p, card.Attack, from, random);
                case CardKind.Troop:
                case CardKind.Mine:
                    var cells = new List<Cell>();
                    int range = Stats.DeployRange(state, main, plan);
                    for (int x = -range; x <= range; x++)
                        for (int y = -range; y <= range; y++)
                        {
                            var cell = new Cell(main.Cell.X + x, main.Cell.Y + y);
                            if (cell.DistanceTo(main.Cell) <= range && state.IsFree(cell) && !plan.Path.Contains(cell)) cells.Add(cell);
                        }
                    if (cells.Count == 0) return null;
                    return Target.At(cells[random.Next(cells.Count)]);
            }
            switch (card.Effect)
            {
                case SupportEffect.TroopModule:
                    return PickUnit(state, u => u.Owner == p && !u.IsMain, random);
                case SupportEffect.Corrosion:
                case SupportEffect.Emp:
                    return PickUnit(state, u => u.Owner != p && u.Cell.DistanceTo(main.Cell) <= card.Range, random);
                default:
                    return default(Target);
            }
        }

        private static Target? PickUnit(MatchState state, Func<Unit, bool> filter, Random random)
        {
            var units = state.Units.Where(filter).ToList();
            if (units.Count == 0) return null;
            // El principal rival es el objetivo más frecuente.
            var main = units.FirstOrDefault(u => u.IsMain);
            return Target.Unit((main != null && random.Next(100) < 65 ? main : units[random.Next(units.Count)]).Id);
        }

        private static Target? Aim(MatchState state, int p, AttackDef attack, Cell from, Random random)
        {
            var mines = state.Mines.Where(m => m.Owner != p && m.Cell.DistanceTo(from) <= Stats.FullRange(state, state.MainOf(p), attack)).ToList();
            bool atMine = mines.Count > 0 && random.Next(100) < 20;
            var mineCell = atMine ? mines[random.Next(mines.Count)].Cell : default;
            if (atMine && attack.Aim != Core.Aim.Line) return Target.At(mineCell);

            var picked = PickUnit(state, u => u.Owner != p, random).Value;
            if (attack.Aim == Core.Aim.Guided) return picked;

            var unit = state.UnitById(picked.UnitId);
            var guess = unit.Cell;
            if (random.Next(2) == 0)
                for (int i = random.Next(Stats.Move(state, unit) + 1); i > 0; i--)
                {
                    var next = guess.Step(Board.Directions[random.Next(4)]);
                    if (state.IsFree(next)) guess = next;
                }
            if (attack.Aim != Core.Aim.Line) return Target.At(guess);
            int dx = guess.X - from.X, dy = guess.Y - from.Y;
            if (Math.Abs(dx) > Math.Abs(dy)) return Target.Toward(dx > 0 ? Direction.East : Direction.West);
            return Target.Toward(dy > 0 ? Direction.North : Direction.South);
        }
    }
}
