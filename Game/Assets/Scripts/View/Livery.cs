using System.Collections.Generic;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Los tres colores de un robot: los que elige el jugador o los propios de un rival. Los que no elige quedan como en el modelo original.</summary>
    public sealed class Livery
    {
        public const int Primary = 0, Secondary = 1, Tertiary = 2, Count = 3;

        private readonly string _mainId;
        /// <summary>Bando cuyo color llevan las luces si no se eligió otro.</summary>
        public readonly int Owner;
        private readonly Color?[] _colors = new Color?[Count];

        public Livery(string mainId)
        {
            _mainId = mainId;
            Read(PlayerPrefs.GetString(Key, ""));
        }

        /// <summary>Colores fijos de un rival, como "8C4A2F,5A5148,". No se guardan.</summary>
        public Livery(string mainId, string colors)
        {
            _mainId = mainId;
            Owner = 1;
            Read(colors ?? "");
        }

        private void Read(string colors)
        {
            var saved = colors.Split(',');
            for (int i = 0; i < Count && i < saved.Length; i++)
                if (ColorUtility.TryParseHtmlString("#" + saved[i], out var color)) _colors[i] = color;
        }

        private string Key => KeyOf(_mainId);
        public static string KeyOf(string mainId) => LoadoutEditor.SavePrefix + "color." + mainId;

        public bool IsFor(string mainId) => _mainId == mainId;
        public bool IsOriginal => System.Array.TrueForAll(_colors, color => color == null);
        public Color? this[int channel] => _colors[channel];

        /// <summary>Cambia un color; con nulo vuelve al original. No se guarda hasta llamar a Save.</summary>
        public void Set(int channel, Color? color) => _colors[channel] = color;

        public void Save()
        {
            if (IsOriginal) PlayerPrefs.DeleteKey(Key);
            else PlayerPrefs.SetString(Key, string.Join(",", System.Array.ConvertAll(_colors, color => color.HasValue ? ColorUtility.ToHtmlStringRGB(color.Value) : "")));
            PlayerPrefs.Save();
        }

        /// <summary>Color de un material de Blender. Blindaje y Oscuro son tonos más bajos del color elegido, para no perder el relieve.</summary>
        public Color Of(string material, Color original)
        {
            switch (material)
            {
                case "Cuerpo": return _colors[Primary] ?? original;
                case "Blindaje": return Shade(_colors[Primary], 0.76f) ?? original;
                case "Metal": return _colors[Secondary] ?? original;
                case "Oscuro": return Shade(_colors[Secondary], 0.4f) ?? original;
                case "Equipo":
                case "Luz": return _colors[Tertiary] ?? original;
                default: return original;
            }
        }

        private static Color? Shade(Color? color, float amount) => color.HasValue ? new Color(color.Value.r * amount, color.Value.g * amount, color.Value.b * amount) : (Color?)null;
    }

    /// <summary>Colores de todos los robots del jugador y del rival de turno. Los del jugador son los mismos en el torneo y en el modo libre.</summary>
    public sealed class Liveries
    {
        /// <summary>Colores del rival de la partida actual.</summary>
        public Livery Rival;

        private readonly Dictionary<string, Livery> _all = new Dictionary<string, Livery>();

        public Liveries(IEnumerable<string> mainIds) { foreach (var id in mainIds) _all[id] = new Livery(id); }

        /// <summary>Nulo si no es un robot principal.</summary>
        public Livery Of(string mainId, int owner = 0) => owner != 0 ? (Rival != null && Rival.IsFor(mainId) ? Rival : null) : _all.TryGetValue(mainId, out var livery) ? livery : null;
    }
}
