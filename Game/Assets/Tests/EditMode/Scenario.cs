using System.Collections.Generic;
using System.Linq;

namespace CardGame.Core.Tests
{
    /// <summary>Arma una situación concreta y resuelve un turno. "Yo" es el jugador 0.</summary>
    internal sealed class Scenario
    {
        public MatchState State;
        public readonly PlayerPlan[] Plans = { new PlayerPlan(), new PlayerPlan() };
        public List<GameEvent> Events;

        public Scenario(string mine = "vanta", string at = "D1", string rival = "bastion", string rivalAt = "D7", int energy = 8)
        {
            var catalog = Catalog.Default();
            State = new MatchState(catalog, Board.Default());
            State.AddUnit(0, catalog.Mains[mine], null, Cell.Parse(at), 0);
            State.AddUnit(1, catalog.Mains[rival], null, Cell.Parse(rivalAt), 0);
            // Vida fija, para que ajustar el balance no rompa las pruebas de reglas.
            foreach (var unit in State.Units) unit.Hp = unit.MaxHp = unit.DefId == "vanta" ? 34 : 44;
            State.Turn = 5;
            foreach (var player in State.Players) { player.Energy = energy; player.Scrap = 20; }
        }

        public Unit Me => State.MainOf(0);
        public Unit Rival => State.MainOf(1);
        public Unit MainOf(int p) => State.MainOf(p);

        public Unit Troop(int owner, string id, string at, int hp = 0)
        {
            var unit = State.AddUnit(owner, null, State.Catalog.Cards[id].Troop, Cell.Parse(at), State.Turn - 1);
            if (hp > 0) unit.Hp = hp;
            return unit;
        }

        public Scenario Equip(int p, string piece)
        {
            State.Players[p].Equipped[(int)State.Catalog.Pieces[piece].Slot] = piece;
            return this;
        }

        public Scenario Play(int p, string card, Target target = default)
        {
            State.Players[p].Hand.Add(card);
            Plans[p].Cards.Add(new CardPlay(State.Players[p].Hand.Count - 1, target));
            return this;
        }

        public Scenario Play(int p, string card, string at) => Play(p, card, Target.At(Cell.Parse(at)));

        public Scenario Buy(int p, string piece)
        {
            State.Players[p].Hangar.Add(piece);
            Plans[p].BuyPiece = piece;
            return this;
        }

        public Scenario Walk(int p, params string[] cells)
        {
            Plans[p].Path = cells.Select(Cell.Parse).ToList();
            return this;
        }

        public Scenario Basic(int p, Target target) { Plans[p].BasicAttack = target; return this; }
        public Scenario Shoot(int p) => Basic(p, Target.Unit(MainOf(1 - p).Id));

        public string Error(int p = 0) => PlanValidator.Validate(State, p, Plans[p]);

        public Scenario Resolve()
        {
            var result = TurnResolver.Resolve(State, Plans[0], Plans[1]);
            State = result.State;
            Events = result.Events;
            Plans[0] = new PlayerPlan();
            Plans[1] = new PlayerPlan();
            return this;
        }

        public Unit Find(Unit unit) => State.UnitById(unit.Id);
        public Unit At(string cell) => State.UnitAt(Cell.Parse(cell));
        public bool Has(EventType type) => Events.Any(e => e.Type == type);
        public static Cell C(string name) => Cell.Parse(name);
    }
}
