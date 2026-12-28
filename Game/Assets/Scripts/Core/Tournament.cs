using System;
using System.Collections.Generic;

namespace CardGame.Core
{
    /// <summary>Torneo: los rivales se enfrentan en orden y cada uno entrega cartas y piezas al caer.</summary>
    public sealed class Tournament
    {
        private readonly Catalog _catalog;
        private readonly Dictionary<string, int> _prizes = new Dictionary<string, int>();

        /// <summary>Rivales vencidos, siempre en orden.</summary>
        public int Wins { get; private set; }

        public Tournament(Catalog catalog, int wins = 0)
        {
            _catalog = catalog;
            Wins = Math.Max(0, Math.Min(wins, catalog.Rivals.Count));
            for (int i = 0; i < catalog.Rivals.Count; i++)
            {
                foreach (var id in catalog.Rivals[i].PrizeCards) _prizes[id] = i;
                foreach (var id in catalog.Rivals[i].PrizePieces) _prizes[id] = i;
            }
        }

        public bool Finished => Wins >= _catalog.Rivals.Count;
        public bool CanFace(int rival) => rival <= Wins && rival < _catalog.Rivals.Count;

        /// <summary>Rival que todavía guarda esa carta o pieza, o nulo si ya se puede usar.</summary>
        public RivalDef LockedBy(string id) => _prizes.TryGetValue(id, out int rival) && rival >= Wins ? _catalog.Rivals[rival] : null;

        /// <summary>Anota una victoria. Devuelve si dio premios: volver a vencer a un rival no suma.</summary>
        public bool Win(int rival)
        {
            if (rival != Wins || Finished) return false;
            Wins++;
            return true;
        }

        public void Reset() => Wins = 0;
    }
}
