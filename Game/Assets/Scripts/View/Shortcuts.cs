using System;
using UnityEngine.InputSystem;

namespace CardGame.View
{
    /// <summary>Atajos de teclado de la partida. La interfaz muestra la tecla real de cada uno, no un texto fijo.</summary>
    public sealed class Shortcuts : IDisposable
    {
        public readonly InputAction Resolve = Key("space"), Attack = Key("q"), Threats = Key("e"), Clear = Key("c"), Cancel = Key("escape");
        public readonly InputAction[] Cards = { Key("1"), Key("2"), Key("3"), Key("4"), Key("5"), Key("6"), Key("7"), Key("8") };

        private static InputAction Key(string name)
        {
            var action = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/" + name);
            action.Enable();
            return action;
        }

        public static string Label(InputAction action)
        {
            string key = action.GetBindingDisplayString();
            return key == "Space" ? "Espacio" : key == "Escape" ? "Esc" : key;
        }

        public void Dispose()
        {
            foreach (var action in new[] { Resolve, Attack, Threats, Clear, Cancel }) action.Dispose();
            foreach (var action in Cards) action.Dispose();
        }
    }
}
