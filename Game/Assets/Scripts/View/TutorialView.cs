using System;
using CardGame.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Cartel del tutorial y marco que señala qué tocar. Va sobre el registro, que en la primera partida no hace falta.</summary>
    public sealed class TutorialView
    {
        public event Action NextClicked, SkipClicked;

        private readonly VisualElement _panel, _mark = Ui.Box();
        private readonly Tutorial _tutorial;
        private readonly string _key;
        private int _shown = -1;
        private bool _watching;

        public TutorialView(VisualElement root, Tutorial tutorial, string key)
        {
            _tutorial = tutorial;
            _key = key;
            _mark.name = "tutorial-marca";
            _mark.pickingMode = PickingMode.Ignore;
            _mark.style.position = Position.Absolute;
            _mark.Border(Palette.Scrap, 4).Round(8);
            var arrow = new IconView(Icon.Down, 34, Palette.Scrap).At(top: -40);
            arrow.style.alignSelf = Align.Center;
            _mark.style.alignItems = Align.Center;
            _mark.Add(arrow);
            _panel = Ui.Box(padding: 18).At(right: 8, bottom: 8).Size(350).Skin(Palette.Panel, Palette.Scrap, 3, 16);
            _panel.name = "tutorial";
            _panel.pickingMode = PickingMode.Position;
            root.With(_mark, _panel);
        }

        /// <summary>Dibuja el paso actual; mientras se resuelve el turno, solo invita a mirar.</summary>
        public void Refresh(bool planning)
        {
            if (_shown == _tutorial.Index && _watching == !planning) return;
            _shown = _tutorial.Index;
            _watching = !planning;
            var step = _tutorial.Current;
            _panel.Clear();
            _panel.Add(Ui.Text($"TUTORIAL · {_tutorial.Index + 1} DE {_tutorial.Steps.Count}", Ui.Small, Palette.Muted, true));
            _panel.Add(Ui.Text(planning ? step.Title : "Mirá el turno", 26, Palette.Scrap, true).Gap(4));
            _panel.Add(Ui.Text(planning ? step.Text : "Todo se resuelve por fases, en el orden que ves arriba: primero las piezas, al final los ataques.", Ui.Strong).Gap(8));
            var row = Ui.Row().Gap(16);
            if (planning && step.Reads) row.Add(Button("Seguir", "tutorial-seguir", () => NextClicked?.Invoke(), Palette.Good, _key));
            row.Add(Button("Saltar tutorial", "tutorial-saltar", () => SkipClicked?.Invoke(), null, null));
            _panel.Add(row);
            _panel.Appear();
        }

        private static Button Button(string text, string name, Action go, Color? color, string key)
        {
            var button = Ui.Button(text, go, color, Ui.Body, key: key);
            button.name = name;
            // Como el resto de la partida: el teclado va por atajos.
            button.focusable = false;
            return button;
        }

        /// <summary>Ubica el marco. Los elementos se rehacen a cada rato, por eso se busca en cada cuadro.</summary>
        public void Point(VisualElement root, Planner planner, bool cardChosen, Func<Cell, Rect> cellRect)
        {
            var step = _tutorial.Current;
            Rect? at = null;
            string element = step.Element;
            if (planner != null && step.Card != null && !cardChosen) element = "mano-" + planner.Own.Hand.IndexOf(step.Card);
            if (planner != null && element != null) at = root.Q(element) is VisualElement found && found.worldBound.width > 0 ? root.WorldToLocal(found.worldBound) : (Rect?)null;
            else if (planner != null && step.Cell.HasValue) at = cellRect(step.Cell.Value);
            _mark.style.display = at.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!at.HasValue) return;
            float beat = Preferences.LessMotion ? 0 : Mathf.Sin(Time.unscaledTime * 5) * 3, grow = 6 + beat;
            _mark.style.left = at.Value.x - grow;
            _mark.style.top = at.Value.y - grow;
            _mark.style.width = at.Value.width + grow * 2;
            _mark.style.height = at.Value.height + grow * 2;
        }
    }
}
