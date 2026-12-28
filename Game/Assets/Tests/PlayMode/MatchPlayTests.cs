using System.Collections;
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
        }

        /// <summary>Maneja el juego con un mouse simulado: menú, casilla, carta y resolver.</summary>
        [UnityTest]
        public IEnumerator Mouse_JuegaUnTurno()
        {
            // Las pruebas corren sin foco en la ventana de juego.
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var mouse = InputSystem.AddDevice<Mouse>();
            mouse.MakeCurrent();
            yield return SceneManager.LoadSceneAsync("Partida");
            yield return null;
            yield return null;
            var app = Object.FindAnyObjectByType<GameApp>();
            var root = app.GetComponent<UIDocument>().rootVisualElement;

            yield return Click(mouse, Center(root, FindButton(root, "Jugar")));
            Assert.IsNotNull(app.Match, "el botón Jugar no respondió");
            app.Match.StepSeconds = 0;
            yield return null;
            yield return null;

            var board = Object.FindAnyObjectByType<BoardView>();
            yield return Click(mouse, app.BoardCamera.WorldToScreenPoint(board.World(Cell.Parse("C1"))));
            yield return Click(mouse, Center(root, FindButton(root, "Resolver turno")));
            float limit = Time.realtimeSinceStartup + 10;
            while (app.Match.State.Turn == 1 && Time.realtimeSinceStartup < limit) yield return null;
            Assert.AreEqual(2, app.Match.State.Turn, "el botón Resolver turno no respondió");
            Assert.AreEqual(Cell.Parse("C1"), app.Match.State.MainOf(0).Cell, "el clic en la casilla no movió al robot");
            InputSystem.RemoveDevice(mouse);
        }

        private static Button FindButton(VisualElement root, string text) => root.Query<Button>().Where(b => b.text == text).First();

        private static Vector2 Center(VisualElement root, VisualElement element)
        {
            Assert.IsNotNull(element);
            var panel = root.panel.visualTree.worldBound;
            var point = element.worldBound.center;
            return new Vector2(point.x / panel.width * Screen.width, Screen.height - point.y / panel.height * Screen.height);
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
            yield return null;
            yield return null;
        }
    }
}
