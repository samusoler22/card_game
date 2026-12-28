using System.Collections.Generic;
using System.Linq;
using CardGame.Core;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Armado del jugador para un robot: qué cartas y piezas lleva. Guarda cada cambio.</summary>
    public sealed class LoadoutEditor
    {
        /// <summary>Prefijo de lo guardado. Las pruebas usan otro para no tocar el armado del jugador.</summary>
        public static string SavePrefix = "armado.";

        public readonly Loadout Current;
        private readonly Catalog _catalog;
        private readonly Loadout _original;
        private readonly Tournament _tournament;

        /// <summary>Con un torneo, solo deja usar lo desbloqueado y se guarda aparte del armado libre.</summary>
        public LoadoutEditor(Catalog catalog, Loadout original, Tournament tournament = null)
        {
            _tournament = tournament;
            _catalog = catalog;
            _original = original;
            Current = new Loadout { Name = original.Name, MainId = original.MainId };
            var saved = PlayerPrefs.GetString(Key, "");
            Copy(saved == "" ? original : JsonUtility.FromJson<Loadout>(saved));
        }

        private string Key => SavePrefix + (_tournament == null ? "" : "torneo.") + _original.MainId;
        private Rules Rules => _catalog.Rules;

        /// <summary>Primer problema del armado, o nulo si se puede jugar.</summary>
        public string Problem => MatchFactory.Validate(_catalog, Current);
        public bool IsOriginal => Current.Deck.OrderBy(id => id).SequenceEqual(_original.Deck.OrderBy(id => id))
            && new HashSet<string>(Current.Hangar).SetEquals(_original.Hangar);

        /// <summary>Rival que todavía guarda esa carta o pieza, o nulo si se puede usar.</summary>
        public RivalDef LockedBy(string id) => _tournament?.LockedBy(id);
        public int Copies(string card) => Current.Deck.Count(id => id == card);
        public bool HasPiece(string piece) => Current.Hangar.Contains(piece);
        public bool CanAdd(string card) => LockedBy(card) == null && Current.Deck.Count < Rules.DeckSize && Copies(card) < Rules.MaxCopies;
        public bool CanToggle(string piece) => HasPiece(piece) || LockedBy(piece) == null && Current.Hangar.Count < Rules.HangarSize;

        public void AddCard(string card)
        {
            if (!CanAdd(card)) return;
            Current.Deck.Add(card);
            Save();
        }

        public void RemoveCard(string card)
        {
            if (Current.Deck.Remove(card)) Save();
        }

        public void TogglePiece(string piece)
        {
            if (!CanToggle(piece)) return;
            if (!Current.Hangar.Remove(piece)) Current.Hangar.Add(piece);
            Save();
        }

        public void ClearDeck()
        {
            Current.Deck.Clear();
            Save();
        }

        public void Restore()
        {
            Copy(_original);
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }

        /// <summary>Copia respetando los límites: lo guardado puede ser de una versión con otro contenido.</summary>
        private void Copy(Loadout from)
        {
            Current.Deck.Clear();
            Current.Hangar.Clear();
            foreach (var id in from.Deck) if (_catalog.Cards.ContainsKey(id) && CanAdd(id)) Current.Deck.Add(id);
            foreach (var id in from.Hangar) if (_catalog.Pieces.ContainsKey(id) && !HasPiece(id) && CanToggle(id)) Current.Hangar.Add(id);
        }

        private void Save()
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(Current));
            PlayerPrefs.Save();
        }
    }
}
