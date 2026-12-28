using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Explicación que aparece al pasar el mouse por un elemento.</summary>
    public sealed class HelpNote
    {
        public string Title, Body;
        /// <summary>Se muestra arriba del elemento en vez de al costado.</summary>
        public bool Above;
    }

    /// <summary>Atajos para construir la interfaz por código con un estilo parejo.</summary>
    public static class Ui
    {
        public static VisualElement Box(Color? background = null, float padding = 0, bool row = false)
        {
            var box = new VisualElement();
            box.style.flexShrink = 0;
            box.style.flexDirection = row ? FlexDirection.Row : FlexDirection.Column;
            if (background.HasValue) box.style.backgroundColor = background.Value;
            box.Pad(padding);
            return box;
        }

        /// <summary>Contenedor que deja pasar los clics al tablero.</summary>
        public static VisualElement Layer()
        {
            var layer = new VisualElement { pickingMode = PickingMode.Ignore };
            layer.style.position = Position.Absolute;
            layer.style.left = layer.style.right = layer.style.top = layer.style.bottom = 0;
            return layer;
        }

        public static Label Text(string text, int size = 18, Color? color = null, bool bold = false)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.style.flexShrink = 0;
            label.style.fontSize = size;
            label.style.color = color ?? Palette.Text;
            label.style.whiteSpace = WhiteSpace.Normal;
            label.style.unityFontStyleAndWeight = bold ? FontStyle.Bold : FontStyle.Normal;
            label.Pad(0);
            label.style.marginLeft = label.style.marginRight = label.style.marginTop = label.style.marginBottom = 0;
            return label;
        }

        public static Button Button(string text, Action onClick, Color? color = null, int size = 18)
        {
            var button = new Button(onClick) { text = text };
            button.style.fontSize = size;
            button.style.unityFontStyleAndWeight = FontStyle.Bold;
            button.style.color = color.HasValue ? Palette.Background : Palette.Text;
            button.style.backgroundColor = color ?? Palette.PanelLight;
            button.style.paddingLeft = button.style.paddingRight = 16;
            button.style.paddingTop = button.style.paddingBottom = 10;
            button.style.marginLeft = button.style.marginRight = button.style.marginTop = button.style.marginBottom = 4;
            return button.Round(6).Border(color ?? Palette.Line, 1);
        }

        public static T Help<T>(this T e, string title, string body, bool above = false) where T : VisualElement
        {
            e.userData = new HelpNote { Title = title, Body = body, Above = above };
            return e;
        }

        public static T Pad<T>(this T e, float all) where T : VisualElement
        {
            e.style.paddingLeft = e.style.paddingRight = e.style.paddingTop = e.style.paddingBottom = all;
            return e;
        }

        public static T Round<T>(this T e, float radius) where T : VisualElement
        {
            e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = radius;
            return e;
        }

        public static T Border<T>(this T e, Color color, float width) where T : VisualElement
        {
            e.style.borderLeftColor = e.style.borderRightColor = e.style.borderTopColor = e.style.borderBottomColor = color;
            e.style.borderLeftWidth = e.style.borderRightWidth = e.style.borderTopWidth = e.style.borderBottomWidth = width;
            return e;
        }

        public static T Size<T>(this T e, float? width = null, float? height = null) where T : VisualElement
        {
            if (width.HasValue) e.style.width = width.Value;
            if (height.HasValue) e.style.height = height.Value;
            return e;
        }

        public static T Gap<T>(this T e, float top = 0, float left = 0) where T : VisualElement
        {
            e.style.marginTop = top;
            e.style.marginLeft = left;
            return e;
        }

        public static T With<T>(this T parent, params VisualElement[] children) where T : VisualElement
        {
            foreach (var child in children) if (child != null) parent.Add(child);
            return parent;
        }

        public static VisualElement Bar(float ratio, Color color, float height)
        {
            var back = Box(Palette.Background).Round(3).Size(height: height);
            back.pickingMode = PickingMode.Ignore;
            var fill = Box(color).Round(3);
            fill.pickingMode = PickingMode.Ignore;
            fill.style.height = Length.Percent(100);
            fill.style.width = Length.Percent(Mathf.Clamp01(ratio) * 100);
            return back.With(fill);
        }
    }
}
