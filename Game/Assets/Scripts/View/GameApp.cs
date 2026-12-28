using System;
using System.Collections.Generic;
using CardGame.AI;
using CardGame.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Punto de entrada: menú, partida y resultado.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class GameApp : MonoBehaviour
    {
        public ContentAsset Content;
        public ArtSet Art;
        public Font BodyFont, BoldFont;
        public Camera BoardCamera;

        public MatchController Match { get; private set; }

        private Catalog _catalog;
        private VisualElement _root;
        private readonly List<FontAsset> _fonts = new List<FontAsset>();
        private Portraits _portraits;
        private VisualElement _help;
        private string _hovered, _screen;
        private float _hoverStart;
        private LoadoutEditor[] _editors;
        private int _loadout, _rival;
        private Difficulty _difficulty = Difficulty.Normal;

        private void Start()
        {
            _catalog = Content.ToCatalog();
            _editors = _catalog.StarterLoadouts.ConvertAll(loadout => new LoadoutEditor(_catalog, loadout)).ToArray();
            _root = GetComponent<UIDocument>().rootVisualElement;
            _root.pickingMode = PickingMode.Ignore;
            LoadFonts();
            Ui.TrackInput(_root);
            _portraits = new Portraits(Art);
            _help = Ui.Box(padding: 16).Size(400).Skin(Palette.Panel, Palette.Mine, 2);
            _help.name = "ayuda";
            _help.pickingMode = PickingMode.Ignore;
            _help.style.position = Position.Absolute;
            ShowMenu();
        }

        private void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || _root?.panel == null) return;
            var screen = mouse.position.ReadValue();
            var element = _root.panel.Pick(RuntimePanelUtils.ScreenToPanel(_root.panel, new Vector2(screen.x, Screen.height - screen.y)));
            while (element != null && !(element.userData is HelpNote)) element = element.parent;
            ShowHelpNote(element);
        }

        /// <summary>Explica la carta o pieza bajo el mouse, tras una pausa corta para no molestar al pasar.</summary>
        private void ShowHelpNote(VisualElement element)
        {
            var note = element?.userData as HelpNote;
            if (note?.Title != _hovered)
            {
                _hovered = note?.Title;
                _hoverStart = Time.unscaledTime;
                _help.RemoveFromHierarchy();
            }
            if (note == null || Time.unscaledTime - _hoverStart < 0.25f || _help.parent != null) return;

            _help.Clear();
            _help.With(Ui.Text(note.Title, Ui.Title, Palette.Mine, true), Ui.Text(note.Body, Ui.Body).Gap(8));
            // Del lado con más lugar, sin tapar el elemento.
            Rect at = _root.WorldToLocal(element.worldBound), area = _root.contentRect;
            bool left = at.center.x < area.width / 2, top = !note.Above && at.center.y < area.height / 2;
            var style = _help.style;
            style.left = style.right = style.top = style.bottom = StyleKeyword.Auto;
            if (note.Above)
            {
                style.left = Mathf.Clamp(at.center.x - 200, 8, area.width - 408);
                style.bottom = area.height - at.yMin + 8;
            }
            else
            {
                if (left) style.left = at.xMax + 8; else style.right = area.width - at.xMin + 8;
                if (top) style.top = Mathf.Max(8, at.yMin); else style.bottom = Mathf.Max(8, area.height - at.yMax);
            }
            _root.Add(_help.Appear());
        }

        /// <summary>Fuentes propias por sesión: la predeterminada comparte su textura con el editor y puede quedar ilegible.</summary>
        private void LoadFonts()
        {
            FontAsset Load(Font font)
            {
                var asset = FontAsset.CreateFontAsset(font);
                _fonts.Add(asset);
                return asset;
            }
            // La del sistema completa los signos que falten, como las flechas.
            var spare = new List<FontAsset> { Load(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")) };
            var body = Load(BodyFont);
            var bold = Load(BoldFont);
            body.fallbackFontAssetTable = bold.fallbackFontAssetTable = spare;
            body.fontWeightTable[7] = new FontWeightPair { regularTypeface = bold };
            _root.style.unityFontDefinition = FontDefinition.FromSDFFont(body);
        }

        private void OnDestroy()
        {
            foreach (var font in _fonts) Destroy(font);
            _portraits?.Dispose();
        }

        private void Clear()
        {
            _root.Clear();
            _hovered = null;
            if (Match != null) Destroy(Match.gameObject);
            Match = null;
        }

        public void ShowMenu()
        {
            // Al redibujar, el foco del teclado vuelve a donde estaba.
            string focused = (_root.focusController?.focusedElement as VisualElement)?.name;
            Clear();
            // Los robots de la pantalla de resultado no son los del menú.
            if (_screen != "menu") _portraits.CloseStage();
            var page = Ui.Layer();
            page.name = "menu";
            page.pickingMode = PickingMode.Position;
            page.style.backgroundColor = new Color(Palette.Background.r, Palette.Background.g, Palette.Background.b, 0.6f);
            page.style.paddingLeft = page.style.paddingRight = 72;
            page.style.paddingTop = page.style.paddingBottom = 40;

            var header = Ui.Row(Ui.Box().With(Ui.Text("DUELO DE MECHAS", 56, bold: true), Ui.Text("Combate táctico de cartas", 20, Palette.Muted)), Ui.Space(),
                Named(Ui.Button("Opciones", ShowOptions), "opciones"), Named(Ui.Button("Cómo se juega", ShowHelp), "ayuda-general"));

            var robots = Ui.Box(row: true).Gap(12);
            for (int i = 0; i < _catalog.StarterLoadouts.Count; i++)
            {
                int index = i;
                var main = _catalog.Mains[_catalog.StarterLoadouts[i].MainId];
                var text = Ui.Box(padding: 14).With(Head(main.Name, _loadout == i, Palette.Mine),
                    Ui.Row(Ui.Stat(Icon.Life, main.Hp.ToString(), Palette.Good, 20, "Vida"), Ui.Stat(Icon.Move, main.Move.ToString(), Palette.Good, 20, "Movimiento").Gap(0, 20)).Gap(8),
                    Ui.Text(Texts.Passive(main, _catalog.Rules), Ui.Body).Gap(8),
                    Ui.Text($"Mazo: {(_editors[i].IsOriginal ? _catalog.StarterLoadouts[i].Name : "armado por vos")}", Ui.Body, Palette.Muted).Gap(8));
                text.pickingMode = PickingMode.Ignore;
                robots.Add(Option("robot-" + main.Id, _loadout == i, Palette.Mine, () => _loadout = index).Size(420).With(_portraits.Live("robot-" + main.Id, main.Id, 0, _loadout == i, 410, 390), text));
            }
            var problem = _editors[_loadout].Problem;
            var mine = Column().With(Ui.Heading("Tu robot", Icon.You, Palette.Mine), robots,
                Ui.Row(Named(Ui.Button("Hangar: elegir piezas y cartas", ShowHangar, Palette.Mine, icon: Icon.Chip), "hangar"),
                    problem == null ? null : Ui.Row(new IconView(Icon.Threat, 20, Palette.Bad), Ui.Text(problem, Ui.Body, Palette.Bad, true).Gap(0, 8)).Gap(0, 12)).Gap(12));

            var rivals = Ui.Box().Gap(4);
            for (int i = 0; i < _catalog.Rivals.Count; i++)
            {
                int index = i;
                var rival = _catalog.Rivals[i];
                var main = _catalog.Mains[rival.Loadout.MainId];
                var text = Ui.Box(padding: 16).With(Head($"{i + 1}. {rival.Name}", _rival == i, Palette.Rival), Ui.Text("Usa a " + main.Name, Ui.Body, Palette.Muted).Gap(4), Ui.Text(rival.Description, 20).Gap(8));
                text.pickingMode = PickingMode.Ignore;
                text.style.flexGrow = text.style.flexShrink = 1;
                text.style.flexBasis = 0;
                var option = Option("rival-" + rival.Id, _rival == i, Palette.Rival, () => _rival = index).Size(height: 198).Gap(8);
                option.style.flexDirection = FlexDirection.Row;
                rivals.Add(option.With(_portraits.Live("rival-" + rival.Id, main.Id, 1, _rival == i, 210, 188), text));
            }
            var levels = Ui.Row(Ui.Text("Dificultad", Ui.Strong, Palette.Muted, true));
            foreach (var (level, name) in new[] { (Difficulty.Easy, "Fácil"), (Difficulty.Normal, "Normal"), (Difficulty.Hard, "Difícil") })
                levels.Add(Named(Ui.Button(name, () => { _difficulty = level; ShowMenu(); }, _difficulty == level ? Palette.Scrap : (Color?)null, icon: _difficulty == level ? Icon.Check : Icon.None).Gap(4, 12), "nivel-" + level));
            var theirs = Column().Gap(0, 48).With(Ui.Heading("Rival", Icon.Enemy, Palette.Rival), rivals, levels.Gap(12));

            var start = Named(Ui.Button("Jugar", () => StartMatch(Environment.TickCount), Palette.Good, 32).Size(360, 76), "jugar");
            start.SetEnabled(problem == null);
            start.style.opacity = problem == null ? 1 : 0.4f;
            var body = Ui.Box(row: true).Gap(28).With(mine, theirs);
            page.With(header, body, Ui.Space(), Ui.Row(Ui.Space(), start));
            _root.Add(page);
            // Solo al entrar: si se cambió una opción, la pantalla ya estaba a la vista.
            if (_screen != "menu") page.Appear();
            _screen = "menu";
            Focus(page, focused ?? "jugar");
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

        /// <summary>El foco recién se puede dar cuando el elemento ya está ubicado.</summary>
        private static void Focus(VisualElement page, string name) => page.schedule.Execute(() => (page.Q(name) ?? page.Q("jugar"))?.Focus());

        /// <summary>Título de una opción; la elegida lleva marca y texto, además del color.</summary>
        private static VisualElement Head(string title, bool selected, Color color)
        {
            var head = Ui.Row(Ui.Text(title, 26, color, true), Ui.Space());
            if (selected) head.With(new IconView(Icon.Check, Ui.Strong, color), Ui.Text("Elegido", Ui.Body, color, true).Gap(0, 6));
            return head;
        }

        public void ShowHangar()
        {
            Clear();
            _portraits.CloseStage();
            var hangar = new HangarScreen(_catalog, _editors[_loadout], _portraits, ShowMenu);
            _root.Add(hangar.Root.Appear());
            _screen = "hangar";
        }

        private VisualElement Option(string name, bool selected, Color color, Action choose)
        {
            var box = Ui.Box().Pad(5).Skin(selected ? Palette.PanelLight : Palette.Panel, selected ? color : Palette.Line, selected ? 4 : 1, 0, interactive: true).OnPress(() => { choose(); ShowMenu(); });
            box.style.marginRight = 16;
            box.RegisterCallback<PointerEnterEvent>(_ => _portraits.Perform(name));
            return Named(box, name);
        }

        public void StartMatch(int seed)
        {
            Clear();
            _portraits.CloseStage();
            _screen = "partida";
            var rival = _catalog.Rivals[_rival];
            var state = MatchFactory.Create(_catalog, Board.Default(), _editors[_loadout].Current, rival.Loadout, unchecked((uint)seed));
            var keys = new Shortcuts();
            var hud = new MatchHud(_portraits, keys);
            hud.HelpClicked += ShowHelp;
            hud.MenuClicked += ShowMenu;
            _root.Add(hud.Root);
            Match = new GameObject("Partida").AddComponent<MatchController>();
            Match.Begin(state, rival, _difficulty, seed, hud, keys, Art, BoardCamera, ShowResult);
        }

        private void ShowResult(Outcome outcome)
        {
            var rival = _catalog.Rivals[_rival];
            // La acción más probable va primero y con el foco: seguir si ganaste, volver a intentar si no.
            var next = outcome == Outcome.Player0Wins && _rival + 1 < _catalog.Rivals.Count ? _catalog.Rivals[_rival + 1] : null;
            var again = Ui.Button("Revancha", () => StartMatch(Environment.TickCount), next == null ? Palette.Good : (Color?)null, Ui.Title);
            var buttons = new List<Button>();
            if (next != null) buttons.Add(Ui.Button("Siguiente rival: " + next.Name, () => { _rival++; StartMatch(Environment.TickCount); }, Palette.Good, Ui.Title));
            buttons.AddRange(new[] { again, Ui.Button("Hangar", ShowHangar, size: Ui.Title), Ui.Button("Menú", ShowMenu, size: Ui.Title) });

            var shade = Named(Ui.Layer(), "dialogo");
            shade.pickingMode = PickingMode.Position;
            shade.style.backgroundColor = new Color(0, 0, 0, 0.75f);
            shade.style.alignItems = Align.Center;
            shade.style.justifyContent = Justify.Center;
            shade.Add(Named(ResultScreen.Build(Match.State, Match.Summary, rival.Name, _portraits, buttons.ToArray()), "resultado").Appear());
            _root.Add(shade);
            shade.schedule.Execute(() => buttons[0].Focus());
        }

        private void ShowHelp()
        {
            var r = _catalog.Rules;
            Dialog("Cómo se juega", Palette.Mine,
                "Objetivo: destruir al robot rival.\n\n" +
                "Los dos planean a la vez y en secreto. Después el turno se resuelve en 6 fases: equipar, soporte, desplegar, mover, atacar y cierre.\n\n" +
                "• Moverte: tocá casillas celestes. Tocá tu robot para cancelar.\n" +
                "• Ataque básico: es gratis todos los turnos. Con un arma guiada, tocá al enemigo; con las demás, usá el botón Ataque.\n" +
                "• Pasá el mouse por una carta, pieza o unidad para ver qué hace.\n" +
                "• Cartas: cuestan energía, que sube cada turno y no se guarda. Tocá una y elegí el objetivo. Tocala de nuevo para sacarla.\n" +
                "• Teclado: 1 a 8 eligen carta, y cada botón muestra su tecla.\n" +
                $"• Piezas: cuestan chatarra. Ganás {r.ScrapPerTurn} por turno, +{r.ScrapPerDepot} por cada depósito amarillo que ocupes y +{r.ScrapPerKill} por cada tropa que destruyas.\n\n" +
                "Guiado sigue al objetivo si queda en alcance y a la vista. Fijo pega en las casillas elegidas, haya quien haya.\n" +
                "Balístico choca con la armadura y energía con el escudo: mirá qué usa el rival y cambiá de pieza.\n\n" +
                $"Desde el turno {r.OverloadTurn} la arena daña a los dos robots, cada vez más.", true);
        }

        private void ShowOptions()
        {
            Dialog("Opciones", Palette.Mine, "Reducir movimiento deja quietos a los robots del menú y quita el crecimiento de las cartas, la caída de las barras, el desplazamiento de los números y el temblor de la cámara.", true,
                Ui.Button("Reducir movimiento: " + (Preferences.LessMotion ? "sí" : "no"), () =>
                {
                    Preferences.LessMotion = !Preferences.LessMotion;
                    _root.Q("dialogo")?.RemoveFromHierarchy();
                    ShowOptions();
                }, Preferences.LessMotion ? Palette.Scrap : (Color?)null));
        }

        private void Dialog(string title, Color color, string body, bool closable, params Button[] buttons)
        {
            var shade = Named(Ui.Layer(), "dialogo");
            shade.pickingMode = PickingMode.Position;
            shade.style.backgroundColor = new Color(0, 0, 0, 0.7f);
            shade.style.alignItems = Align.Center;
            shade.style.justifyContent = Justify.Center;
            // Lo de atrás no puede recibir el foco mientras el cartel está abierto.
            var behind = _root.Q("menu");
            behind?.SetEnabled(false);
            void Close() { shade.RemoveFromHierarchy(); behind?.SetEnabled(true); }
            var row = Ui.Row().Gap(24);
            if (closable) row.Add(Ui.Button("Entendido", Close, Palette.Good));
            row.With(buttons);
            shade.Add(Ui.Box(padding: 34).Size(860).Skin(Palette.Panel, color, 2, 22).With(Ui.Text(title, 38, color, true), Ui.Text(body, Ui.Strong).Gap(14), row).Appear());
            if (closable) shade.RegisterCallback<NavigationCancelEvent>(_ => Close());
            _root.Add(shade);
            shade.schedule.Execute(() => row.Q<Button>()?.Focus());
        }
    }
}
