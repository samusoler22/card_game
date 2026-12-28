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
        private readonly VisualElement _top = Ui.Box(Palette.Panel, 14, true), _pieces = Ui.Box(padding: 16).Size(430).Skin(Palette.Panel, cut: 16, accent: Palette.Scrap);
        private readonly ScrollView _cards = Ui.Scroll();
        private readonly Action _close;
        private readonly Portraits _portraits;

        private readonly string _mode;

        public HangarScreen(Catalog catalog, LoadoutEditor editor, Portraits portraits, string mode, Action close)
        {
            _mode = mode;
            _catalog = catalog;
            _editor = editor;
            _close = close;
            _portraits = portraits;
            Root.pickingMode = PickingMode.Position;
            Root.style.backgroundColor = Palette.Background;
            _top.style.alignItems = Align.Center;
            _top.style.paddingLeft = _top.style.paddingRight = 28;
            _cards.style.marginLeft = 12;
            var body = Ui.Box(padding: 12, row: true);
            body.style.flexGrow = 1;
            body.style.flexShrink = 1;
            body.style.minHeight = 0;
            Root.With(_top, body.With(_pieces, _cards));
            Refresh();
        }

        private void Change(Action change)
        {
            string focused = (Root.focusController?.focusedElement as VisualElement)?.name;
            change();
            Refresh();
            if (!string.IsNullOrEmpty(focused)) Root.schedule.Execute(() => Root.Q(focused)?.Focus());
        }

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
            var problem = _editor.Problem;
            var status = problem == null ? Palette.Good : Palette.Bad;
            var title = Ui.Box().With(Ui.Text("Hangar de " + _catalog.Mains[_editor.Current.MainId].Name + " · " + _mode, 30, Palette.Mine, true),
                Ui.Row(new IconView(problem == null ? Icon.Check : Icon.Threat, Ui.Body, status), Ui.Text(problem ?? "Listo para jugar. Los cambios se guardan solos.", Ui.Body, status).Gap(0, 8)));
            title.style.flexGrow = 1;
            _top.With(title, Counter("Piezas", _editor.Current.Hangar.Count, rules.HangarSize), Counter("Cartas", deck.Count, rules.DeckSize), Curve().Gap(0, 28), Ui.Box().Size(24),
                Ui.Button("Vaciar mazo", () => Change(_editor.ClearDeck)), Ui.Button("Volver al original", () => Change(_editor.Restore)),
                Ui.Button("Listo", _close, Palette.Good, Ui.Title, Icon.Check));
        }

        /// <summary>Cuántas cartas hay de cada costo: muestra de un vistazo si el mazo es caro.</summary>
        private VisualElement Curve()
        {
            var costs = _editor.Current.Deck.Select(id => _catalog.Cards[id].Energy).ToList();
            var bars = Ui.Box(row: true);
            bars.style.alignItems = Align.FlexEnd;
            for (int cost = 1; cost <= Mathf.Max(5, costs.DefaultIfEmpty(0).Max()); cost++)
            {
                int count = costs.Count(c => c == cost);
                var bar = Ui.Box(Palette.Mine).Size(20, 2 + count * 3);
                var column = Ui.Box().Gap(0, 5).With(bar, Ui.Text(cost.ToString(), Ui.Small, Palette.Muted));
                column.style.alignItems = Align.Center;
                bars.Add(column);
            }
            double average = costs.Count == 0 ? 0 : costs.Average();
            return Ui.Row(Ui.Box().With(Ui.Text("Costo medio", Ui.Small, Palette.Muted), Ui.Text($"{average:0.0}", Ui.Title, bold: true)), bars.Gap(0, 8));
        }

        private static VisualElement Counter(string name, int count, int goal) =>
            Ui.Row(new IconView(count == goal ? Icon.Check : Icon.Threat, 20, count == goal ? Palette.Good : Palette.Scrap), Ui.Text($"{name} {count}/{goal}", Ui.Title, count == goal ? Palette.Good : Palette.Scrap, true).Gap(0, 8)).Gap(0, 28);

        private void Pieces()
        {
            _pieces.Clear();
            _pieces.Add(Ui.Text($"Piezas: elegí {_catalog.Rules.HangarSize}", Ui.Title, bold: true));
            foreach (Slot slot in Enum.GetValues(typeof(Slot)))
            {
                _pieces.Add(Ui.Text(Texts.Slot(slot), 17, Palette.Muted, true).Gap(12));
                foreach (var piece in _catalog.Pieces.Values.Where(p => p.Slot == slot))
                {
                    var id = piece.Id;
                    bool chosen = _editor.HasPiece(id);
                    var holder = _editor.LockedBy(id);
                    var text = Ui.Box().Gap(0, 12).With(Ui.Line(piece.Name, Ui.Strong, bold: true), holder == null ? Ui.Text(Texts.Piece(piece), Ui.Small, Palette.Muted) : Locked(holder));
                    text.pickingMode = PickingMode.Ignore;
                    text.style.flexGrow = text.style.flexShrink = 1;
                    text.style.flexBasis = 0;
                    var row = Ui.Row(_portraits.View(id, 0, 74, 58), text, Ui.Stat(Icon.Scrap, piece.Cost.ToString(), Palette.Scrap, 20),
                        chosen ? new IconView(Icon.Check, 20, Palette.Good).Gap(0, 10) : Ui.Box().Size(30)).Pad(6).Gap(6);
                    row.style.paddingLeft = row.style.paddingRight = 10;
                    row.pickingMode = PickingMode.Position;
                    row.Skin(chosen ? Palette.PanelLight : Palette.Background, chosen ? Palette.Good : Palette.Line, chosen ? 2 : 1, 8, interactive: true);
                    row.name = "pieza-" + id;
                    row.Help(piece.Name, Details.Piece(piece));
                    // Lo bloqueado se atenúa solo en la foto: el texto dice cómo conseguirlo y tiene que leerse.
                    if (holder != null) row[0].style.opacity = 0.35f;
                    else row.style.opacity = _editor.CanToggle(id) ? 1 : 0.5f;
                    row.OnPress(() => Change(() => _editor.TogglePiece(id)));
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
            const float width = 194;
            var face = Ui.Box().Size(width, 244).Skin(copies > 0 ? Palette.PanelLight : Palette.Panel, copies > 0 ? Palette.Good : Palette.Line, copies > 0 ? 3 : 1, 0, interactive: true);
            face.name = "carta-" + card.Id;
            face.Help(card.Name, Details.Card(card, _catalog.Rules));
            face.style.marginLeft = face.style.marginRight = face.style.marginTop = face.style.marginBottom = 4;
            CardFace.Fill(face, card, _portraits, width);

            var holder = _editor.LockedBy(card.Id);
            if (holder != null)
            {
                face[0].style.opacity = 0.35f;
                var locked = Locked(holder).Pad(8);
                locked.style.marginTop = StyleKeyword.Auto;
                return face.With(locked);
            }

            var less = Step("-", "menos-" + card.Id, copies > 0, () => _editor.RemoveCard(card.Id));
            var more = Step("+", "mas-" + card.Id, _editor.CanAdd(card.Id), () => _editor.AddCard(card.Id));
            var row = Ui.Box(row: true).With(less, Ui.Text($"{copies}/{_catalog.Rules.MaxCopies}", 18, copies > 0 ? Palette.Text : Palette.Muted, true), more);
            row.style.justifyContent = Justify.SpaceBetween;
            row.style.alignItems = Align.Center;
            row.style.marginTop = StyleKeyword.Auto;
            return face.With(row);
        }

        private static VisualElement Locked(RivalDef holder) =>
            Ui.Row(new IconView(Icon.Lock, Ui.Body, Palette.Rival), Ui.Text("Vencé a " + holder.Name, Ui.Body, Palette.Rival, true).Gap(0, 8));

        private Button Step(string text, string name, bool enabled, Action change)
        {
            var button = Ui.Button(text, () => Change(change), size: 20).Pad(0).Size(52, 44);
            button.name = name;
            button.style.minHeight = 44;
            button.SetEnabled(enabled);
            button.style.opacity = enabled ? 1 : 0.3f;
            return button;
        }
    }
}
