using System.Collections;
using System.Linq;
using CardGame.AI;
using CardGame.Core;
using CardGame.View;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace CardGame.PlayTests
{
    public class MatchPlayTests
    {
        private string _prefix;

        /// <summary>Armados aparte, para no leer ni pisar los del jugador.</summary>
        [SetUp]
        public void SeparateSaves()
        {
            Sound.Muted = true;
            _prefix = LoadoutEditor.SavePrefix;
            LoadoutEditor.SavePrefix = "pruebas.";
            DeleteSaves();
        }

        [TearDown]
        public void RestoreSaves()
        {
            Sound.Muted = false;
            DeleteSaves();
            LoadoutEditor.SavePrefix = _prefix;
        }

        private readonly System.Collections.Generic.List<InputDevice> _paused = new System.Collections.Generic.List<InputDevice>();

        private Mouse _mouse;

        [TearDown]
        public void RestoreInput()
        {
            foreach (var device in _paused) if (device.added) InputSystem.EnableDevice(device);
            _paused.Clear();
            if (_mouse != null && _mouse.added) InputSystem.RemoveDevice(_mouse);
            _mouse = null;
        }

        private static void DeleteSaves()
        {
            foreach (var key in new[] { "vanta", "bastion", "torneo.vanta", "torneo.bastion", "torneo.victorias", "color.vanta", "tutorial" }) PlayerPrefs.DeleteKey("pruebas." + key);
        }

        /// <summary>Juega partidas enteras en la escena real, con la IA eligiendo también por el jugador.</summary>
        [UnityTest]
        public IEnumerator Escena_JuegaPartidasCompletas([Values(1, 2, 3)] int seed)
        {
            yield return SceneManager.LoadSceneAsync("Partida");
            yield return null;
            var app = Object.FindAnyObjectByType<GameApp>();
            app.StartMatch(seed);
            var match = app.Match;
            match.StepSeconds = 0;
            var random = new System.Random(seed);

            float limit = Time.realtimeSinceStartup + 40;
            while (match.State.Outcome == Outcome.Ongoing)
            {
                Assert.Less(Time.realtimeSinceStartup, limit, "la partida se trabó en el turno " + match.State.Turn);
                if (match.IsPlanning) match.Confirm(AiPlayer.Choose(match.State, 0, new RivalDef(), Difficulty.Easy, random));
                yield return null;
            }
            yield return null;
            Assert.IsFalse(match.IsPlanning);
            yield return null;
            var root = app.GetComponent<UIDocument>().rootVisualElement;
            Assert.IsNotNull(root.Q("resultado"), "no se mostró el resultado");
            string title = match.State.Outcome == Outcome.Player0Wins ? "VICTORIA" : match.State.Outcome == Outcome.Player1Wins ? "DERROTA" : "EMPATE";
            Assert.AreEqual(title, root.Q<Label>("titulo").text);
            CheckTexts(root);
            bool won = match.State.Outcome == Outcome.Player0Wins;
            Assert.AreEqual(won, root.Q("premio") != null, "premio");
            Assert.AreEqual(won ? 1 : 0, Progress.Wins, "avance guardado");
            var home = app.BoardCamera.transform.position;
            app.ShowSelection();
            yield return null;
            Assert.AreEqual(home, app.BoardCamera.transform.position, "la cámara no volvió a su lugar");
            Assert.AreEqual(0, Object.FindObjectsByType<StageActor>().Length, "quedaron robots de la pantalla de resultado");
            Assert.AreEqual(won, root.Q("rival-cizalla").enabledSelf, "el segundo rival");
        }

        /// <summary>Los robots con habilidades especiales, animados en la escena hasta el final de la partida.</summary>
        [UnityTest]
        public IEnumerator Escena_CadaRobotNuevoPelea([Values("jano", "azor", "nautilo", "parca", "pirana", "brasa", "nemea", "tejedora", "orbita", "eco")] string robot)
        {
            yield return SceneManager.LoadSceneAsync("Partida");
            yield return null;
            var app = Object.FindAnyObjectByType<GameApp>();
            app.OpenMode(true);
            yield return null;
            app.ChooseRobot(robot);
            app.StartMatch(7);
            var match = app.Match;
            match.StepSeconds = 0.012f;
            Assert.AreEqual(robot, match.State.MainOf(0).DefId);
            var random = new System.Random(7);
            float limit = Time.realtimeSinceStartup + 40;
            while (match.State.Outcome == Outcome.Ongoing)
            {
                Assert.Less(Time.realtimeSinceStartup, limit, "la partida se trabó en el turno " + match.State.Turn);
                if (match.IsPlanning) match.Confirm(AiPlayer.Choose(match.State, 0, new RivalDef(), Difficulty.Easy, random));
                yield return null;
            }
        }

        /// <summary>Se elige arena en el modo libre, y ahí se juega animado hasta el final.</summary>
        [UnityTest]
        public IEnumerator Escena_SeJuegaEnCadaArena([Values("desguace", "reactor", "glaciar")] string arena)
        {
            yield return SceneManager.LoadSceneAsync("Partida");
            yield return null;
            var app = Object.FindAnyObjectByType<GameApp>();
            app.OpenMode(true);
            app.ChooseArena(arena);
            yield return null;
            CheckTexts(app.GetComponent<UIDocument>().rootVisualElement);
            app.StartMatch(5);
            var match = app.Match;
            match.StepSeconds = 0.012f;
            Assert.AreEqual(arena, match.State.Board.Id);
            var random = new System.Random(5);
            float limit = Time.realtimeSinceStartup + 40;
            while (match.State.Outcome == Outcome.Ongoing)
            {
                Assert.Less(Time.realtimeSinceStartup, limit, "la partida se trabó en el turno " + match.State.Turn);
                if (match.IsPlanning) match.Confirm(AiPlayer.Choose(match.State, 0, new RivalDef(), Difficulty.Easy, random));
                yield return null;
            }
            app.OpenMode(false);
            Assert.AreEqual(Palette.Background, app.BoardCamera.backgroundColor, "el menú quedó con el fondo de la arena");
        }

        /// <summary>Los colores elegidos en el hangar llegan a la partida, a las piezas puestas, y no tocan al rival.</summary>
        [UnityTest]
        public IEnumerator Colores_LleganALaPartidaYNoAlRival()
        {
            yield return SceneManager.LoadSceneAsync("Partida");
            yield return null;
            var app = Object.FindAnyObjectByType<GameApp>();
            app.OpenMode(true);
            app.ChooseRobot("vanta");
            app.ShowHangar();
            yield return null;
            var root = app.GetComponent<UIDocument>().rootVisualElement;
            void Press(string name)
            {
                var target = root.Q(name);
                Assert.IsNotNull(target, "falta " + name);
                using (var submit = NavigationSubmitEvent.GetPooled()) { submit.target = target; target.SendEvent(submit); }
            }
            Press("ver-colores");
            yield return null;
            foreach (var (channel, color) in new[] { ("canal-0", "color-D93A3A"), ("canal-1", "color-3A424F"), ("canal-2", "color-F5C832") })
            {
                Press(channel);
                yield return null;
                Press(color);
                yield return null;
            }
            CheckTexts(root);
            var saved = new Livery("vanta");
            Assert.AreEqual("D93A3A", ColorUtility.ToHtmlStringRGB(saved[Livery.Primary].Value));

            app.StartMatch(3);
            yield return null;
            var board = app.Match.GetComponentInChildren<BoardView>();
            UnitView mine = board.Units[app.Match.State.MainOf(0).Id], rival = board.Units[app.Match.State.MainOf(1).Id];
            board.Wear(mine, Slot.Armor, "blindaje_compuesto");
            board.Wear(rival, Slot.Armor, "blindaje_compuesto");
            System.Func<UnitView, string[]> colors = view => view.Root.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).Select(m => ColorUtility.ToHtmlStringRGB(m.color)).Distinct().ToArray();
            CollectionAssert.IsSubsetOf(new[] { "D93A3A", "3A424F", "F5C832" }, colors(mine));
            CollectionAssert.DoesNotContain(colors(mine), ColorUtility.ToHtmlStringRGB(Palette.Mine));
            CollectionAssert.DoesNotContain(colors(rival), "D93A3A");
            // El rival lleva los suyos, y sus luces siguen siendo del color de su bando.
            CollectionAssert.IsSubsetOf(new[] { ColorUtility.ToHtmlStringRGB(new Livery("vanta", app.Content.Content.Rivals[0].Colors)[Livery.Primary].Value), ColorUtility.ToHtmlStringRGB(Palette.Rival) }, colors(rival));
        }

        /// <summary>Al pintarlo, el robot gira con la rueda y arrastrándolo, y la lista de atrás no se desplaza.</summary>
        [UnityTest]
        public IEnumerator Mouse_GiraElRobotAlPintarlo()
        {
            var mouse = TestMouse();
            yield return SceneManager.LoadSceneAsync("Partida");
            yield return null;
            var app = Object.FindAnyObjectByType<GameApp>();
            app.OpenMode(true);
            app.ShowHangar();
            yield return new WaitForSecondsRealtime(0.4f);
            var root = app.GetComponent<UIDocument>().rootVisualElement;
            yield return Click(mouse, Center(root, root.Q("ver-colores")));
            var view = root.Q("pintura-robot");
            var at = Center(root, view);
            var robot = Object.FindObjectsByType<StageActor>().Single().transform;
            yield return Hover(mouse, at);

            // La primera vuelta lo detiene; la segunda se mide con el robot quieto.
            float[] turned = new float[2];
            for (int round = 0; round < 2; round++)
            {
                float before = robot.eulerAngles.y;
                for (int notch = 0; notch < 4; notch++)
                {
                    InputSystem.QueueStateEvent(mouse, new MouseState { position = at, scroll = new Vector2(0, -1) });
                    yield return null;
                    InputSystem.QueueStateEvent(mouse, new MouseState { position = at });
                    yield return null;
                }
                yield return new WaitForSecondsRealtime(0.8f);
                turned[round] = Mathf.Abs(Mathf.DeltaAngle(before, robot.eulerAngles.y));
            }
            Debug.Log("Giro con cuatro pasos de rueda: " + turned[1]);
            Assert.Greater(turned[1], 30, "la rueda no giró el robot");
            Assert.AreEqual(0, view.GetFirstAncestorOfType<ScrollView>().scrollOffset.y, "la rueda desplazó la lista");

            float still = robot.eulerAngles.y;
            var held = new MouseState { position = at }.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left);
            InputSystem.QueueStateEvent(mouse, held);
            yield return null;
            yield return null;
            for (int step = 1; step <= 5; step++)
            {
                held.position = at + Vector2.right * (Screen.width * 0.02f * step);
                InputSystem.QueueStateEvent(mouse, held);
                yield return null;
                yield return null;
            }
            InputSystem.QueueStateEvent(mouse, new MouseState { position = held.position });
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.AreEqual(-96, Mathf.DeltaAngle(still, robot.eulerAngles.y), 12, "el robot no siguió al mouse");
        }

        /// <summary>El tutorial se completa tocando solo lo que marca, no deja hacer otra cosa y se puede saltar.</summary>
        [UnityTest]
        public IEnumerator Mouse_CompletaElTutorial()
        {
            var mouse = TestMouse();
            yield return SceneManager.LoadSceneAsync("Partida");
            yield return new WaitForSecondsRealtime(0.8f);
            var app = Object.FindAnyObjectByType<GameApp>();
            var root = app.GetComponent<UIDocument>().rootVisualElement;
            yield return Click(mouse, Center(root, root.Q("ir-tutorial")));
            var match = app.Match;
            Assert.IsNotNull(match, "no empezó");
            match.StepSeconds = 0;
            yield return Click(mouse, Center(root, root.Q("resolver")));
            Assert.AreEqual(1, match.State.Turn, "se puede resolver sin seguir los pasos");
            for (int clicks = 0; clicks < 40 && root.Q("dialogo") == null; clicks++)
            {
                if (!match.IsPlanning) { yield return null; continue; }
                CheckTexts(root);
                var next = root.Q("tutorial-seguir");
                Assert.IsTrue(next != null || root.Q("tutorial-marca").resolvedStyle.display == DisplayStyle.Flex, "no señala nada");
                yield return Click(mouse, Center(root, next ?? root.Q("tutorial-marca")));
            }
            Assert.AreEqual(Outcome.Player0Wins, match.State.Outcome);
            Assert.AreEqual(3, match.State.Turn);
            CheckTexts(root);
            Assert.IsTrue(Progress.Tutorial);
            Assert.AreEqual(0, Progress.Wins, "el tutorial cuenta como torneo");
            yield return Click(mouse, Center(root, root.Q("tutorial-menu")));
            Assert.IsNull(app.Match);
            app.StartTutorial();
            yield return null;
            yield return Click(mouse, Center(root, root.Q("tutorial-saltar")));
            Assert.IsNull(app.Match, "no se pudo saltar");
            Assert.IsNotNull(root.Q("ir-torneo"));
        }

        /// <summary>Al pasar el mouse por una ilustración el robot se mueve; al salir queda la misma foto de antes.</summary>
        [UnityTest]
        public IEnumerator Mouse_LaIlustracionCobraVidaYVuelveASuPose()
        {
            var mouse = TestMouse();
            yield return SceneManager.LoadSceneAsync("Partida");
            yield return null;
            var app = Object.FindAnyObjectByType<GameApp>();
            app.OpenMode(true);
            yield return new WaitForSecondsRealtime(0.4f);
            var root = app.GetComponent<UIDocument>().rootVisualElement;
            var option = root.Q("robot-brasa");
            var photo = option.Query<VisualElement>().ToList().Select(e => e.resolvedStyle.backgroundImage.renderTexture).First(t => t != null);
            Color32[] Pixels()
            {
                var copy = new Texture2D(photo.width, photo.height, TextureFormat.RGB24, false);
                var active = RenderTexture.active;
                RenderTexture.active = photo;
                copy.ReadPixels(new Rect(0, 0, photo.width, photo.height), 0, 0);
                RenderTexture.active = active;
                var pixels = copy.GetPixels32();
                Object.Destroy(copy);
                return pixels;
            }
            float Changed(Color32[] a, Color32[] b) => Enumerable.Range(0, a.Length).Count(i => Mathf.Abs(a[i].r - b[i].r) + Mathf.Abs(a[i].g - b[i].g) + Mathf.Abs(a[i].b - b[i].b) > 24) / (float)a.Length;

            var before = Pixels();
            yield return Hover(mouse, Center(root, option));
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(1, Object.FindObjectsByType<SplashActor>().Length, "robots animados");
            Assert.Greater(Changed(before, Pixels()), 0.1f, "el robot no se movió");
            yield return Hover(mouse, new Vector2(2, 2));
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.AreEqual(0, Object.FindObjectsByType<SplashActor>().Length, "la animación sigue gastando");
            Assert.Less(Changed(before, Pixels()), 0.01f, "la ilustración no volvió a su pose");

            // Si se cambia de pantalla en la mitad del gesto, tampoco queda nada prendido.
            yield return Hover(mouse, Center(root, option));
            Assert.AreEqual(1, Object.FindObjectsByType<SplashActor>().Length);
            app.StartMatch(3);
            yield return null;
            Assert.AreEqual(0, Object.FindObjectsByType<SplashActor>().Length, "la animación sigue durante la partida");
            Assert.Less(Changed(before, Pixels()), 0.01f, "la foto quedó en la mitad del gesto");
        }

        /// <summary>Maneja el juego con un mouse simulado: menú, casilla, carta y resolver.</summary>
        [UnityTest]
        public IEnumerator Mouse_JuegaUnTurno()
        {
            var mouse = TestMouse();
            yield return SceneManager.LoadSceneAsync("Partida");
            yield return null;
            yield return null;
            var app = Object.FindAnyObjectByType<GameApp>();
            var root = app.GetComponent<UIDocument>().rootVisualElement;
            var cameraHome = new Vector3(0, 12.4f, -10.6f);

            // El menú principal lleva a cada modo, y Escape vuelve.
            CheckTexts(root);
            Assert.IsNull(FindButton(root, "Jugar"), "el menú principal no elige partida");
            Assert.AreEqual(Track.Menu, Sound.Playing);
            // Los volúmenes se cambian de a un paso y se dejan como estaban.
            int level = Preferences.Music.Level;
            yield return Click(mouse, Center(root, root.Q("opciones")));
            CheckTexts(root);
            yield return Click(mouse, Center(root, root.Q(level > 0 ? "musica-menos" : "musica-mas")));
            int changed = Preferences.Music.Level;
            yield return Click(mouse, Center(root, root.Q(level > 0 ? "musica-mas" : "musica-menos")));
            Assert.AreEqual(1, Mathf.Abs(changed - level), "el volumen no cambió");
            Assert.AreEqual(level, Preferences.Music.Level);
            yield return Click(mouse, Center(root, FindButton(root, "Entendido")));
            yield return Click(mouse, Center(root, root.Q("ir-torneo")));
            CheckTexts(root);
            // En el torneo recién empezado, lo que guarda cada rival no se puede elegir.
            Assert.IsFalse(root.Q("rival-cizalla").enabledSelf, "se puede saltear a Óxido");
            yield return Click(mouse, Center(root, FindButton(root, "Hangar: elegir piezas y cartas")));
            yield return Click(mouse, Center(root, root.Q("ver-cartas")));
            CheckTexts(root);
            Assert.IsNull(FindButton(root.Q("carta-mina"), "+"), "una carta bloqueada se puede sumar");
            yield return Click(mouse, Center(root, root.Q("ver-piezas")));
            CheckTexts(root);
            yield return Click(mouse, Center(root, Shown(root, "pieza-orugas")));
            yield return Click(mouse, Center(root, Shown(root, "pieza-mortero_nova")));
            Assert.IsNotNull(root.Query<Label>().Where(l => l.text == "Piezas 7/8").First(), "una pieza bloqueada se puede elegir");
            yield return Click(mouse, Center(root, FindButton(root, "Listo")));
            CheckTexts(root);
            Assert.IsFalse(FindButton(root, "Jugar").enabledSelf, "se puede jugar con 7 piezas");
            yield return Click(mouse, Center(root, FindButton(root, "Volver")));
            Assert.IsNotNull(Object.FindAnyObjectByType<TitleScene>(), "la portada quedó vacía");
            yield return Click(mouse, Center(root, root.Q("ir-libre")));
            Assert.IsTrue(root.Q("rival-relevo").enabledSelf, "el modo libre bloquea rivales");
            Assert.IsTrue(FindButton(root, "Jugar").enabledSelf, "el torneo cambió el armado del modo libre");
            CheckTexts(root);
            // Hangar: cambia una carta y una pieza, y comprueba que lleguen a la partida.
            yield return Click(mouse, Center(root, FindButton(root, "Hangar: elegir piezas y cartas")));
            yield return Click(mouse, Center(root, root.Q("ver-cartas")));
            yield return Hover(mouse, Center(root, root.Q("carta-colibri")));
            Assert.IsNotNull(root.Q("ayuda"), "la carta del hangar no se explica");
            yield return Hover(mouse, new Vector2(2, 2));
            Assert.IsNull(root.Q("ayuda"), "la explicación queda colgada");
            CheckTexts(root);
            // La descripción más larga no puede quedar debajo de los botones de cantidad.
            root.Query<VisualElement>().Where(e => e.name != null && e.name.StartsWith("carta-")).ForEach(card =>
            {
                float limit = FindButton(card, "-").worldBound.yMin;
                card.Query<Label>().Where(l => !(l.parent.Q<Button>() is Button)).ForEach(l =>
                {
                    float height = l.MeasureTextSize(l.text, l.contentRect.width, VisualElement.MeasureMode.Exactly, 0, VisualElement.MeasureMode.Undefined).y;
                    Assert.LessOrEqual(l.worldBound.yMin + height, limit + 1, card.name + ": texto tapado: " + l.text);
                });
            });
            yield return Click(mouse, Center(root, FindButton(root.Q("carta-colibri"), "-")));
            yield return Click(mouse, Center(root, FindButton(root, "Listo")));
            Assert.IsFalse(FindButton(root, "Jugar").enabledSelf, "se puede jugar con 19 cartas");
            yield return Click(mouse, Center(root, FindButton(root, "Hangar: elegir piezas y cartas")));
            yield return Click(mouse, Center(root, root.Q("ver-cartas")));
            yield return Click(mouse, Center(root, FindButton(root.Q("carta-torreta"), "+")));
            yield return Click(mouse, Center(root, root.Q("ver-piezas")));
            CheckTexts(root);
            yield return Click(mouse, Center(root, Shown(root, "pieza-orugas")));
            yield return Click(mouse, Center(root, Shown(root, "pieza-mortero_nova")));
            yield return Click(mouse, Center(root, FindButton(root, "Listo")));

            // Cada robot y cada rival tienen su ilustración.
            foreach (var name in new[] { "robot-", "rival-" })
            {
                var options = root.Query<VisualElement>().Where(e => e.name != null && e.name.StartsWith(name) && e.name != "robot-elegido").ToList();
                Assert.AreEqual(name == "robot-" ? 16 : 6, options.Count, name);
                foreach (var option in options)
                    Assert.IsTrue(option.Query<VisualElement>().ToList().Any(e => e.resolvedStyle.backgroundImage.renderTexture != null), option.name + " sin ilustración");
            }
            yield return Click(mouse, Center(root, FindButton(root, "Jugar")));
            Assert.IsNotNull(app.Match, "el botón Jugar no respondió");
            Assert.IsNull(Object.FindAnyObjectByType<TitleScene>(), "la pelea de la portada sigue durante la partida");
            Assert.AreEqual(cameraHome, app.BoardCamera.transform.position, "la portada dejó corrida la cámara");
            Assert.AreEqual(0, Object.FindObjectsByType<StageActor>().Length, "los robots del menú siguen gastando durante la partida");
            Assert.AreEqual(Track.Battle, Sound.Playing);
            app.Match.StepSeconds = 0;
            var own = app.Match.State.Players[0];
            Assert.Contains("mortero_nova", own.Hangar);
            Assert.IsFalse(own.Hangar.Contains("orugas"));
            Assert.IsTrue(own.Deck.Contains("torreta") || own.Hand.Contains("torreta"));
            yield return null;
            yield return null;

            CheckTexts(root);
            // El rival arranca en la última fila: su vida no puede quedar tapada por la franja superior.
            var life = root.Q("vida-" + app.Match.State.MainOf(1).Id);
            Assert.GreaterOrEqual(life.worldBound.yMin, 60, "la barra de vida del rival queda tapada");

            yield return Hover(mouse, Center(root, root.Q("mano-0")));
            Assert.IsNotNull(root.Q("ayuda"), "la carta de la mano no se explica");

            var board = Object.FindAnyObjectByType<BoardView>();
            yield return Click(mouse, app.BoardCamera.WorldToScreenPoint(board.World(Cell.Parse("C1"))));
            yield return Click(mouse, Center(root, FindButton(root, "Resolver turno")));
            float limit = Time.realtimeSinceStartup + 10;
            while (app.Match.State.Turn == 1 && Time.realtimeSinceStartup < limit) yield return null;
            Assert.AreEqual(2, app.Match.State.Turn, "el botón Resolver turno no respondió");
            Assert.AreEqual(Cell.Parse("C1"), app.Match.State.MainOf(0).Cell, "el clic en la casilla no movió al robot");

            // Los mismos pasos con el teclado; con un cartel abierto no debe pasar nada.
            var keyboard = InputSystem.AddDevice<Keyboard>();
            yield return Click(mouse, Center(root, FindButton(root, "Cómo se juega")));
            yield return Press(keyboard, Key.Space);
            Assert.AreEqual(2, app.Match.State.Turn, "el atajo resolvió el turno detrás del cartel");
            while (root.Q("dialogo") != null) { root.Q("dialogo").RemoveFromHierarchy(); yield return null; }
            // Este turno se juega animado, para que también se prueben los efectos.
            app.Match.StepSeconds = 0.06f;
            yield return Press(keyboard, Key.Space);
            limit = Time.realtimeSinceStartup + 10;
            while (app.Match.State.Turn == 2 && Time.realtimeSinceStartup < limit) yield return null;
            Assert.AreEqual(3, app.Match.State.Turn, "la barra espaciadora no resolvió el turno");
            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(mouse);
        }

        /// <summary>Ningún texto a la vista puede medir menos de 14 a 1080p, ni quedar fuera de la pantalla.</summary>
        private static void CheckTexts(VisualElement root)
        {
            var screen = root.panel.visualTree.worldBound;
            Assert.GreaterOrEqual(screen.width, 1919);
            Assert.GreaterOrEqual(screen.height, 1079);
            root.Query<TextElement>().ForEach(text =>
            {
                if (string.IsNullOrEmpty(text.text) || text.resolvedStyle.display == DisplayStyle.None) return;
                Assert.GreaterOrEqual(text.resolvedStyle.fontSize, 14, text.text);
                // La ayuda del tablero se rehace en cada cuadro: recién creada, todavía no tiene tamaño.
                if (text.GetFirstAncestorOfType<ScrollView>() == null && !float.IsNaN(text.worldBound.width))
                    Assert.IsTrue(text.worldBound.xMin >= 0 && text.worldBound.xMax <= screen.xMax + 1 && text.worldBound.yMax <= screen.yMax + 1, "fuera de la pantalla: " + text.text);
            });
        }

        private static IEnumerator Press(Keyboard keyboard, Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
            yield return null;
        }

        private static Button FindButton(VisualElement root, string text) => root.Query<Button>().Where(b => b.text == text).First();

        /// <summary>Mouse simulado que reemplaza al de verdad hasta que termina la prueba.</summary>
        private Mouse TestMouse()
        {
            // Las pruebas corren sin foco en la ventana de juego.
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            // El mouse de verdad también le llega al juego: si alguien lo mueve, la prueba falla sin motivo.
            foreach (var real in InputSystem.devices)
                if (real is Pointer && real.enabled) { InputSystem.DisableDevice(real); _paused.Add(real); }
            var mouse = _mouse = InputSystem.AddDevice<Mouse>();
            mouse.MakeCurrent();
            return mouse;
        }

        private static Vector2 Center(VisualElement root, VisualElement element)
        {
            Assert.IsNotNull(element);
            var panel = root.panel.visualTree.worldBound;
            var point = element.worldBound.center;
            return new Vector2(point.x / panel.width * Screen.width, Screen.height - point.y / panel.height * Screen.height);
        }

        private static IEnumerator Hover(Mouse mouse, Vector2 at)
        {
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at });
            yield return null;
            yield return new WaitForSecondsRealtime(0.4f);
            yield return null;
        }

        /// <summary>Desplaza la lista hasta que se vea ese elemento.</summary>
        private static VisualElement Shown(VisualElement root, string name)
        {
            var element = root.Q(name);
            element.GetFirstAncestorOfType<ScrollView>().ScrollTo(element);
            return element;
        }

        private static IEnumerator Click(Mouse mouse, Vector2 at)
        {
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at });
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at }.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at });
            // Las pantallas entran creciendo: hasta que terminan, los botones se están moviendo y el próximo clic podría errar.
            yield return new WaitForSecondsRealtime(0.25f);
            yield return null;
        }
    }
}
