using CardGame.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Final de la partida: quién ganó, cómo, y qué hizo cada uno.</summary>
    public static class ResultScreen
    {
        private const float Robot = 300;

        public static VisualElement Build(MatchState state, MatchSummary summary, string rival, Portraits portraits, VisualElement prize, params Button[] buttons)
        {
            bool won = state.Outcome == Outcome.Player0Wins, lost = state.Outcome == Outcome.Player1Wins;
            var color = won ? Palette.Good : lost ? Palette.Bad : Palette.Scrap;

            var title = Ui.Text(won ? "VICTORIA" : lost ? "DERROTA" : "EMPATE", 76, color, true);
            title.name = "titulo";
            title.style.letterSpacing = 6;
            title.style.unityTextAlign = TextAnchor.MiddleCenter;
            var ending = Centered(Ui.Text(summary.Ending(state, rival), Ui.Title, bold: true));
            var middle = Ui.Box();
            middle.style.flexGrow = middle.style.flexShrink = 1;
            middle.style.flexBasis = 0;
            middle.style.alignItems = Align.Center;
            middle.style.justifyContent = Justify.Center;
            middle.style.paddingLeft = middle.style.paddingRight = 24;
            middle.With(new IconView(won ? Icon.Flag : lost ? Icon.Threat : Icon.Armor, 56, color), title.Appear(80), ending.Gap(6).Appear(200));
            int left = Mathf.Max(0, state.MainOf(1).Hp);
            if (lost && left > 0 && left * 4 <= state.MainOf(1).MaxHp)
                middle.Add(Centered(Ui.Text($"¡Estuviste cerca! {rival} terminó con {left} de vida.", Ui.Strong, Palette.Scrap, true)).Gap(10).Appear(280));

            var top = Ui.Box(row: true).With(Fighter(state, 0, "Tu robot", won, lost, portraits), middle, Fighter(state, 1, rival, lost, won, portraits));

            MatchSummary.Side own = summary.Sides[0], other = summary.Sides[1];
            var table = Ui.Box().Gap(20).With(
                Row(Icon.Target, "Daño al robot rival", own.Damage, other.Damage).Appear(260),
                Row(Icon.Troop, "Tropas destruidas", own.Kills, other.Kills).Appear(310),
                Row(Icon.Scrap, "Chatarra ganada", own.Scrap, other.Scrap).Appear(360),
                Row(Icon.Clear, "Ataques fallados", own.Missed, other.Missed, lessIsBetter: true).Appear(410));

            var panel = Ui.Box(padding: 32).Size(1240).Skin(Palette.Panel, color, 2, 22).With(top, table);
            var advice = summary.Advice(state);
            // El premio ocupa el lugar del consejo: es la noticia de esa partida.
            if (prize != null) panel.Add(prize.Gap(18).Appear(480));
            else if (advice != null)
            {
                var text = Ui.Text(advice, Ui.Strong).Gap(0, 12);
                text.style.flexShrink = text.style.flexGrow = 1;
                panel.Add(Ui.Row(new IconView(won ? Icon.Up : Icon.Plan, 26, color), text).Pad(14).Skin(Palette.PanelLight, accent: color).Gap(18).Appear(480));
            }
            var row = Ui.Row(buttons).Gap(24);
            row.style.justifyContent = Justify.Center;
            panel.Add(row);
            return panel;
        }

        /// <summary>Lo que se acaba de desbloquear en el torneo.</summary>
        public static VisualElement Prize(Catalog catalog, RivalDef rival, bool finished, Portraits portraits)
        {
            var tiles = Ui.Box(row: true).Gap(10);
            void Tile(string name, string kind, VisualElement art, string help)
            {
                var tile = Ui.Box().Skin(Palette.Background, Palette.Scrap, interactive: true).Pad(3);
                tile.style.flexGrow = tile.style.flexShrink = 1;
                tile.style.flexBasis = 0;
                tile.style.marginRight = tiles.childCount + 1 < rival.PrizeCards.Count + rival.PrizePieces.Count ? 8 : 0;
                tile.pickingMode = PickingMode.Position;
                art.style.width = Length.Percent(100);
                var text = Ui.Box(padding: 6).With(Ui.Text(name, Ui.Body, bold: true), Ui.Text(kind, Ui.Small, Palette.Muted));
                text.pickingMode = PickingMode.Ignore;
                tiles.Add(tile.With(art, text).Help(name, help, true));
            }
            foreach (var id in rival.PrizeCards)
            {
                var card = catalog.Cards[id];
                Tile(card.Name, "Carta · " + Texts.Kind(card), CardFace.Art(card, portraits, 270, 100), Details.Card(card, catalog.Rules));
            }
            foreach (var id in rival.PrizePieces)
            {
                var piece = catalog.Pieces[id];
                Tile(piece.Name, "Pieza · " + Texts.Slot(piece.Slot), portraits.View(id, 0, 270, 100), Details.Piece(piece, catalog.Rules));
            }
            var box = Ui.Box().With(Ui.Heading(finished ? "¡Ganaste el torneo! Desbloqueaste lo último" : "Desbloqueaste", Icon.Up, Palette.Scrap), tiles);
            box.name = "premio";
            return box;
        }

        private static Label Centered(Label label)
        {
            label.style.unityTextAlign = TextAnchor.MiddleCenter;
            return label;
        }

        private static VisualElement Fighter(MatchState state, int owner, string name, bool winner, bool loser, Portraits portraits)
        {
            var unit = state.MainOf(owner);
            var color = Palette.Of(owner);
            var view = portraits.Live("final-" + owner, unit.Main.Id, owner, winner, Robot, Robot, loser).Border(winner ? color : Palette.Line, winner ? 3 : 1);
            if (loser) view.style.opacity = 0.65f;
            int hp = Mathf.Max(0, unit.Hp);
            var bar = new LifeBar(color, 12).Set(hp, unit.MaxHp);
            var side = Ui.Box().Size(Robot);
            side.With(view, Ui.Row(new IconView(owner == 0 ? Icon.You : Icon.Enemy, 18, color), Ui.Text(name, Ui.Title, color, true).Gap(0, 8), Ui.Space(),
                loser || hp == 0 ? Ui.Text("Destruido", Ui.Strong, Palette.Muted, true) : Ui.Stat(Icon.Life, $"{hp}/{unit.MaxHp}", color, Ui.Strong)).Gap(10), bar.Gap(6));
            return side;
        }

        /// <summary>Compara a los dos: el mejor valor va resaltado y con marca, y las barras salen del centro.</summary>
        private static VisualElement Row(Icon icon, string label, int own, int other, bool lessIsBetter = false)
        {
            VisualElement Value(int value, int against, Color color, bool reversed)
            {
                bool better = value != against && value > against != lessIsBetter;
                var number = Ui.Text(value.ToString(), Ui.Title, better ? color : Palette.Muted, better).Size(56);
                number.style.unityTextAlign = TextAnchor.MiddleCenter;
                var check = better ? new IconView(Icon.Check, Ui.Strong, color) : Ui.Box().Size(Ui.Strong, Ui.Strong);
                var track = Ui.Box(Palette.Background).Size(height: 10);
                track.style.flexGrow = 1;
                track.style.alignItems = reversed ? Align.FlexStart : Align.FlexEnd;
                var fill = Ui.Box(better ? color : Palette.Line).Size(height: 10);
                fill.style.width = Length.Percent(100f * value / Mathf.Max(1, Mathf.Max(value, against)));
                track.Add(fill);
                var half = reversed ? Ui.Row(track, number, check) : Ui.Row(check, number, track);
                half.style.flexGrow = half.style.flexShrink = 1;
                half.style.flexBasis = 0;
                return half;
            }
            var middle = Ui.Row(new IconView(icon, Ui.Strong, Palette.Muted), Ui.Text(label, Ui.Strong).Gap(0, 8)).Size(260);
            middle.style.justifyContent = Justify.Center;
            return Ui.Row(Value(own, other, Palette.Mine, false), middle, Value(other, own, Palette.Rival, true)).Gap(6);
        }
    }
}
