using System;
using System.Linq;
using CardGame.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Pantalla previa a la partida para elegir piezas y cartas.</summary>
    public sealed class HangarScreen
    {
        public readonly VisualElement Root = Ui.Layer();

        private readonly Catalog _catalog;
        private readonly LoadoutEditor _editor;
        private readonly VisualElement _top = Ui.Box(Palette.Panel, 12, true), _pieces = Ui.Box(Palette.Panel, 14).Size(400);
        private readonly ScrollView _cards = new ScrollView(ScrollViewMode.Vertical);
        private readonly Action _close;

        public HangarScreen(Catalog catalog, LoadoutEditor editor, Action close)
        {
            _catalog = catalog;
            _editor = editor;
            _close = close;
            Root.pickingMode = PickingMode.Position;
            Root.style.backgroundColor = Palette.Background;
            _top.style.alignItems = Align.Center;
            _cards.style.flexGrow = 1;
            _cards.style.flexShrink = 1;
            _cards.style.marginLeft = 12;
            var body = Ui.Box(padding: 12, row: true);
            body.style.flexGrow = 1;
            body.style.flexShrink = 1;
            body.style.minHeight = 0;
            Root.With(_top, body.With(_pieces, _cards));
            Refresh();
        }

        private void Change(Action change) { change(); Refresh(); }

        private void Refresh()
        {
            Top();
            Pieces();
            Cards();
        }

        private void Top()
        {
            _top.Clear();
            var rules = _catalog.Rules;
            var deck = _editor.Current.Deck;
            var title = Ui.Box().With(Ui.Text("Hangar de " + _catalog.Mains[_editor.Current.MainId].Name, 30, Palette.Mine, true),
                Ui.Text(_editor.Problem ?? "Listo para jugar. Los cambios se guardan solos.", 17, _editor.Problem == null ? Palette.Good : Palette.Bad));
            title.style.flexGrow = 1;
            double average = deck.Count == 0 ? 0 : deck.Average(id => _catalog.Cards[id].Energy);
            _top.With(title, Counter("Piezas", _editor.Current.Hangar.Count, rules.HangarSize), Counter("Cartas", deck.Count, rules.DeckSize),
                Ui.Text($"Energía media {average:0.0}", 18, Palette.Muted).Gap(0, 24), Ui.Box().Size(24),
                Ui.Button("Vaciar mazo", () => Change(_editor.ClearDeck)), Ui.Button("Volver al original", () => Change(_editor.Restore)),
                Ui.Button("Listo", _close, Palette.Good, 22));
        }

        private static VisualElement Counter(string name, int count, int goal) =>
            Ui.Text($"{name} {count}/{goal}", 24, count == goal ? Palette.Good : Palette.Scrap, true).Gap(0, 24);

        private void Pieces()
        {
            _pieces.Clear();
            _pieces.Add(Ui.Text($"Piezas: elegí {_catalog.Rules.HangarSize}", 20, bold: true));
            foreach (Slot slot in Enum.GetValues(typeof(Slot)))
            {
                _pieces.Add(Ui.Text(Texts.Slot(slot), 17, Palette.Muted, true).Gap(12));
                foreach (var piece in _catalog.Pieces.Values.Where(p => p.Slot == slot))
                {
                    var id = piece.Id;
                    bool chosen = _editor.HasPiece(id);
                    var row = Ui.Box(chosen ? Palette.PanelLight : Palette.Background, 8).Round(6).Gap(6).Border(chosen ? Palette.Good : Palette.Line, chosen ? 2 : 1);
                    row.name = "pieza-" + id;
                    row.Help(piece.Name, Details.Piece(piece));
                    var head = Ui.Box(row: true).With(Ui.Text(piece.Name, 18, bold: true), Ui.Text(piece.Cost.ToString(), 20, Palette.Scrap, true));
                    head.style.justifyContent = Justify.SpaceBetween;
                    head.pickingMode = PickingMode.Ignore;
                    row.With(head, Ui.Text(Texts.Piece(piece), 15, Palette.Muted));
                    row.style.opacity = _editor.CanToggle(id) ? 1 : 0.5f;
                    row.RegisterCallback<ClickEvent>(_ => Change(() => _editor.TogglePiece(id)));
                    _pieces.Add(row);
                }
            }
        }

        private void Cards()
        {
            _cards.Clear();
            Section("Tropas", card => card.Kind == CardKind.Troop);
            Section("Ataques", card => card.Kind == CardKind.Attack || card.Kind == CardKind.Mine);
            Section("Defensas, buffs y debuffs", card => card.Kind == CardKind.Support);
        }

        private void Section(string title, Func<CardDef, bool> filter)
        {
            var cards = _catalog.Cards.Values.Where(filter).ToList();
            var grid = Ui.Box(row: true);
            grid.style.flexWrap = Wrap.Wrap;
            foreach (var card in cards) grid.Add(Card(card));
            _cards.Add(Ui.Text($"{title}: {cards.Sum(card => _editor.Copies(card.Id))}", 18, Palette.Muted, true).Gap(6, 4));
            _cards.Add(grid);
        }

        private VisualElement Card(CardDef card)
        {
            int copies = _editor.Copies(card.Id);
            var face = Ui.Box(copies > 0 ? Palette.PanelLight : Palette.Panel, 8).Round(8).Border(copies > 0 ? Palette.Good : Palette.Line, copies > 0 ? 2 : 1).Size(192, 206);
            face.name = "carta-" + card.Id;
            face.Help(card.Name, Details.Card(card, _catalog.Rules));
            face.style.marginLeft = face.style.marginRight = face.style.marginTop = face.style.marginBottom = 4;
            MatchHud.FillCard(face, card);

            var less = Step("-", copies > 0, () => _editor.RemoveCard(card.Id));
            var more = Step("+", _editor.CanAdd(card.Id), () => _editor.AddCard(card.Id));
            var row = Ui.Box(row: true).With(less, Ui.Text($"{copies}/{_catalog.Rules.MaxCopies}", 18, copies > 0 ? Palette.Text : Palette.Muted, true), more);
            row.style.justifyContent = Justify.SpaceBetween;
            row.style.alignItems = Align.Center;
            row.style.marginTop = StyleKeyword.Auto;
            return face.With(row);
        }

        private Button Step(string text, bool enabled, Action change)
        {
            var button = Ui.Button(text, () => Change(change), size: 20).Pad(0).Size(44, 32);
            button.SetEnabled(enabled);
            button.style.opacity = enabled ? 1 : 0.3f;
            return button;
        }
    }
}
