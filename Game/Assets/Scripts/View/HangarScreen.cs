using System;
using System.Linq;
using CardGame.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Pantalla previa a la partida para elegir piezas, cartas y colores.</summary>
    public sealed class HangarScreen
    {
        public readonly VisualElement Root = Ui.Layer();

        private readonly Catalog _catalog;
        private readonly LoadoutEditor _editor;
        private readonly VisualElement _top = Ui.Box(Palette.Panel, 14, true), _pieces = Ui.Box(padding: 16).Size(430).Skin(Palette.Panel, cut: 16, accent: Palette.Scrap);
        private readonly ScrollView _cards = Ui.Scroll();
        private readonly VisualElement _tabs = Ui.Box(row: true);
        private bool _showCards, _showPaint;
        private readonly Livery _livery;
        private PaintPanel _paint;
        private int _filter;
        private readonly Action _close;
        private readonly Portraits _portraits;

        private readonly string _mode;

        public HangarScreen(Catalog catalog, LoadoutEditor editor, Livery livery, Portraits portraits, string mode, Action close)
        {
            _mode = mode;
            _catalog = catalog;
            _editor = editor;
            _livery = livery;
            _close = close;
            _portraits = portraits;
            Root.pickingMode = PickingMode.Position;
            Root.style.backgroundColor = Palette.Background;
            _top.style.alignItems = Align.Center;
            _top.style.paddingLeft = _top.style.paddingRight = 28;
            var catalogue = Ui.Box();
            catalogue.style.flexGrow = catalogue.style.flexShrink = 1;
            catalogue.style.flexBasis = 0;
            catalogue.style.minHeight = 0;
            catalogue.style.marginLeft = 12;
            _tabs.style.alignItems = Align.Center;
            _tabs.style.marginBottom = 6;
            _cards.style.flexBasis = 0;
            catalogue.With(_tabs, _cards);
            var body = Ui.Box(padding: 12, row: true);
            body.style.flexGrow = 1;
            body.style.flexShrink = 1;
            body.style.minHeight = 0;
            Root.With(_top, body.With(_pieces, catalogue));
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
            Chosen();
            Tabs();
            Catalogue();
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

        private static Color ColorOf(Tier tier) => tier == Tier.Elite ? Palette.Energy : tier == Tier.Advanced ? Palette.Mine : Palette.Muted;

        /// <summary>Uno, dos o tres rombos: la categoría se reconoce sin depender del color.</summary>
        private static VisualElement Pips(Tier tier)
        {
            var row = Ui.Row();
            for (int i = 0; i <= (int)tier; i++)
            {
                var pip = new VisualElement { pickingMode = PickingMode.Ignore }.Size(9, 9);
                pip.style.backgroundColor = ColorOf(tier);
                pip.style.rotate = new Rotate(45);
                pip.style.marginLeft = 6;
                row.Add(pip);
            }
            return row;
        }

        /// <summary>Lo elegido, siempre a la vista mientras se recorre el catálogo.</summary>
        private void Chosen()
        {
            _pieces.Clear();
            int goal = _catalog.Rules.HangarSize, count = _editor.Current.Hangar.Count;
            _pieces.Add(Ui.Text($"Tu equipo: {count} de {goal}", Ui.Title, bold: true));
            _pieces.Add(Ui.Text(count < goal ? "Elegí las que faltan en la pestaña Piezas." : "En la partida las comprás con chatarra. Tocá una para sacarla.", Ui.Small, Palette.Muted).Gap(4));
            foreach (Slot slot in Enum.GetValues(typeof(Slot)))
            {
                _pieces.Add(Ui.Text(Texts.Slot(slot), 17, Palette.Muted, true).Gap(14));
                var chosen = _editor.Current.Hangar.Select(id => _catalog.Pieces[id]).Where(p => p.Slot == slot).OrderBy(p => p.Cost).ToList();
                if (chosen.Count == 0) _pieces.Add(Ui.Text("Ninguna", Ui.Body, Palette.Muted).Gap(6));
                foreach (var piece in chosen)
                {
                    var id = piece.Id;
                    var text = Ui.Box().Gap(0, 12).With(Ui.Line(piece.Name, Ui.Strong, bold: true), Ui.Line(Texts.Piece(piece), Ui.Small, Palette.Muted));
                    text.pickingMode = PickingMode.Ignore;
                    text.style.flexGrow = text.style.flexShrink = 1;
                    text.style.flexBasis = 0;
                    text.style.minWidth = 0;
                    var row = Ui.Row(_portraits.View(id, 0, 74, 54), text, Ui.Stat(Icon.Scrap, piece.Cost.ToString(), Palette.Scrap, 20)).Pad(6).Gap(6);
                    row.style.paddingRight = 12;
                    row.pickingMode = PickingMode.Position;
                    row.Skin(Palette.PanelLight, Palette.Good, 2, 8, interactive: true);
                    row.name = "elegida-" + id;
                    row.Help(piece.Name, Details.Piece(piece, _catalog.Rules));
                    row.OnPress(() => Change(() => _editor.TogglePiece(id)));
                    _pieces.Add(row);
                }
            }
        }

        /// <summary>Pestañas del catálogo y, al lado, los filtros de la que esté abierta.</summary>
        private void Tabs()
        {
            _tabs.Clear();
            Button Tab(string text, string name, bool on, Color color, Action pick, int size)
            {
                var button = Ui.Button(text, () => { pick(); _cards.scrollOffset = Vector2.zero; Refresh(); Root.schedule.Execute(() => Root.Q(name)?.Focus()); }, on ? color : (Color?)null, size);
                button.name = name;
                return button;
            }
            void Open(bool cards, bool paint) { _showCards = cards; _showPaint = paint; _filter = 0; }
            _tabs.With(Tab("Piezas", "ver-piezas", !_showCards && !_showPaint, Palette.Scrap, () => Open(false, false), Ui.Title), Tab("Cartas", "ver-cartas", _showCards, Palette.Scrap, () => Open(true, false), Ui.Title),
                Tab("Colores", "ver-colores", _showPaint, Palette.Scrap, () => Open(false, true), Ui.Title), Ui.Box().Size(28));
            if (_showPaint) return;
            var names = _showCards ? new[] { "Todas", "Tropas", "Ataques", "Soporte" } : new[] { "Todas", "Armas", "Armaduras", "Piernas" };
            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                _tabs.Add(Tab(names[i], "filtro-" + i, _filter == i, Palette.Mine, () => _filter = index, Ui.Body));
            }
        }

        private void Catalogue()
        {
            _cards.Clear();
            if (_showPaint)
            {
                _cards.Add((_paint = _paint ?? new PaintPanel(_editor.Current.MainId, _livery, _portraits)).Root);
                return;
            }
            // El robot en vivo solo gasta mientras se lo está pintando.
            if (_paint != null) _portraits.CloseStage();
            _paint = null;
            if (_showCards)
            {
                if (_filter == 0 || _filter == 1) Section("Tropas", card => card.Kind == CardKind.Troop);
                if (_filter == 0 || _filter == 2) Section("Ataques", card => card.Kind == CardKind.Attack || card.Kind == CardKind.Mine);
                if (_filter == 0 || _filter == 3) Section("Defensas, buffs y debuffs", card => card.Kind == CardKind.Support);
                return;
            }
            Shelf(Tier.Basic, "Básicas", "Baratas y simples, para arrancar rápido.");
            Shelf(Tier.Advanced, "Avanzadas", "Más fuertes, y rinden según cómo juegues.");
            Shelf(Tier.Elite, "Élite", "Las más potentes: hay que ahorrar para tenerlas.");
        }

        /// <summary>Piezas de una categoría. Primero la ideal para este robot y después por precio.</summary>
        private void Shelf(Tier tier, string title, string about)
        {
            string main = _editor.Current.MainId;
            var pieces = _catalog.Pieces.Values.Where(p => p.Tier == tier && (_filter == 0 || (int)p.Slot == _filter - 1)).OrderBy(p => p.BestFor == main ? 0 : 1).ThenBy(p => p.Slot).ThenBy(p => p.Cost).ToList();
            if (pieces.Count == 0) return;
            var pips = Pips(tier);
            pips.style.marginRight = 14;
            _cards.Add(Ui.Row(pips, Ui.Text(title, Ui.Title, ColorOf(tier), true), Ui.Text(about, Ui.Body, Palette.Muted).Gap(0, 14)).Gap(10, 4));
            var grid = Ui.Box(row: true);
            grid.style.flexWrap = Wrap.Wrap;
            foreach (var piece in pieces) grid.Add(Item(piece, piece.BestFor == main));
            _cards.Add(grid);
        }

        private VisualElement Item(PieceDef piece, bool ideal)
        {
            var id = piece.Id;
            bool chosen = _editor.HasPiece(id);
            var holder = _editor.LockedBy(id);
            const float width = 194;
            var color = ColorOf(piece.Tier);
            var face = Ui.Box().Size(width, 212).Skin(chosen ? Palette.PanelLight : Palette.Panel, chosen ? Palette.Good : ideal ? Palette.Scrap : Palette.Line, chosen ? 3 : ideal ? 2 : 1, 0, interactive: true).Pad(3);
            face.name = "pieza-" + id;
            face.style.marginLeft = face.style.marginRight = face.style.marginTop = face.style.marginBottom = 4;
            string name = _catalog.Mains[_editor.Current.MainId].Name;
            face.Help(piece.Name, (ideal ? $"Ideal para {name}: combina con su pasiva y su forma de jugar.\n\n" : "") + Details.Piece(piece, _catalog.Rules));

            var art = _portraits.View(id, 0, width - 6, 88);
            art.style.borderBottomColor = color;
            art.style.borderBottomWidth = 2;
            art.With(Ui.Stat(Icon.Scrap, piece.Cost.ToString(), Palette.Scrap, 20).At(6, 6), Pips(piece.Tier).At(top: 12, right: 8));
            var text = Ui.Box().With(Ui.Line(piece.Name, Ui.Body, bold: true), Ui.Text(Texts.Piece(piece), Ui.Small, Palette.Muted).Gap(2));
            text.pickingMode = PickingMode.Ignore;
            text.style.paddingLeft = text.style.paddingRight = 7;
            text.style.paddingTop = 5;
            face.With(art, text);

            var state = holder != null ? Locked(holder)
                : chosen ? Ui.Row(new IconView(Icon.Check, Ui.Body, Palette.Good), Ui.Text(ideal ? "Elegida · Ideal" : "Elegida", Ui.Body, Palette.Good, true).Gap(0, 8))
                : ideal ? Ui.Text("Ideal para " + name, Ui.Body, Palette.Scrap, true) : Ui.Text(Texts.Slot(piece.Slot), Ui.Small, Palette.Muted);
            state.style.marginTop = StyleKeyword.Auto;
            state.style.marginLeft = 7;
            state.style.marginBottom = 6;
            face.Add(state);
            // Lo bloqueado se atenúa solo en la foto: el texto dice cómo conseguirlo y tiene que leerse.
            if (holder != null) art.style.opacity = 0.35f;
            else face.style.opacity = _editor.CanToggle(id) ? 1 : 0.6f;
            face.OnPress(() => Change(() => _editor.TogglePiece(id)));
            return face;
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
