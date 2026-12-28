using System;
using System.Collections.Generic;
using CardGame.Core;

namespace CardGame.AI
{
    /// <summary>
    /// Lo que un jugador puede saber. Reemplaza la información oculta (mano, mazo y hangar rivales, y el orden
    /// del mazo propio) por una suposición al azar. La IA solo recibe estados que pasaron por acá.
    /// </summary>
    public static class Observation
    {
        public static MatchState Imagine(MatchState real, int viewer, Random random)
        {
            var state = real.Clone();
            var own = state.Players[viewer];
            // Se ordena antes de mezclar para que el orden real no influya.
            own.Deck.Sort(string.CompareOrdinal);
            Shuffle(own.Deck, random);
            own.Rng = default;

            var rival = state.Players[1 - viewer];
            var cards = SortedKeys(state.Catalog.Cards.Keys);
            for (int i = 0; i < rival.Hand.Count; i++) rival.Hand[i] = cards[random.Next(cards.Count)];
            for (int i = 0; i < rival.Deck.Count; i++) rival.Deck[i] = cards[random.Next(cards.Count)];
            rival.Rng = default;

            int count = rival.Hangar.Count;
            var pieces = SortedKeys(state.Catalog.Pieces.Keys);
            pieces.RemoveAll(id => Array.IndexOf(rival.Equipped, id) >= 0);
            Shuffle(pieces, random);
            rival.Hangar = pieces.GetRange(0, Math.Min(count, pieces.Count));
            return state;
        }

        private static List<string> SortedKeys(IEnumerable<string> keys)
        {
            var list = new List<string>(keys);
            list.Sort(string.CompareOrdinal);
            return list;
        }

        internal static void Shuffle<T>(List<T> list, Random random)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
