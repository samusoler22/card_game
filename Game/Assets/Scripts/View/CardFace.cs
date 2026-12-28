using CardGame.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Cara de una carta: se ve igual en la mano y en el hangar.</summary>
    public static class CardFace
    {
        private const float ArtHeight = 84;

        public static Color ColorOf(CardDef card)
        {
            switch (Texts.Kind(card))
            {
                case "Tropa": return Palette.Good;
                case "Ataque": return Palette.Of(card.Attack.Type);
                case "Debuff": return Palette.Bad;
                case "Buff": return Palette.Scrap;
                default: return Palette.Mine;
            }
        }

        private static Icon KindIcon(CardDef card)
        {
            switch (Texts.Kind(card))
            {
                case "Tropa": return Icon.Troop;
                case "Ataque": return Icon.Target;
                case "Debuff": return Icon.Down;
                case "Buff": return Icon.Up;
                default: return Icon.Armor;
            }
        }

        public static void Fill(VisualElement face, CardDef card, Portraits portraits, float width)
        {
            var color = ColorOf(card);
            float inner = width - 6;
            var id = card.Kind == CardKind.Troop ? card.Troop.Id : card.Kind == CardKind.Mine ? "mina" : null;
            VisualElement art;
            if (id != null) art = portraits.View(id, 0, inner, ArtHeight);
            else
            {
                art = Ui.Box(Color.Lerp(Palette.Art, color, 0.14f)).Size(inner, ArtHeight);
                art.style.alignItems = Align.Center;
                art.style.justifyContent = Justify.Center;
                art.pickingMode = PickingMode.Ignore;
                art.Add(new IconView(IconView.Of(card), 48, color));
            }
            art.style.borderBottomColor = color;
            art.style.borderBottomWidth = 2;

            var cost = Ui.Text(card.Energy.ToString(), Ui.Title, Palette.Background, true).At(0, 0).Size(34, 34);
            cost.style.unityTextAlign = TextAnchor.MiddleCenter;
            cost.style.backgroundColor = Palette.Mine;
            cost.style.borderBottomRightRadius = 10;
            var kind = Chip(new IconView(KindIcon(card), Ui.Small, color), Ui.Text(Texts.Kind(card), Ui.Small, color, true).Gap(0, 5)).At(top: 0, right: 0);
            art.With(cost, kind);

            var attack = card.Attack ?? card.Troop?.Attack;
            if (card.Troop != null) art.Add(Chip(Ui.Stat(Icon.Life, card.Troop.Hp.ToString(), Palette.Good), card.Troop.Armor > 0 ? Ui.Stat(Icon.Armor, card.Troop.Armor.ToString(), Palette.Ballistic).Gap(0, 8) : null).At(0, bottom: 0));
            if (attack != null) art.Add(Chip(Ui.Stat(IconView.Of(attack.Type), attack.Damage.ToString(), Palette.Of(attack.Type))).At(right: 0, bottom: 0));

            var text = Ui.Box();
            text.pickingMode = PickingMode.Ignore;
            text.style.paddingLeft = text.style.paddingRight = 7;
            text.style.paddingTop = 5;
            text.With(Ui.Line(card.Name, Ui.Body, bold: true), Ui.Text(Texts.CardBrief(card), Ui.Small, Palette.Muted).Gap(2));
            face.Pad(3);
            face.With(art, text);
        }

        private static VisualElement Chip(params VisualElement[] children)
        {
            var chip = Ui.Row(children);
            chip.style.backgroundColor = new Color(0.03f, 0.05f, 0.08f, 0.85f);
            chip.style.paddingLeft = chip.style.paddingRight = 6;
            chip.style.paddingTop = chip.style.paddingBottom = 2;
            return chip;
        }
    }
}
