using System.Collections.Generic;
using CardGame.Core;

namespace CardGame.View
{
    /// <summary>Construye el plan del jugador paso a paso, manteniéndolo siempre válido. Sin dependencias visuales.</summary>
    public sealed class Planner
    {
        public readonly MatchState State;
        public readonly int Player;
        public PlayerPlan Plan { get; private set; } = new PlayerPlan();

        public Planner(MatchState state, int player)
        {
            State = state;
            Player = player;
            AimAtRivalByDefault();
        }

        public Unit Main => State.MainOf(Player);
        public PlayerState Own => State.Players[Player];
        public Cell Destination => Plan.Path.Count > 0 ? Plan.Path[Plan.Path.Count - 1] : Main.Cell;
        public int MaxMove => PathFinder.PlannedMove(State, Player, Plan);
        public AttackDef Weapon => PathFinder.PlannedWeapon(State, Player, Plan);
        public CardDef Card(int handIndex) => State.Catalog.Cards[Own.Hand[handIndex]];
        public bool IsPlanned(int handIndex) => Plan.Cards.Exists(play => play.HandIndex == handIndex);

        public int EnergyLeft
        {
            get
            {
                int left = Own.Energy;
                foreach (var play in Plan.Cards) left -= Card(play.HandIndex).Energy;
                return left;
            }
        }

        public int ScrapLeft => Own.Scrap - PlanValidator.TotalCost(State, Player, Plan);
        public int BuyLimit => PlanValidator.BuyLimit(State, Player);

        /// <summary>Chatarra disponible para una pieza: lo que queda, más lo que libera la compra a la que reemplazaría.</summary>
        public int ScrapFor(PieceDef piece)
        {
            var replaced = Displaced(piece);
            return ScrapLeft + (replaced == null ? 0 : PlanValidator.NetCost(State, Player, State.Catalog.Pieces[replaced]));
        }

        /// <summary>Compra elegida que se cancela al elegir esta: la de su misma ranura o, si solo se puede una, la que haya.</summary>
        private string Displaced(PieceDef piece)
        {
            foreach (var id in Plan.Purchases()) if (State.Catalog.Pieces[id].Slot == piece.Slot) return id;
            return BuyLimit == 1 ? Plan.BuyPiece : null;
        }

        private string Error() => PlanValidator.Validate(State, Player, Plan);

        public static bool NeedsTarget(CardDef card) =>
            card.Kind != CardKind.Support || card.Effect == SupportEffect.TroopModule
            || card.Effect == SupportEffect.Corrosion || card.Effect == SupportEffect.Emp;

        /// <summary>Agrega una carta. Devuelve el problema, o nulo si quedó en el plan.</summary>
        public string Play(int handIndex, Target target = default)
        {
            Plan.Cards.Add(new CardPlay(handIndex, target));
            var error = Error();
            if (error != null) Plan.Cards.RemoveAt(Plan.Cards.Count - 1);
            return error;
        }

        public void Unplay(int handIndex)
        {
            Plan.Cards.RemoveAll(play => play.HandIndex == handIndex);
            Repair();
        }

        public string SetBasicAttack(Target target)
        {
            var previous = Plan.BasicAttack;
            Plan.BasicAttack = target;
            var error = Error();
            if (error != null) Plan.BasicAttack = previous;
            return error;
        }

        /// <summary>Compra una pieza, o cancela la compra si ya estaba elegida.</summary>
        public string ToggleBuy(string pieceId)
        {
            var weapon = Weapon;
            var chosen = new List<string>(Plan.Purchases());
            if (!chosen.Remove(pieceId))
            {
                var piece = State.Catalog.Pieces[pieceId];
                if (PlanValidator.NetCost(State, Player, piece) > ScrapFor(piece)) return "No alcanza la chatarra";
                chosen.Remove(Displaced(piece));
                if (chosen.Count >= BuyLimit) return $"Ya elegiste {BuyLimit} compras: tocá una para cancelarla";
                chosen.Add(pieceId);
            }
            Plan.BuyPiece = chosen.Count > 0 ? chosen[0] : null;
            Plan.ExtraPiece = chosen.Count > 1 ? chosen[1] : null;
            if (Weapon != weapon)
            {
                Plan.BasicAttack = null;
                AimAtRivalByDefault();
            }
            Repair();
            return null;
        }

        /// <summary>Extiende el recorrido si la casilla sigue al final; si no, traza el más corto desde el inicio.</summary>
        public string MoveTo(Cell cell)
        {
            if (cell == Main.Cell)
            {
                Plan.Path = new List<Cell>();
                return null;
            }
            var previous = Plan.Path;
            if (cell == Destination)
            {
                Plan.Path = previous.GetRange(0, previous.Count - 1);
                Repair();
                return null;
            }
            if (Destination.DistanceTo(cell) == 1 && State.IsFree(cell))
            {
                Plan.Path = new List<Cell>(previous) { cell };
                if (Error() == null) return null;
                Plan.Path = previous;
            }
            var paths = Reachable();
            if (!paths.TryGetValue(cell, out var path)) return "No llegás a " + cell;
            Plan.Path = path;
            return null;
        }

        public Dictionary<Cell, List<Cell>> Reachable()
        {
            return PathFinder.Reachable(State, Main, MaxMove, PathFinder.PlannedLeaps(State, Player, Plan));
        }

        /// <summary>Casillas donde un ataque puede pegar desde el destino elegido.</summary>
        public bool InReach(AttackDef attack, Cell cell)
        {
            var ghost = Main.Clone();
            ghost.Cell = Destination;
            if (attack.Aim == Aim.Line && cell.X != ghost.Cell.X && cell.Y != ghost.Cell.Y) return false;
            return cell != ghost.Cell && State.Board.Contains(cell) && Stats.CanHit(State, ghost, attack, cell);
        }

        /// <summary>Convierte una casilla señalada en el objetivo que pide el ataque, o nulo si no sirve.</summary>
        public Target? TargetFor(AttackDef attack, Cell cell)
        {
            if (attack.Aim == Aim.Guided) return UnitTarget(cell, true) ?? (State.HasRivalMine(Player, cell) ? Target.At(cell) : (Target?)null);
            if (attack.Aim != Aim.Line) return Target.At(cell);
            int dx = cell.X - Destination.X, dy = cell.Y - Destination.Y;
            if (dx == 0 && dy == 0) return null;
            if (System.Math.Abs(dx) > System.Math.Abs(dy)) return Target.Toward(dx > 0 ? Direction.East : Direction.West);
            return Target.Toward(dy > 0 ? Direction.North : Direction.South);
        }

        public Target? TargetFor(CardDef card, Cell cell)
        {
            if (card.Kind == CardKind.Attack) return TargetFor(card.Attack, cell);
            if (card.Kind != CardKind.Support) return Target.At(cell);
            return UnitTarget(cell, card.Effect != SupportEffect.TroopModule);
        }

        private Target? UnitTarget(Cell cell, bool enemy)
        {
            var unit = State.UnitAt(cell);
            if (unit == null || (unit.Owner != Player) != enemy) return null;
            return Target.Unit(unit.Id);
        }

        /// <summary>Casilla a la que apunta un ataque guiado: su unidad o una mina.</summary>
        public Cell AimedCell(Target target) => target.UnitId == 0 ? target.Cell : State.UnitById(target.UnitId).Cell;

        /// <summary>Casillas que cubre un ataque fijo con ese objetivo.</summary>
        public List<Cell> Area(AttackDef attack, Target target)
        {
            var cells = new List<Cell>();
            if (attack.Aim == Aim.Guided)
            {
                cells.Add(AimedCell(target));
                return cells;
            }
            if (attack.Aim == Aim.Line)
            {
                var cell = Destination;
                for (int i = 0; i < Stats.Range(State, Main, attack); i++)
                {
                    cell = cell.Step(target.Direction);
                    if (!State.Board.Contains(cell) || (State.Board.IsObstacle(cell) && !attack.IgnoresObstacles)) break;
                    cells.Add(cell);
                }
                return cells;
            }
            cells.Add(target.Cell);
            if (attack.Aim == Aim.Cross)
                foreach (var direction in Board.Directions)
                    if (State.Board.Contains(target.Cell.Step(direction))) cells.Add(target.Cell.Step(direction));
            return cells;
        }

        /// <summary>Con este plan el submarino pasa el turno bajo el agua.</summary>
        public bool Diving => Stats.CanSubmerge(Main) && Plan.BasicAttack == null && !Plan.Cards.Exists(IsAttack);

        private bool IsAttack(CardPlay play) => Card(play.HandIndex).Kind == CardKind.Attack;

        /// <summary>Sumergirse es no atacar: quita los ataques del plan. Si ya estaba sumergido, vuelve a apuntar.</summary>
        public void ToggleDive()
        {
            if (Diving) { AimAtRivalByDefault(); return; }
            Plan.Cards.RemoveAll(IsAttack);
            Plan.BasicAttack = null;
        }

        public void Clear()
        {
            Plan = new PlayerPlan();
            AimAtRivalByDefault();
        }

        private void AimAtRivalByDefault()
        {
            if (Plan.BasicAttack == null && Weapon.Aim == Aim.Guided) Plan.BasicAttack = Target.Unit(State.MainOf(1 - Player).Id);
        }

        /// <summary>Al quitar algo, el recorrido puede quedar largo: se acorta hasta que el plan valga.</summary>
        private void Repair()
        {
            while (Error() != null && Plan.Path.Count > 0) Plan.Path = Plan.Path.GetRange(0, Plan.Path.Count - 1);
            if (Error() != null) Plan.BasicAttack = null;
        }
    }

    /// <summary>Predice qué hará una tropa si nadie más se mueve.</summary>
    public static class TroopForecast
    {
        public static (Cell cell, Unit target) Of(MatchState state, Unit troop)
        {
            var copy = state.Clone();
            var unit = copy.UnitById(troop.Id);
            for (int i = Stats.Move(copy, unit); i > 0; i--)
            {
                if (!(TroopBrain.NextStep(copy, unit) is Cell next)) break;
                unit.Cell = next;
            }
            var target = TroopBrain.AttackTarget(copy, unit);
            return (unit.Cell, target == null ? null : state.UnitById(target.Id));
        }
    }
}
