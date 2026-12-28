using System;
using System.Collections.Generic;

namespace CardGame.Core
{
    /// <summary>Lo que un jugador trae a la partida.</summary>
    public sealed class Loadout
    {
        public string MainId;
        public List<string> Deck = new List<string>();
        public List<string> Hangar = new List<string>();
    }

    public static class MatchFactory
    {
        /// <summary>Devuelve el primer problema del armado, o nulo si es válido.</summary>
        public static string Validate(Catalog catalog, Loadout loadout)
        {
            var rules = catalog.Rules;
            if (loadout.MainId == null || !catalog.Mains.ContainsKey(loadout.MainId)) return "Principal desconocido: " + loadout.MainId;
            if (loadout.Deck.Count != rules.DeckSize) return $"El mazo debe tener {rules.DeckSize} cartas";
            var copies = new Dictionary<string, int>();
            foreach (var id in loadout.Deck)
            {
                if (!catalog.Cards.ContainsKey(id)) return "Carta desconocida: " + id;
                copies.TryGetValue(id, out int count);
                if (count == rules.MaxCopies) return "Demasiadas copias de " + id;
                copies[id] = count + 1;
            }
            if (loadout.Hangar.Count != rules.HangarSize) return $"El hangar debe tener {rules.HangarSize} piezas";
            var seen = new HashSet<string>();
            foreach (var id in loadout.Hangar)
            {
                if (!catalog.Pieces.ContainsKey(id)) return "Pieza desconocida: " + id;
                if (!seen.Add(id)) return "Pieza repetida: " + id;
            }
            return null;
        }

        public static MatchState Create(Catalog catalog, Board board, Loadout first, Loadout second, uint seed)
        {
            var state = new MatchState(catalog, board);
            var loadouts = new[] { first, second };
            for (int i = 0; i < 2; i++)
            {
                var error = Validate(catalog, loadouts[i]);
                if (error != null) throw new ArgumentException(error);
                var player = state.Players[i];
                player.Energy = catalog.Rules.StartEnergy;
                // Un generador por jugador: cambiar la mano no altera el mazo rival.
                player.Rng = new Rng(seed * 2 + (uint)i);
                player.Deck.AddRange(loadouts[i].Deck);
                player.Hangar.AddRange(loadouts[i].Hangar);
                Shuffle(player);
                Draw(player, catalog.Rules.OpeningHand);
                state.AddUnit(i, catalog.Mains[loadouts[i].MainId], null, board.Starts[i], 0);
            }
            return state;
        }

        /// <summary>Cambia la mano inicial entera. Una sola vez y solo antes del primer turno.</summary>
        public static void Mulligan(MatchState state, int playerIndex)
        {
            var player = state.Players[playerIndex];
            if (state.Turn != 1 || player.Mulliganed) throw new InvalidOperationException("Ya no se puede cambiar la mano");
            player.Mulliganed = true;
            int count = player.Hand.Count;
            player.Deck.AddRange(player.Hand);
            player.Hand.Clear();
            Shuffle(player);
            Draw(player, count);
        }

        private static void Shuffle(PlayerState player)
        {
            for (int i = player.Deck.Count - 1; i > 0; i--)
            {
                int j = player.Rng.Next(i + 1);
                (player.Deck[i], player.Deck[j]) = (player.Deck[j], player.Deck[i]);
            }
        }

        private static void Draw(PlayerState player, int count)
        {
            for (int i = 0; i < count && player.Deck.Count > 0; i++)
            {
                player.Hand.Add(player.Deck[player.Deck.Count - 1]);
                player.Deck.RemoveAt(player.Deck.Count - 1);
            }
        }
    }
}
