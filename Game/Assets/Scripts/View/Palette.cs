using CardGame.Core;
using UnityEngine;

namespace CardGame.View
{
    public static class Palette
    {
        public static readonly Color Background = Hex("0B1018"), Panel = Hex("141C28"), PanelLight = Hex("1F2A3A"), Line = Hex("33445C");
        /// <summary>Fondo de los dibujos y retratos.</summary>
        public static readonly Color Art = Hex("0E1826");
        public static readonly Color Text = Hex("E8EEF6"), Muted = Hex("A3B3C8");
        public static readonly Color Mine = Hex("35C9E8"), Rival = Hex("FF8A3D"), Scrap = Hex("F2C94C"), Bad = Hex("FF5D5D"), Good = Hex("5BD68A");
        public static readonly Color Ballistic = Hex("FFA040"), Energy = Hex("B78BFF");
        /// <summary>Disparos balísticos en la arena: claros, para que el naranja siga señalando al rival.</summary>
        public static readonly Color Tracer = Hex("D9DEE6");
        public static readonly Color Tile = Hex("22304A"), TileAlt = Hex("1C283F"), Obstacle = Hex("5C6B80"), Depot = Hex("6B5A1E");
        public static readonly Color Reach = Hex("2C5A78"), Path = Hex("35C9E8"), Aim = Hex("7A3B52"), Area = Hex("FF5D7A"), Deploy = Hex("2F6B4F"), Threat = Hex("6E4326");

        public static Color Of(int owner) => owner == 0 ? Mine : Rival;
        public static Color Of(DamageType type) => type == DamageType.Ballistic ? Ballistic : Energy;

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var color);
            return color;
        }
    }
}
