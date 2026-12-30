using System.Text.RegularExpressions;
using CardGame.Core;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>
    /// Palabras de daño y defensa con su color: lo balístico y la armadura que lo frena, en naranja; la energía y el escudo, en morado.
    /// La energía que paga cartas es otra cosa y se escribe sin color.
    /// </summary>
    public static class Words
    {
        public static readonly string Ballistic = Mark(DamageType.Ballistic, "balístico"), BallisticTitle = Mark(DamageType.Ballistic, "Balístico"),
            Armor = Mark(DamageType.Ballistic, "armadura"), ArmorTitle = Mark(DamageType.Ballistic, "Armadura"),
            Energy = Mark(DamageType.Energy, "energía"), Shield = Mark(DamageType.Energy, "escudo"), ShieldTitle = Mark(DamageType.Energy, "Escudo");

        private static readonly Regex Known = new Regex(@"\b(?:(armadura|balístic[oa]s?)|escudo|energía)\b", RegexOptions.IgnoreCase);

        /// <summary>Para textos escritos a mano que solo hablan de daño, como la descripción de un rival.</summary>
        public static string Paint(string text) => Known.Replace(text, m => Mark(m.Groups[1].Success ? DamageType.Ballistic : DamageType.Energy, m.Value));

        private static string Mark(DamageType type, string word) => $"<color=#{ColorUtility.ToHtmlStringRGB(Palette.Of(type))}><b>{word}</b></color>";
    }
}
