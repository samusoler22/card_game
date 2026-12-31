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
    /// <summary>Punto de entrada: arranque, partida y resultado. Las pantallas de menú están en GameApp.Menus.cs.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed partial class GameApp : MonoBehaviour
    {
        public ContentAsset Content;
        public ArtSet Art;
        public SoundSet Sounds;
        public Font BodyFont, BoldFont;
        public Camera BoardCamera;

        public MatchController Match { get; private set; }

        private Catalog _catalog;
        private VisualElement _root;
        private readonly List<FontAsset> _fonts = new List<FontAsset>();
        private Portraits _portraits;
        private Liveries _colors;
        private List<Livery> _rivalColors;
        private VisualElement _help;
        private string _hovered, _screen;
        private float _hoverStart;
        private LoadoutEditor[] _freeEditors, _tournamentEditors;
        private LoadoutEditor[] _editors => _free ? _freeEditors : _tournamentEditors;
        private Tournament _tournament;
        private bool _free;
        private int _loadout, _rival;
        /// <summary>Arena del modo libre; nula, una al azar en cada partida.</summary>
        private string _arena = "central";
        private Difficulty _difficulty = Difficulty.Normal;

        private void Start()
        {
            _catalog = Content.ToCatalog();
            SoundPlayer.Create(Sounds, transform);
            _tournament = new Tournament(_catalog, Progress.Wins);
            _freeEditors = _catalog.StarterLoadouts.ConvertAll(loadout => new LoadoutEditor(_catalog, loadout)).ToArray();
            _tournamentEditors = _catalog.StarterLoadouts.ConvertAll(loadout => new LoadoutEditor(_catalog, loadout, _tournament)).ToArray();
            _root = GetComponent<UIDocument>().rootVisualElement;
            _root.pickingMode = PickingMode.Ignore;
            LoadFonts();
            Ui.TrackInput(_root);
            _portraits = new Portraits(Art, _colors = new Liveries(_catalog.Mains.Keys));
            _rivalColors = _catalog.Rivals.ConvertAll(rival => new Livery(rival.Loadout.MainId, rival.Colors));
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

        private void CloseTitle()
        {
            if (_title != null) _title.Close();
            _title = null;
        }

        private void Clear(bool keepTitle = false)
        {
            if (!keepTitle) CloseTitle();
            _root.Clear();
            _hovered = null;
            if (Match != null) Destroy(Match.gameObject);
            Match = null;
            _colors.Rival = null;
            BoardCamera.backgroundColor = Palette.Background;
        }

        public void ShowHangar()
        {
            Clear();
            _portraits.CloseStage();
            var hangar = new HangarScreen(_catalog, _editors[_loadout], _colors.Of(_editors[_loadout].Current.MainId), _portraits, _free ? "Modo libre" : "Torneo", ShowSelection);
            _root.Add(hangar.Root.Appear());
            _screen = "hangar";
            Sound.Music(Track.Menu);
        }

        /// <summary>En el torneo cada rival juega en su arena; en el modo libre, en la que elegiste.</summary>
        private Board ArenaFor(RivalDef rival, int seed) =>
            !_free ? Board.Find(rival.Arena) : _arena != null ? Board.Find(_arena) : Board.All[new System.Random(seed).Next(Board.All.Count)];

        public void StartMatch(int seed)
        {
            Clear();
            _portraits.CloseStage();
            _screen = "partida";
            _colors.Rival = _rivalColors[_rival];
            var rival = _catalog.Rivals[_rival];
            var state = MatchFactory.Create(_catalog, ArenaFor(rival, seed), _editors[_loadout].Current, rival.Loadout, unchecked((uint)seed));
            var keys = new Shortcuts();
            var hud = new MatchHud(_portraits, keys);
            hud.HelpClicked += ShowHelp;
            hud.OptionsClicked += ShowOptions;
            hud.MenuClicked += ShowSelection;
            _root.Add(hud.Root);
            Match = new GameObject("Partida").AddComponent<MatchController>();
            Match.Begin(state, rival, _difficulty, seed, hud, keys, Art, BoardCamera, ShowResult, _colors);
        }

        /// <summary>Primera partida guiada. No toca el torneo ni los armados.</summary>
        public void StartTutorial()
        {
            Clear();
            _portraits.CloseStage();
            _screen = "tutorial";
            var tutorial = new Tutorial();
            var keys = new Shortcuts();
            var hud = new MatchHud(_portraits, keys);
            hud.HelpClicked += ShowHelp;
            hud.OptionsClicked += ShowOptions;
            hud.MenuClicked += ShowMenu;
            _root.Add(hud.Root);
            Match = new GameObject("Tutorial").AddComponent<MatchController>();
            Match.Begin(tutorial.Start, tutorial.Rival, Difficulty.Easy, 1, hud, keys, Art, BoardCamera, _ => EndTutorial(), _colors, tutorial, () => { Progress.Tutorial = true; ShowMenu(); });
        }

        private void EndTutorial()
        {
            Progress.Tutorial = true;
            Sound.Music(Track.None);
            Sound.Play(Cue.Victory, 0.2f);
            Dialog("¡Ganaste tu primera pelea!", Palette.Good,
                "Lo que conviene recordar:\n\n" +
                "• Pensá dónde va a estar el rival, no dónde está.\n" +
                "• Ocupá depósitos: la chatarra compra piezas que responden a su arma.\n" +
                "• La energía no se guarda: gastala todos los turnos.\n" +
                "• Cada robot tiene una habilidad propia. Pasá el mouse por lo que no conozcas.", false,
                Named(Ui.Button("Ir al torneo", () => OpenMode(false), Palette.Good), "tutorial-torneo"), Ui.Button("Modo libre", () => OpenMode(true)), Ui.Button("Repetir", StartTutorial), Named(Ui.Button("Menú principal", ShowMenu), "tutorial-menu"));
        }

        private void ShowResult(Outcome outcome)
        {
            var rival = _catalog.Rivals[_rival];
            Sound.Music(Track.None);
            Sound.Play(outcome == Outcome.Player0Wins ? Cue.Victory : Cue.Defeat, 0.2f);
            VisualElement prize = null;
            if (!_free && outcome == Outcome.Player0Wins && _tournament.Win(_rival))
            {
                Progress.Wins = _tournament.Wins;
                prize = ResultScreen.Prize(_catalog, rival, _tournament.Finished, _portraits);
            }
            // La acción más probable va primero y con el foco: seguir si ganaste, volver a intentar si no.
            var next = outcome == Outcome.Player0Wins && _rival + 1 < _catalog.Rivals.Count ? _catalog.Rivals[_rival + 1] : null;
            var again = Ui.Button("Revancha", () => StartMatch(Environment.TickCount), next == null ? Palette.Good : (Color?)null, Ui.Title);
            var buttons = new List<Button>();
            if (next != null) buttons.Add(Ui.Button("Siguiente rival: " + next.Name, () => { _rival++; StartMatch(Environment.TickCount); }, Palette.Good, Ui.Title));
            buttons.AddRange(new[] { again, Ui.Button("Hangar", () => Leave(ShowHangar), size: Ui.Title), Ui.Button(_free ? "Modo libre" : "Torneo", () => Leave(ShowSelection), size: Ui.Title), Ui.Button("Menú principal", ShowMenu, size: Ui.Title) });
            // Tras ganar en el torneo, su pantalla ya propone al próximo rival.
            void Leave(Action go) { if (prize != null && next != null) _rival++; go(); }

            var shade = Named(Ui.Layer(), "dialogo");
            shade.pickingMode = PickingMode.Position;
            shade.style.backgroundColor = new Color(0, 0, 0, 0.75f);
            shade.style.alignItems = Align.Center;
            shade.style.justifyContent = Justify.Center;
            shade.Add(Named(ResultScreen.Build(Match.State, Match.Summary, rival.Name, _portraits, prize, buttons.ToArray()), "resultado").Appear());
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
                $"• Piezas: cuestan chatarra. Ganás {r.ScrapPerTurn} por turno, +{r.ScrapPerDepot} por cada depósito amarillo que ocupes y +{r.ScrapPerKill} por cada tropa que destruyas.\n" +
                "• Mejoras: tocá una pieza que ya tengas puesta para subirla de nivel con chatarra.\n\n" +
                "Guiado sigue al objetivo si queda en alcance y a la vista. Fijo pega en las casillas elegidas, haya quien haya.\n" +
                $"{Words.BallisticTitle} choca con la {Words.Armor} y {Words.Energy} con el {Words.Shield}: mirá qué usa el rival y cambiá de pieza.\n\n" +
                $"Desde el turno {r.OverloadTurn} la arena daña a los dos robots, cada vez más.", true);
        }

        private void ShowOptions()
        {
            var volumes = Ui.Box().Gap(18).With(
                Level("Volumen general", "general", Preferences.Master),
                Level("Música", "musica", Preferences.Music),
                Level("Efectos", "efectos", Preferences.Effects));
            volumes.Add(Ui.Text("Reducir movimiento deja quietos a los robots del menú y quita el crecimiento de las cartas, la caída de las barras, el desplazamiento de los números, el temblor y los acercamientos de la cámara.", Ui.Body, Palette.Muted).Gap(18));
            Button motion = null, camera = null;
            string Camera() => "Cámara de acción: " + (Preferences.ActionCamera && !Preferences.LessMotion ? "sí" : "no");
            camera = Ui.Button(Camera(), () => { Preferences.ActionCamera = !Preferences.ActionCamera; camera.text = Camera(); });
            camera.SetEnabled(!Preferences.LessMotion);
            string Motion() => "Reducir movimiento: " + (Preferences.LessMotion ? "sí" : "no");
            motion = Ui.Button(Motion(), () => { Preferences.LessMotion = !Preferences.LessMotion; motion.text = Motion(); camera.text = Camera(); camera.SetEnabled(!Preferences.LessMotion); });
            Dialog("Opciones", Palette.Mine, volumes, true, camera, motion);
        }

        /// <summary>Volumen con botones, para poder cambiarlo también con el teclado.</summary>
        private static VisualElement Level(string title, string name, Preferences.Volume volume)
        {
            var bars = Ui.Box(row: true).Gap(0, 12);
            var number = Ui.Text("", Ui.Strong, bold: true).Size(64).Gap(0, 14);
            Button less = null, more = null;
            void Draw()
            {
                bars.Clear();
                for (int i = 0; i < 10; i++) bars.Add(Ui.Box(i < volume.Level ? Palette.Mine : Palette.Line).Size(22, 20).Gap(0, 4));
                number.text = volume.Level * 10 + " %";
                less.SetEnabled(volume.Level > 0);
                more.SetEnabled(volume.Level < 10);
            }
            Button Step(string sign, int change) => Named(Ui.Button(sign, () => { volume.Level += change; Draw(); }, size: Ui.Title).Size(56, 48), name + (change > 0 ? "-mas" : "-menos"));
            less = Step("-", -1);
            more = Step("+", 1);
            Draw();
            return Ui.Row(Ui.Text(title, Ui.Strong, bold: true).Size(190), less, bars, number, more).Gap(6);
        }

        private void Dialog(string title, Color color, string body, bool closable, params Button[] buttons) => Dialog(title, color, Ui.Text(body, Ui.Strong).Gap(14), closable, buttons);

        private void Dialog(string title, Color color, VisualElement body, bool closable, params Button[] buttons)
        {
            var shade = Named(Ui.Layer(), "dialogo");
            shade.pickingMode = PickingMode.Position;
            shade.style.backgroundColor = new Color(0, 0, 0, 0.7f);
            shade.style.alignItems = Align.Center;
            shade.style.justifyContent = Justify.Center;
            // Lo de atrás no puede recibir el foco mientras el cartel está abierto.
            var behind = _root.Q("pagina");
            behind?.SetEnabled(false);
            void Close() { shade.RemoveFromHierarchy(); behind?.SetEnabled(true); }
            var row = Ui.Row().Gap(24);
            if (closable) row.Add(Ui.Button(color == Palette.Bad ? "Cancelar" : "Entendido", Close, color == Palette.Bad ? (Color?)null : Palette.Good));
            row.With(buttons);
            shade.Add(Ui.Box(padding: 34).Size(860).Skin(Palette.Panel, color, 2, 22).With(Ui.Text(title, 38, color, true), body, row).Appear());
            if (closable) shade.RegisterCallback<NavigationCancelEvent>(_ => Close());
            _root.Add(shade);
            shade.schedule.Execute(() => row.Q<Button>()?.Focus());
        }
    }
}
