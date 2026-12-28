using System;
using System.Collections.Generic;
using CardGame.Core;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Todos los números del juego, editables desde el Inspector.</summary>
    [CreateAssetMenu(menuName = "CardGame/Contenido")]
    public sealed class ContentAsset : ScriptableObject
    {
        [Serializable]
        public sealed class Data
        {
            public Rules Rules = new Rules();
            public AttackDef StockWeapon = new AttackDef();
            public List<MainDef> Mains = new List<MainDef>();
            public List<PieceDef> Pieces = new List<PieceDef>();
            public List<CardDef> Cards = new List<CardDef>();
            public List<Loadout> StarterLoadouts = new List<Loadout>();
            public List<RivalDef> Rivals = new List<RivalDef>();
        }

        public Data Content = new Data();

        public void CopyFrom(Catalog catalog)
        {
            Content = new Data
            {
                Rules = catalog.Rules,
                StockWeapon = catalog.StockWeapon,
                Mains = new List<MainDef>(catalog.Mains.Values),
                Pieces = new List<PieceDef>(catalog.Pieces.Values),
                Cards = new List<CardDef>(catalog.Cards.Values),
                StarterLoadouts = catalog.StarterLoadouts,
                Rivals = catalog.Rivals
            };
        }

        public Catalog ToCatalog()
        {
            // Copia, para no tocar el archivo al jugar.
            var data = JsonUtility.FromJson<Data>(JsonUtility.ToJson(Content));
            var catalog = new Catalog { Rules = data.Rules, StockWeapon = data.StockWeapon };
            foreach (var main in data.Mains) catalog.Add(main);
            foreach (var piece in data.Pieces)
            {
                piece.Attack = OrNull(piece.Attack);
                catalog.Add(piece);
            }
            foreach (var card in data.Cards)
            {
                card.Attack = OrNull(card.Attack);
                if (string.IsNullOrEmpty(card.Troop?.Id)) card.Troop = null;
                else card.Troop.Attack = OrNull(card.Troop.Attack);
                catalog.Add(card);
            }
            catalog.StarterLoadouts.AddRange(data.StarterLoadouts);
            catalog.Rivals.AddRange(data.Rivals);
            return catalog;
        }

        // Unity guarda los objetos nulos como vacíos.
        private static AttackDef OrNull(AttackDef attack) => attack == null || attack.Damage == 0 ? null : attack;
    }
}
