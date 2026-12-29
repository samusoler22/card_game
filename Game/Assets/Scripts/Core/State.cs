using System.Collections.Generic;
using System.Text;

namespace CardGame.Core
{
    public enum Outcome { Ongoing, Player0Wins, Player1Wins, Draw }

    /// <summary>Efecto temporal sobre una unidad. Vale hasta el turno LastTurn inclusive.</summary>
    public struct ActiveEffect
    {
        public SupportEffect Kind;
        public int Amount;
        public int LastTurn;
    }

    public struct Mine
    {
        public int Owner;
        public Cell Cell;
        public string CardId;
        /// <summary>La dejó Telaraña, no una carta.</summary>
        public bool Woven;
    }

    public sealed class Unit
    {
        public int Id, Owner;
        /// <summary>Nulo en las tropas.</summary>
        public MainDef Main;
        /// <summary>Nulo en los principales.</summary>
        public TroopDef Troop;
        public Cell Cell;
        public int Hp, MaxHp;
        public int BonusDamage;
        /// <summary>Turno en que se desplegó; actúa desde el siguiente.</summary>
        public int DeployedTurn;
        /// <summary>Casillas recorridas en el turno actual.</summary>
        public int Steps;
        /// <summary>Renacer sirve una sola vez por partida.</summary>
        public bool Reborn;
        public List<ActiveEffect> Effects = new List<ActiveEffect>();

        public bool IsMain => Main != null;
        public string DefId => IsMain ? Main.Id : Troop.Id;
        public bool Alive => Hp > 0;

        public int Sum(SupportEffect kind)
        {
            int total = 0;
            foreach (var effect in Effects) if (effect.Kind == kind) total += effect.Amount;
            return total;
        }

        public Unit Clone()
        {
            var copy = (Unit)MemberwiseClone();
            copy.Effects = new List<ActiveEffect>(Effects);
            return copy;
        }
    }

    public sealed class PlayerState
    {
        public int Energy, Scrap;
        public List<string> Deck = new List<string>();
        public List<string> Hand = new List<string>();
        /// <summary>Piezas disponibles para comprar.</summary>
        public List<string> Hangar = new List<string>();
        /// <summary>Pieza puesta en cada Slot, o nulo.</summary>
        public string[] Equipped = new string[3];
        /// <summary>Nivel de cada pieza mejorada. Queda en la pieza aunque vuelva al hangar.</summary>
        public Dictionary<string, int> Levels = new Dictionary<string, int>();
        public bool Mulliganed;
        public Rng Rng;

        public int LevelOf(string piece) => piece != null && Levels.TryGetValue(piece, out int level) ? level : 0;

        public PlayerState Clone()
        {
            var copy = (PlayerState)MemberwiseClone();
            copy.Deck = new List<string>(Deck);
            copy.Hand = new List<string>(Hand);
            copy.Hangar = new List<string>(Hangar);
            copy.Equipped = (string[])Equipped.Clone();
            copy.Levels = new Dictionary<string, int>(Levels);
            return copy;
        }
    }

    /// <summary>Generador propio: mismo resultado en cualquier plataforma. Es un valor, se copia con el estado.</summary>
    public struct Rng
    {
        private uint _state;
        public Rng(uint seed) { _state = seed * 2654435761u ^ 0x9E3779B9u; if (_state == 0) _state = 1; }

        public int Next(int exclusiveMax)
        {
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;
            return (int)(_state % (uint)exclusiveMax);
        }
    }

    public sealed class MatchState
    {
        public readonly Catalog Catalog;
        public readonly Board Board;
        public int Turn = 1;
        public int NextUnitId = 1;
        public Outcome Outcome;
        /// <summary>Siempre en orden de Id.</summary>
        public List<Unit> Units = new List<Unit>();
        public List<Mine> Mines = new List<Mine>();
        public PlayerState[] Players = { new PlayerState(), new PlayerState() };

        public MatchState(Catalog catalog, Board board) { Catalog = catalog; Board = board; }

        public Unit MainOf(int player)
        {
            foreach (var unit in Units) if (unit.IsMain && unit.Owner == player) return unit;
            return null;
        }

        public Unit UnitById(int id)
        {
            foreach (var unit in Units) if (unit.Id == id) return unit;
            return null;
        }

        public Unit UnitAt(Cell cell)
        {
            foreach (var unit in Units) if (unit.Cell == cell) return unit;
            return null;
        }

        /// <summary>Si hay ahí una mina enemiga de ese jugador.</summary>
        public bool HasRivalMine(int player, Cell cell)
        {
            foreach (var mine in Mines) if (mine.Cell == cell && mine.Owner != player) return true;
            return false;
        }

        public bool HasMine(Cell cell)
        {
            foreach (var mine in Mines) if (mine.Cell == cell) return true;
            return false;
        }

        public bool IsFree(Cell cell) => Board.IsOpen(cell) && UnitAt(cell) == null;

        public int TroopCount(int player)
        {
            int count = 0;
            foreach (var unit in Units) if (!unit.IsMain && unit.Owner == player) count++;
            return count;
        }

        public Unit AddUnit(int owner, MainDef main, TroopDef troop, Cell cell, int deployedTurn)
        {
            int hp = main != null ? main.Hp : troop.Hp;
            var unit = new Unit
            {
                Id = NextUnitId++, Owner = owner, Main = main, Troop = troop, Cell = cell,
                Hp = hp, MaxHp = hp, DeployedTurn = deployedTurn
            };
            Units.Add(unit);
            return unit;
        }

        public MatchState Clone()
        {
            var copy = new MatchState(Catalog, Board) { Turn = Turn, NextUnitId = NextUnitId, Outcome = Outcome };
            foreach (var unit in Units) copy.Units.Add(unit.Clone());
            copy.Mines.AddRange(Mines);
            copy.Players = new[] { Players[0].Clone(), Players[1].Clone() };
            return copy;
        }

        /// <summary>Texto con todo el estado, para comparar partidas.</summary>
        public string Fingerprint()
        {
            var text = new StringBuilder();
            text.Append('T').Append(Turn).Append(' ').Append(Outcome);
            foreach (var u in Units)
            {
                text.Append('|').Append(u.Id).Append(',').Append(u.Owner).Append(',').Append(u.DefId).Append(',').Append(u.Cell)
                    .Append(',').Append(u.Hp).Append('/').Append(u.MaxHp).Append(',').Append(u.BonusDamage).Append(',').Append(u.DeployedTurn).Append(u.Reborn ? "R" : "");
                foreach (var e in u.Effects) text.Append(';').Append(e.Kind).Append(e.Amount).Append('@').Append(e.LastTurn);
            }
            foreach (var m in Mines) text.Append("|M").Append(m.Owner).Append(m.Cell).Append(m.Woven ? "W" : "");
            foreach (var p in Players)
            {
                text.Append("|P").Append(p.Energy).Append(',').Append(p.Scrap).Append(',').Append(string.Join(".", p.Deck))
                    .Append(',').Append(string.Join(".", p.Hand)).Append(',').Append(string.Join(".", p.Hangar))
                    .Append(',').Append(string.Join(".", p.Equipped)).Append(',').Append(p.Mulliganed);
                var levels = new List<string>();
                foreach (var level in p.Levels) levels.Add(level.Key + level.Value);
                levels.Sort(string.CompareOrdinal);
                text.Append(',').Append(string.Join(".", levels));
            }
            return text.ToString();
        }
    }
}
