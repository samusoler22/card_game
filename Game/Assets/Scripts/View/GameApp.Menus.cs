using System;
using CardGame.AI;
using CardGame.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Menú principal y la pantalla propia de cada modo.</summary>
    public sealed partial class GameApp
    {
        private TitleScene _title;
        private static Texture2D _shade;

        /// <summary>Menú principal: solo lleva a otras pantallas. Detrás, los robots pelean.</summary>
        public void ShowMenu()
        {
            var page = Page("menu", Color.clear);
            if (_title == null) _title = TitleScene.Create(_catalog, Art, BoardCamera, _colors);
            var shade = Ui.Layer();
            shade.style.backgroundImage = Shade();
            shade.style.backgroundSize = new BackgroundSize(Length.Percent(100), Length.Percent(100));
            page.Add(shade);

            var name = Ui.Box().Gap(70).With(Ui.Text("SCRAP", 160, bold: true), Slashes().Gap(-18), Ui.Text("BATTLE ARENA", 72, Palette.Muted, true).Gap(4),
                Ui.Text("Combate táctico de cartas", 24, Palette.Muted).Gap(6));
            var list = Ui.Box().Size(520).Gap(32);
            var entries = new[]
            {
                Entry("Torneo", _tournament.Finished ? "Ganado: todo desbloqueado" : $"{_tournament.Wins} de {_catalog.Rivals.Count} rivales vencidos", "ir-torneo", Icon.Flag, Palette.Scrap, () => OpenMode(false)),
                Entry("Modo libre", "Cualquier rival, con todas las cartas y piezas", "ir-libre", Icon.Target, Palette.Mine, () => OpenMode(true)),
                Entry("Tutorial", Progress.Tutorial ? null : "Opcional: una pelea guiada de 3 turnos", "ir-tutorial", Icon.Plan, Progress.Tutorial ? Palette.Muted : Palette.Good, StartTutorial),
                Entry("Cómo se juega", null, "ayuda-general", Icon.Cards, Palette.Muted, ShowHelp),
                Entry("Opciones", null, "opciones", Icon.Chip, Palette.Muted, ShowOptions),
                Entry("Salir", null, "salir", Icon.Clear, Palette.Muted, Quit)
            };
            for (int i = 0; i < entries.Length; i++) list.Add(Ui.Box().With(entries[i]).Appear(120 + i * 60));
            page.With(name.Appear(40), list);
            Present(page, "menu", "ir-torneo");
        }

        /// <summary>Oscurece la izquierda, donde va el menú, y deja limpia la pelea.</summary>
        private static Texture2D Shade()
        {
            if (_shade != null) return _shade;
            _shade = new Texture2D(128, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            for (int x = 0; x < 128; x++)
            {
                var color = Palette.Background;
                color.a = Mathf.SmoothStep(0.94f, 0, Mathf.Clamp01((x / 127f - 0.12f) / 0.4f));
                _shade.SetPixel(x, 0, color);
            }
            _shade.Apply();
            return _shade;
        }

        /// <summary>Franjas inclinadas con los colores de los dos bandos.</summary>
        private static VisualElement Slashes()
        {
            var view = Ui.Box().Size(520, 14);
            view.pickingMode = PickingMode.Ignore;
            view.generateVisualContent += context =>
            {
                var p = context.painter2D;
                void Bar(float x, float width, Color color)
                {
                    p.fillColor = color;
                    p.BeginPath();
                    p.MoveTo(new Vector2(x + 8, 0));
                    p.LineTo(new Vector2(x + width + 8, 0));
                    p.LineTo(new Vector2(x + width, 14));
                    p.LineTo(new Vector2(x, 14));
                    p.ClosePath();
                    p.Fill();
                }
                Bar(0, 300, Palette.Mine);
                Bar(312, 120, Palette.Rival);
                for (int i = 0; i < 3; i++) Bar(444 + i * 22, 10, Palette.Rival);
            };
            return view;
        }

        private static VisualElement Entry(string title, string detail, string name, Icon icon, Color color, Action go)
        {
            var text = Ui.Box().Gap(0, 20).With(Ui.Text(title, 28, bold: true), detail == null ? null : Ui.Text(detail, Ui.Strong, Palette.Muted));
            text.pickingMode = PickingMode.Ignore;
            var entry = Ui.Row(new IconView(icon, 30, color), text).Size(520, detail == null ? 64 : 94).Gap(10);
            entry.style.paddingLeft = 26;
            entry.pickingMode = PickingMode.Position;
            var fill = Palette.Panel;
            fill.a = 0.85f;
            entry.Skin(fill, Palette.Line, 1, 14, color, interactive: true).OnPress(go);
            if (!Preferences.LessMotion)
            {
                entry.style.transitionProperty = new System.Collections.Generic.List<StylePropertyName> { "translate" };
                entry.style.transitionDuration = new System.Collections.Generic.List<TimeValue> { new TimeValue(140, TimeUnit.Millisecond) };
                entry.RegisterCallback<PointerEnterEvent>(_ => entry.style.translate = new Translate(14, 0));
                entry.RegisterCallback<PointerLeaveEvent>(_ => entry.style.translate = new Translate(0, 0));
            }
            return Named(entry, name);
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>Entra a un modo desde el menú principal.</summary>
        public void OpenMode(bool free)
        {
            _free = free;
            // En el torneo se propone el próximo rival; si ya se ganó, el primero.
            if (!free) _rival = _tournament.Finished ? 0 : _tournament.Wins;
            ShowSelection();
        }

        /// <summary>Elige el robot propio del modo actual.</summary>
        public void ChooseRobot(string mainId)
        {
            _loadout = _catalog.StarterLoadouts.FindIndex(loadout => loadout.MainId == mainId);
            ShowSelection();
        }

        /// <summary>Pantalla del modo actual, donde se elige robot y rival.</summary>
        public void ShowSelection()
        {
            // Al redibujar, el foco del teclado vuelve a donde estaba.
            string focused = (_root.focusController?.focusedElement as VisualElement)?.name;
            string screen = _free ? "libre" : "torneo";
            var page = Page(screen, new Color(Palette.Background.r, Palette.Background.g, Palette.Background.b, 0.6f));
            page.RegisterCallback<NavigationCancelEvent>(_ => ShowMenu());
            if (_free) FreeMode(page); else TournamentMode(page);
            Present(page, screen, focused ?? "jugar");
        }

        private void TournamentMode(VisualElement page)
        {
            int count = _catalog.Rivals.Count;
            page.Add(Header("TORNEO", "Vencé a los rivales en orden. Cada uno entrega cartas y piezas.",
                Ui.Text(_tournament.Finished ? "¡Torneo ganado!" : $"{_tournament.Wins} de {count} vencidos", Ui.Title, Palette.Scrap, true),
                _tournament.Wins > 0 ? Named(Ui.Button("Reiniciar torneo", AskReset).Gap(0, 20), "reiniciar") : null));

            var route = Ui.Box(row: true).Gap(24);
            route.style.justifyContent = Justify.SpaceBetween;
            for (int i = 0; i < count; i++)
            {
                int index = i;
                var rival = _catalog.Rivals[i];
                bool open = _tournament.CanFace(i), beaten = i < _tournament.Wins;
                if (i > 0)
                {
                    var arrow = Ui.Box().Size(24).With(new IconView(Icon.Move, 22, open ? Palette.Scrap : Palette.Line));
                    arrow.style.alignItems = Align.Center;
                    arrow.style.justifyContent = Justify.Center;
                    route.Add(arrow);
                }
                var text = RivalText(rival, i);
                text.style.flexGrow = 1;
                text.Insert(2, Ui.Text("Arena: " + Board.Find(rival.Arena).Name, Ui.Body, Palette.Muted));
                text.Add(!open ? State(Icon.Lock, $"Vencé a {_catalog.Rivals[i - 1].Name} para enfrentarlo", Palette.Rival)
                    : beaten ? State(Icon.Check, "Vencido", Palette.Good) : State(Icon.Target, "Próximo rival", Palette.Scrap));
                text.Add(Ui.Text((beaten ? "Ya ganaste: " : "Premio: ") + PrizeNames(rival), Ui.Body, beaten ? Palette.Muted : Palette.Scrap).Gap(6));
                var view = RivalSplash(i, 260, 230);
                view.style.opacity = open ? 1 : 0.35f;
                var option = Option("rival-" + rival.Id, _rival == i, Palette.Rival, () => _rival = index).Size(270, 526);
                Lock(option, open);
                route.Add(Picture(option, view).With(text));
            }

            var right = Ui.Box().Gap(0, 20).With(HangarButton(true), Levels().Gap(12), PlayButton().Gap(12));
            var bottom = Ui.Box(row: true).With(Ui.Box().With(Ui.Heading("Tu robot", Icon.You, Palette.Mine),
                Ui.Box(row: true).Gap(10).With(Robots(8, 112, 100), RobotInfo().Size(390, 278))), Ui.Space(), right);
            bottom.style.alignItems = Align.FlexEnd;
            page.With(route, Ui.Space(), bottom);
        }

        private void FreeMode(VisualElement page)
        {
            page.Add(Header("MODO LIBRE", "Elegí rival y arena. Tenés todas las cartas y piezas."));
            var rivals = Ui.Box(row: true).Gap(4);
            rivals.style.flexWrap = Wrap.Wrap;
            rivals.style.justifyContent = Justify.SpaceBetween;
            for (int i = 0; i < _catalog.Rivals.Count; i++)
            {
                int index = i;
                var rival = _catalog.Rivals[i];
                var text = RivalText(rival, i);
                text.style.flexGrow = text.style.flexShrink = 1;
                text.style.flexBasis = 0;
                var option = Option("rival-" + rival.Id, _rival == i, Palette.Rival, () => _rival = index).Size(404, 198).Gap(8);
                option.style.flexDirection = FlexDirection.Row;
                rivals.Add(Picture(option, RivalSplash(i, 150, 188)).With(text));
            }
            page.With(Ui.Box(row: true).Gap(28).With(
                    Column().With(Ui.Heading("Tu robot", Icon.You, Palette.Mine), Robots(6, 134, 122).Gap(12), RobotInfo(), HangarButton().Gap(12)),
                    Column().Gap(0, 48).With(Ui.Heading("Rival", Icon.Enemy, Palette.Rival), rivals, Levels().Gap(12))),
                Ui.Space(), Ui.Row(Ui.Box().With(Ui.Heading("Arena", Icon.Flag, Palette.Scrap), Arenas().Gap(8)), Ui.Space(), PlayButton()));
        }

        /// <summary>Elige la arena del modo libre; nulo, una al azar en cada partida.</summary>
        public void ChooseArena(string id)
        {
            _arena = id;
            ShowSelection();
        }

        private VisualElement Arenas()
        {
            var row = Ui.Box(row: true);
            void Add(string id, string title, string detail, VisualElement picture)
            {
                bool chosen = _arena == id;
                var name = Ui.Row(Ui.Text(title, Ui.Body, chosen ? Palette.Scrap : Palette.Text, true), Ui.Space(), chosen ? new IconView(Icon.Check, Ui.Body, Palette.Scrap) : null);
                var text = Ui.Box().Gap(0, 10).With(name, Ui.Text(detail, Ui.Small, Palette.Muted).Gap(3));
                text.pickingMode = PickingMode.Ignore;
                text.style.flexGrow = text.style.flexShrink = 1;
                text.style.flexBasis = 0;
                var option = Option("arena-" + (id ?? "azar"), chosen, Palette.Scrap, () => _arena = id).Size(268, 102);
                option.style.flexDirection = FlexDirection.Row;
                option.style.marginRight = 8;
                row.Add(option.With(picture, text));
            }
            foreach (var board in Board.All) Add(board.Id, board.Name, board.Description, ArenaLook.Map(board, 91));
            var random = Ui.Box(Palette.Art).Size(91, 91).With(Ui.Text("?", 52, Palette.Muted, true));
            random.style.alignItems = Align.Center;
            random.style.justifyContent = Justify.Center;
            random.pickingMode = PickingMode.Ignore;
            Add(null, "Al azar", "Una distinta en cada partida.", random);
            return row;
        }

        /// <summary>Todos los robots en filas; los datos del elegido van aparte, en RobotInfo.</summary>
        private VisualElement Robots(int columns, float width, float height)
        {
            var grid = Ui.Box();
            VisualElement row = null;
            for (int i = 0; i < _catalog.StarterLoadouts.Count; i++)
            {
                int index = i;
                if (i % columns == 0) grid.Add(row = Ui.Box(row: true));
                var main = _catalog.Mains[_catalog.StarterLoadouts[i].MainId];
                var title = Ui.Row(Ui.Text(main.Name, Ui.Body, _loadout == i ? Palette.Mine : Color.white, true).Outlined(), Ui.Space(), _loadout == i ? new IconView(Icon.Check, Ui.Body, Palette.Mine) : null);
                title.pickingMode = PickingMode.Ignore;
                title.style.paddingLeft = title.style.paddingRight = 8;
                title.At(left: 5, right: 5, bottom: 8);
                var option = Option("robot-" + main.Id, _loadout == i, Palette.Mine, () => _loadout = index).Size(width, height + 36).Help(main.Name, Texts.Passive(main, _catalog.Rules), true);
                option.style.marginRight = option.style.marginBottom = 8;
                row.Add(Picture(option, _portraits.Splash(main.Id, 0, _catalog.StarterLoadouts[i].Hangar[0], width - 10, height + 26)).With(title));
            }
            return grid;
        }

        private VisualElement RobotInfo()
        {
            var main = _catalog.Mains[_catalog.StarterLoadouts[_loadout].MainId];
            var info = Ui.Box(padding: 14).With(Ui.Row(Ui.Text(main.Name, 26, Palette.Mine, true), Ui.Space(), Stats(main)),
                Ui.Text(Texts.Passive(main, _catalog.Rules), Ui.Strong).Gap(8), DeckName(_loadout));
            info.name = "robot-elegido";
            return info.Skin(Palette.Panel, Palette.Line, 1, 10);
        }

        /// <summary>Página vacía a pantalla completa. Los robots solo se conservan al redibujar la misma pantalla.</summary>
        private VisualElement Page(string screen, Color background)
        {
            Clear(screen == "menu");
            if (_screen != screen) _portraits.CloseStage();
            var page = Named(Ui.Layer(), "pagina");
            page.pickingMode = PickingMode.Position;
            page.style.backgroundColor = background;
            page.style.paddingLeft = page.style.paddingRight = 72;
            page.style.paddingTop = page.style.paddingBottom = 40;
            return page;
        }

        private void Present(VisualElement page, string screen, string focus)
        {
            _root.Add(page);
            // Solo al entrar: si se cambió una opción, la pantalla ya estaba a la vista.
            if (_screen != screen) page.Appear();
            _screen = screen;
            Sound.Music(Track.Menu);
            // El foco recién se puede dar cuando el elemento ya está ubicado.
            page.schedule.Execute(() => (page.Q(focus) ?? page.Q("jugar"))?.Focus());
        }

        private VisualElement Header(string title, string detail, params VisualElement[] right)
        {
            var header = Ui.Row(Named(Ui.Button("Volver", ShowMenu, key: "Esc"), "volver"),
                Ui.Box().Gap(0, 24).With(Ui.Text(title, 48, bold: true), Ui.Text(detail, Ui.Strong, Palette.Muted)), Ui.Space());
            return header.With(right);
        }

        private VisualElement RivalText(RivalDef rival, int index)
        {
            var text = Ui.Box(padding: 14).With(Head($"{index + 1}. {rival.Name}", _rival == index, Palette.Rival),
                Ui.Text("Usa a " + _catalog.Mains[rival.Loadout.MainId].Name, Ui.Body, Palette.Muted).Gap(2), Ui.Text(Words.Paint(rival.Description), Ui.Body).Gap(6));
            text.pickingMode = PickingMode.Ignore;
            return text;
        }

        private static VisualElement Stats(MainDef main) =>
            Ui.Row(Ui.Stat(Icon.Life, main.Hp.ToString(), Palette.Good, 20, "Vida"), Ui.Stat(Icon.Move, main.Move.ToString(), Palette.Good, 20, "Movimiento").Gap(0, 20));

        private Label DeckName(int loadout) =>
            Ui.Text($"Mazo: {(_editors[loadout].IsOriginal ? _catalog.StarterLoadouts[loadout].Name : "armado por vos")}", Ui.Body, Palette.Muted).Gap(8);

        /// <summary>Botón del hangar y, si el armado no se puede jugar, el motivo al lado o arriba.</summary>
        private VisualElement HangarButton(bool stacked = false)
        {
            var problem = _editors[_loadout].Problem;
            var button = Named(Ui.Button("Hangar: elegir piezas y cartas", ShowHangar, Palette.Mine, icon: Icon.Chip), "hangar");
            var reason = problem == null ? null : Ui.Row(new IconView(Icon.Threat, 20, Palette.Bad), Ui.Text(problem, Ui.Body, Palette.Bad, true).Gap(0, 8)).Gap(0, 12);
            return stacked ? Ui.Box().With(reason, button) : Ui.Row(button, reason);
        }

        private VisualElement Levels()
        {
            var levels = Ui.Row(Ui.Text("Dificultad", Ui.Strong, Palette.Muted, true));
            foreach (var (level, name) in new[] { (Difficulty.Easy, "Fácil"), (Difficulty.Normal, "Normal"), (Difficulty.Hard, "Difícil") })
                levels.Add(Named(Ui.Button(name, () => { _difficulty = level; ShowSelection(); }, _difficulty == level ? Palette.Scrap : (Color?)null, icon: _difficulty == level ? Icon.Check : Icon.None).Gap(4, 12), "nivel-" + level));
            return levels;
        }

        private Button PlayButton()
        {
            bool ready = _editors[_loadout].Problem == null;
            var start = Named(Ui.Button("Jugar", () => StartMatch(Environment.TickCount), Palette.Good, 32).Size(360, 76), "jugar");
            start.SetEnabled(ready);
            start.style.opacity = ready ? 1 : 0.4f;
            return start;
        }

        private static void Lock(VisualElement option, bool open)
        {
            option.SetEnabled(open);
            // El tema atenúa todo lo deshabilitado; acá el texto explica cómo desbloquearlo.
            option.style.opacity = open ? 1 : 0.85f;
        }

        private void AskReset() =>
            Dialog("¿Reiniciar el torneo?", Palette.Bad, $"Volvés a empezar desde {_catalog.Rivals[0].Name} y se bloquean otra vez las cartas y piezas que ganaste. Los mazos del torneo vuelven al original. Los del modo libre no cambian.", true,
                Named(Ui.Button("Reiniciar", () =>
                {
                    _tournament.Reset();
                    Progress.Wins = 0;
                    foreach (var editor in _tournamentEditors) editor.Restore();
                    OpenMode(false);
                }, Palette.Bad), "confirmar-reinicio"));

        private static VisualElement State(Icon icon, string text, Color color) =>
            Ui.Row(new IconView(icon, Ui.Body, color), Ui.Text(text, Ui.Body, color, true).Gap(0, 8)).Gap(6);

        private string PrizeNames(RivalDef rival)
        {
            var names = rival.PrizePieces.ConvertAll(id => _catalog.Pieces[id].Name);
            string last = names.Count > 1 ? " y " + names[names.Count - 1] : "";
            if (last.Length > 0) names.RemoveAt(names.Count - 1);
            return rival.PrizeCards.Count + " cartas, " + string.Join(", ", names) + last;
        }

        private static VisualElement Column()
        {
            var column = Ui.Box();
            column.style.flexGrow = column.style.flexShrink = 1;
            column.style.flexBasis = 0;
            return column;
        }

        private static T Named<T>(T element, string name) where T : VisualElement
        {
            element.name = name;
            return element;
        }

        /// <summary>Título de una opción; la elegida lleva marca y texto, además del color.</summary>
        private static VisualElement Head(string title, bool selected, Color color)
        {
            var head = Ui.Row(Ui.Text(title, 26, color, true), Ui.Space());
            if (selected) head.With(new IconView(Icon.Check, Ui.Strong, color), Ui.Text("Elegido", Ui.Body, color, true).Gap(0, 6));
            return head;
        }

        private VisualElement Option(string name, bool selected, Color color, Action choose)
        {
            var box = Ui.Box().Pad(5).Skin(selected ? Palette.PanelLight : Palette.Panel, selected ? color : Palette.Line, selected ? 4 : 1, 0, interactive: true).OnPress(() => { choose(); ShowSelection(); });
            return Named(box, name);
        }

        private VisualElement RivalSplash(int rival, float width, float height)
        {
            var loadout = _catalog.Rivals[rival].Loadout;
            return _portraits.Splash(loadout.MainId, 1, loadout.Hangar[0], width, height, _rivalColors[rival]);
        }

        /// <summary>Pone la ilustración dentro de la opción; al pasar el mouse se acerca un poco y el robot hace su gesto de guerra.</summary>
        private VisualElement Picture(VisualElement option, VisualElement view)
        {
            var frame = Ui.Box().Size(view.style.width.value.value, view.style.height.value.value).With(view);
            frame.style.overflow = Overflow.Hidden;
            frame.style.flexShrink = 0;
            frame.pickingMode = PickingMode.Ignore;
            if (!Preferences.LessMotion)
            {
                view.style.transitionProperty = new System.Collections.Generic.List<StylePropertyName> { "scale" };
                view.style.transitionDuration = new System.Collections.Generic.List<TimeValue> { new TimeValue(180, TimeUnit.Millisecond) };
                option.RegisterCallback<PointerEnterEvent>(_ => { view.style.scale = new Scale(new Vector2(1.08f, 1.08f)); _portraits.Animate(view, true); });
                option.RegisterCallback<PointerLeaveEvent>(_ => { view.style.scale = new Scale(Vector2.one); _portraits.Rest(view); });
                // Con teclado, el gesto sale una vez al llegar a la opción.
                option.RegisterCallback<FocusInEvent>(_ => _portraits.Animate(view, false));
            }
            return option.With(frame);
        }
    }
}
