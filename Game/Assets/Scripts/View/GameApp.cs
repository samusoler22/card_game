using System;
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
        public Material UnitMaterial;
        public Camera BoardCamera;

        public MatchController Match { get; private set; }

        private Catalog _catalog;
        private VisualElement _root;
        private FontAsset _font;
        private VisualElement _help;
        private string _hovered;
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
            // Fuente propia por sesión: la predeterminada comparte su textura con el editor y puede quedar ilegible.
            _font = FontAsset.CreateFontAsset(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
            _root.style.unityFontDefinition = FontDefinition.FromSDFFont(_font);
            _help = Ui.Box(Palette.Panel, 14).Round(8).Border(Palette.Mine, 2).Size(400);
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
            _help.With(Ui.Text(note.Title, 22, Palette.Mine, true), Ui.Text(note.Body, 16).Gap(8));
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
            _root.Add(_help);
        }

        private void OnDestroy()
        {
            if (_font != null) Destroy(_font);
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
            Clear();
            var page = Ui.Layer();
            page.pickingMode = PickingMode.Position;
            page.style.backgroundColor = Palette.Background;
            page.style.alignItems = Align.Center;
            page.style.justifyContent = Justify.Center;

            var robots = Ui.Box(row: true);
            for (int i = 0; i < _catalog.StarterLoadouts.Count; i++)
            {
                int index = i;
                var loadout = _catalog.StarterLoadouts[i];
                var main = _catalog.Mains[loadout.MainId];
                robots.Add(Option(main.Name, $"Mazo: {(_editors[i].IsOriginal ? loadout.Name : "armado por vos")}\nVida {main.Hp} · Movimiento {main.Move}\n{Texts.Passive(main, _catalog.Rules)}", _loadout == i, Palette.Mine, () => _loadout = index));
            }
            var rivals = Ui.Box(row: true);
            for (int i = 0; i < _catalog.Rivals.Count; i++)
            {
                int index = i;
                var rival = _catalog.Rivals[i];
                rivals.Add(Option($"{i + 1}. {rival.Name}", $"Usa a {_catalog.Mains[rival.Loadout.MainId].Name}\n{rival.Description}", _rival == i, Palette.Rival, () => _rival = index));
            }
            var levels = Ui.Box(row: true);
            foreach (var (level, name) in new[] { (Difficulty.Easy, "Fácil"), (Difficulty.Normal, "Normal"), (Difficulty.Hard, "Difícil") })
                levels.Add(Ui.Button(name, () => { _difficulty = level; ShowMenu(); }, _difficulty == level ? Palette.Scrap : (Color?)null));

            var problem = _editors[_loadout].Problem;
            var start = Ui.Button("Jugar", () => StartMatch(Environment.TickCount), Palette.Good, 28).Size(260);
            start.style.marginTop = 20;
            start.SetEnabled(problem == null);
            start.style.opacity = problem == null ? 1 : 0.4f;
            var hangar = Ui.Button("Hangar: elegir piezas y cartas", ShowHangar, Palette.Mine).Gap(10);
            page.With(Ui.Text("Duelo de mechas", 48, bold: true), Ui.Text("Prototipo en gris", 20, Palette.Muted),
                Ui.Text("Tu robot", 22, Palette.Muted, true).Gap(28), robots, hangar, problem == null ? null : Ui.Text(problem, 17, Palette.Bad, true), Ui.Text("Rival", 22, Palette.Muted, true).Gap(20), rivals,
                Ui.Text("Dificultad", 22, Palette.Muted, true).Gap(20), levels, start, Ui.Button("Cómo se juega", ShowHelp));
            _root.Add(page);
        }

        public void ShowHangar()
        {
            Clear();
            _root.Add(new HangarScreen(_catalog, _editors[_loadout], ShowMenu).Root);
        }

        private VisualElement Option(string title, string body, bool selected, Color color, Action choose)
        {
            var box = Ui.Box(selected ? Palette.PanelLight : Palette.Panel, 16).Round(8).Border(selected ? color : Palette.Line, selected ? 3 : 1).Size(340, 170);
            box.style.marginLeft = box.style.marginRight = 8;
            box.style.marginTop = 8;
            box.RegisterCallback<ClickEvent>(_ => { choose(); ShowMenu(); });
            return box.With(Ui.Text(title, 24, color, true), Ui.Text(body, 17, Palette.Muted).Gap(6));
        }

        public void StartMatch(int seed)
        {
            Clear();
            var rival = _catalog.Rivals[_rival];
            var state = MatchFactory.Create(_catalog, Board.Default(), _editors[_loadout].Current, rival.Loadout, unchecked((uint)seed));
            var hud = new MatchHud();
            hud.HelpClicked += ShowHelp;
            hud.MenuClicked += ShowMenu;
            _root.Add(hud.Root);
            Match = new GameObject("Partida").AddComponent<MatchController>();
            Match.Begin(state, rival, _difficulty, seed, hud, UnitMaterial, BoardCamera, ShowResult);
        }

        private void ShowResult(Outcome outcome)
        {
            string title = outcome == Outcome.Player0Wins ? "¡Ganaste!" : outcome == Outcome.Player1Wins ? "Perdiste" : "Empate";
            var color = outcome == Outcome.Player0Wins ? Palette.Good : outcome == Outcome.Player1Wins ? Palette.Bad : Palette.Scrap;
            Dialog(title, color, $"Contra {_catalog.Rivals[_rival].Name}, en {Match.State.Turn} turnos.", false,
                Ui.Button("Revancha", () => StartMatch(Environment.TickCount), Palette.Good), Ui.Button("Hangar", ShowHangar), Ui.Button("Menú", ShowMenu));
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
                $"• Piezas: cuestan chatarra. Ganás {r.ScrapPerTurn} por turno, +{r.ScrapPerDepot} por cada depósito amarillo que ocupes y +{r.ScrapPerKill} por cada tropa que destruyas.\n\n" +
                "Guiado sigue al objetivo si queda en alcance y a la vista. Fijo pega en las casillas elegidas, haya quien haya.\n" +
                "Balístico choca con la armadura y energía con el escudo: mirá qué usa el rival y cambiá de pieza.\n\n" +
                $"Desde el turno {r.OverloadTurn} la arena daña a los dos robots, cada vez más.", true);
        }

        private void Dialog(string title, Color color, string body, bool closable, params Button[] buttons)
        {
            var shade = Ui.Layer();
            shade.pickingMode = PickingMode.Position;
            shade.style.backgroundColor = new Color(0, 0, 0, 0.6f);
            shade.style.alignItems = Align.Center;
            shade.style.justifyContent = Justify.Center;
            var row = Ui.Box(row: true).Gap(20);
            if (closable) row.Add(Ui.Button("Entendido", shade.RemoveFromHierarchy, Palette.Good));
            row.With(buttons);
            shade.Add(Ui.Box(Palette.Panel, 30).Round(10).Border(color, 2).Size(820).With(Ui.Text(title, 36, color, true), Ui.Text(body, 20).Gap(14), row));
            _root.Add(shade);
        }
    }
}
