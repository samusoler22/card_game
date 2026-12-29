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

    /// <summary>Preferencias del jugador que cambian la interfaz.</summary>
    public static class Preferences
    {
        private const string Key = "opciones.menos_movimiento";
        public static bool LessMotion
        {
            get => PlayerPrefs.GetInt(Key, 0) == 1;
            set { PlayerPrefs.SetInt(Key, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        private const string CameraKey = "opciones.camara_de_accion";
        /// <summary>Acercamientos en los golpes fuertes. Con menos movimiento tampoco se hacen.</summary>
        public static bool ActionCamera
        {
            get => PlayerPrefs.GetInt(CameraKey, 1) == 1;
            set { PlayerPrefs.SetInt(CameraKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static readonly Volume Master = new Volume("general", 8), Music = new Volume("musica", 7), Effects = new Volume("efectos", 10);
        public static float MasterVolume => Master.Level / 10f;
        public static float MusicVolume => Music.Level / 10f;
        public static float EffectsVolume => Effects.Level / 10f;

        /// <summary>Volumen de 0 a 10. Se lee una vez y queda en memoria: se consulta en cada cuadro.</summary>
        public sealed class Volume
        {
            private readonly string _key;
            private readonly int _initial;
            private int? _level;

            public Volume(string name, int initial) { _key = "opciones.volumen." + name; _initial = initial; }

            public int Level
            {
                get => _level ??= Mathf.Clamp(PlayerPrefs.GetInt(_key, _initial), 0, 10);
                set { _level = Mathf.Clamp(value, 0, 10); PlayerPrefs.SetInt(_key, _level.Value); PlayerPrefs.Save(); }
            }
        }
    }

    /// <summary>Avance del torneo. Comparte prefijo con los armados, así las pruebas no tocan los del jugador.</summary>
    public static class Progress
    {
        private static string WinsKey => LoadoutEditor.SavePrefix + "torneo.victorias";

        public static int Wins
        {
            get => PlayerPrefs.GetInt(WinsKey, 0);
            set { PlayerPrefs.SetInt(WinsKey, value); PlayerPrefs.Save(); }
        }

        private static string TutorialKey => LoadoutEditor.SavePrefix + "tutorial";

        /// <summary>Ya se hizo o se saltó el tutorial: el menú deja de recomendarlo.</summary>
        public static bool Tutorial
        {
            get => PlayerPrefs.GetInt(TutorialKey, 0) == 1;
            set { PlayerPrefs.SetInt(TutorialKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }
    }

    /// <summary>Atajos para construir la interfaz por código con un estilo parejo.</summary>
    public static class Ui
    {
        /// <summary>Tamaños de letra a 1080p. Nada baja de Small.</summary>
        public const int Small = 14, Body = 16, Strong = 18, Title = 22, Key = 28;

        /// <summary>El recuadro de foco solo se muestra cuando se navega con el teclado.</summary>
        private static bool _keyboard;

        public static void TrackInput(VisualElement root)
        {
            root.RegisterCallback<PointerDownEvent>(_ => SetKeyboard(root, false), TrickleDown.TrickleDown);
            root.RegisterCallback<NavigationMoveEvent>(_ => SetKeyboard(root, true), TrickleDown.TrickleDown);
        }

        private static void SetKeyboard(VisualElement root, bool on)
        {
            if (_keyboard == on) return;
            _keyboard = on;
            (root.focusController?.focusedElement as VisualElement)?.MarkDirtyRepaint();
        }

        public static VisualElement Box(Color? background = null, float padding = 0, bool row = false)
        {
            var box = new VisualElement();
            box.style.flexShrink = 0;
            box.style.flexDirection = row ? FlexDirection.Row : FlexDirection.Column;
            if (background.HasValue) box.style.backgroundColor = background.Value;
            box.Pad(padding);
            return box;
        }

        /// <summary>Fila con sus elementos centrados en altura, que no intercepta el mouse.</summary>
        public static VisualElement Row(params VisualElement[] children)
        {
            var row = Box(row: true).With(children);
            row.style.alignItems = Align.Center;
            row.pickingMode = PickingMode.Ignore;
            return row;
        }

        public static VisualElement Space()
        {
            var space = new VisualElement { pickingMode = PickingMode.Ignore };
            space.style.flexGrow = 1;
            return space;
        }

        /// <summary>Contenedor que deja pasar los clics al tablero.</summary>
        public static VisualElement Layer()
        {
            var layer = new VisualElement { pickingMode = PickingMode.Ignore };
            layer.style.position = Position.Absolute;
            layer.style.left = layer.style.right = layer.style.top = layer.style.bottom = 0;
            return layer;
        }

        public static Label Text(string text, int size = Strong, Color? color = null, bool bold = false)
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

        /// <summary>Texto en un solo renglón; si no entra, termina en puntos suspensivos.</summary>
        public static Label Line(string text, int size, Color? color = null, bool bold = false)
        {
            var label = Text(text, size, color, bold);
            label.style.whiteSpace = WhiteSpace.NoWrap;
            label.style.overflow = Overflow.Hidden;
            label.style.textOverflow = TextOverflow.Ellipsis;
            label.style.flexShrink = 1;
            return label;
        }

        /// <summary>Lista con una barra de desplazamiento fina y oscura.</summary>
        public static ScrollView Scroll()
        {
            var view = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden, mouseWheelScrollSize = 60 };
            view.style.flexGrow = view.style.flexShrink = 1;
            var bar = view.verticalScroller;
            bar.lowButton.style.display = bar.highButton.style.display = DisplayStyle.None;
            bar.style.width = 12;
            bar.style.borderLeftWidth = 0;
            bar.slider.style.marginTop = bar.slider.style.marginBottom = 0;
            bar.slider.focusable = false;
            foreach (var (part, color) in new[] { ("unity-tracker", Palette.Panel), ("unity-dragger", Palette.Line) })
            {
                var piece = bar.slider.Q(part);
                if (piece == null) continue;
                piece.style.backgroundColor = color;
                piece.Border(Color.clear, 0).Round(4);
                piece.style.width = 8;
                piece.style.left = 2;
            }
            return view;
        }

        /// <summary>Contorno oscuro, para leer sobre cualquier fondo del tablero.</summary>
        public static Label Outlined(this Label label)
        {
            label.style.unityTextOutlineColor = Palette.Background;
            label.style.unityTextOutlineWidth = 0.25f;
            label.style.textShadow = new TextShadow { offset = new Vector2(0, 2), blurRadius = 2, color = new Color(0, 0, 0, 0.8f) };
            return label;
        }

        public static Button Button(string text, Action onClick, Color? color = null, int size = Strong, Icon icon = Icon.None, string key = null)
        {
            var button = new Button(() => { Sound.Play(Cue.Click); onClick(); }) { text = text };
            var ink = color.HasValue ? Palette.Background : Palette.Text;
            button.style.fontSize = size;
            button.style.unityFontStyleAndWeight = FontStyle.Bold;
            button.style.color = ink;
            button.style.backgroundColor = Color.clear;
            button.style.borderLeftWidth = button.style.borderRightWidth = button.style.borderTopWidth = button.style.borderBottomWidth = 0;
            button.style.minHeight = 48;
            button.style.paddingLeft = icon == Icon.None ? 18 : size + 24;
            button.style.paddingRight = key == null ? 18 : 30 + key.Length * 9;
            button.style.paddingTop = button.style.paddingBottom = 8;
            button.style.marginLeft = button.style.marginRight = button.style.marginTop = button.style.marginBottom = 4;
            if (icon != Icon.None) button.Add(Pin(new IconView(icon, size, ink), 14, null));
            if (key != null) button.Add(Pin(KeyTag(key, ink), null, 10));
            // Con elementos adentro, el botón deja de medir su texto: se lo mide a mano.
            if (icon != Icon.None || key != null)
                button.RegisterCallback<GeometryChangedEvent>(_ =>
                {
                    float text = button.MeasureTextSize(button.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x;
                    float width = Mathf.Ceil(text + button.resolvedStyle.paddingLeft + button.resolvedStyle.paddingRight) + 2;
                    if (!Mathf.Approximately(button.style.minWidth.value.value, width)) button.style.minWidth = width;
                });
            return button.Skin(color ?? Palette.PanelLight, color ?? Palette.Line, interactive: true);
        }

        /// <summary>Fija un elemento a un costado, centrado en altura.</summary>
        private static VisualElement Pin(VisualElement e, float? left, float? right)
        {
            var holder = Layer();
            holder.style.left = left.HasValue ? left.Value : StyleKeyword.Auto;
            holder.style.right = right.HasValue ? right.Value : StyleKeyword.Auto;
            holder.style.justifyContent = Justify.Center;
            holder.Add(e);
            return holder;
        }

        /// <summary>Tecla que hace lo mismo que el elemento.</summary>
        public static Label KeyTag(string key, Color color)
        {
            var tag = Text(key, Small, color, true).Round(3).Border(color, 1);
            tag.style.paddingLeft = tag.style.paddingRight = 5;
            tag.style.opacity = 0.75f;
            return tag;
        }

        /// <summary>
        /// Panel con esquinas cortadas. Si es interactivo se aclara al pasar el mouse y muestra un recuadro al navegar con teclado.
        /// </summary>
        public static T Skin<T>(this T e, Color fill, Color? line = null, float width = 1, float cut = 10, Color? accent = null, bool interactive = false) where T : VisualElement
        {
            bool hover = false, focus = false;
            var edge = line ?? Palette.Line;
            // Se dibuja antes que el texto del propio elemento.
            e.generateVisualContent = context =>
            {
                float w = e.layout.width, h = e.layout.height;
                if (float.IsNaN(w) || w <= 0) return;
                var p = context.painter2D;
                void Shape(float inset)
                {
                    float c = Mathf.Max(0, cut - inset * 0.4f);
                    p.BeginPath();
                    p.MoveTo(new Vector2(inset + c, inset));
                    p.LineTo(new Vector2(w - inset, inset));
                    p.LineTo(new Vector2(w - inset, h - inset - c));
                    p.LineTo(new Vector2(w - inset - c, h - inset));
                    p.LineTo(new Vector2(inset, h - inset));
                    p.LineTo(new Vector2(inset, inset + c));
                    p.ClosePath();
                }
                bool lit = hover && e.enabledSelf, ring = focus && _keyboard;
                p.fillColor = lit ? Color.Lerp(fill, Color.white, 0.12f) : fill;
                Shape(0);
                p.Fill();
                p.lineWidth = ring ? 4 : lit ? Mathf.Max(2, width) : width;
                p.strokeColor = ring ? Color.white : lit ? Color.Lerp(edge, Color.white, 0.5f) : edge;
                Shape(p.lineWidth / 2);
                p.Stroke();
                if (!accent.HasValue) return;
                p.strokeColor = accent.Value;
                p.lineWidth = 4;
                p.BeginPath();
                p.MoveTo(new Vector2(2, cut));
                p.LineTo(new Vector2(2, h));
                p.Stroke();
            } + e.generateVisualContent;
            if (!interactive) return e;
            e.RegisterCallback<PointerEnterEvent>(_ => { hover = true; e.MarkDirtyRepaint(); if (e.enabledInHierarchy) Sound.Play(Cue.Hover); });
            e.RegisterCallback<PointerLeaveEvent>(_ => { hover = false; e.MarkDirtyRepaint(); });
            e.RegisterCallback<FocusInEvent>(_ => { focus = true; e.MarkDirtyRepaint(); });
            e.RegisterCallback<FocusOutEvent>(_ => { focus = false; e.MarkDirtyRepaint(); });
            return e;
        }

        /// <summary>Responde al clic y, si puede recibir el foco, a la tecla de aceptar. Lo que no recibe foco (la mano, el hangar en partida) suena según lo que pase.</summary>
        public static T OnPress<T>(this T e, Action action, bool focusable = true) where T : VisualElement
        {
            e.focusable = focusable;
            void Press() { if (focusable) Sound.Play(Cue.Click); action(); }
            e.RegisterCallback<ClickEvent>(_ => Press());
            e.RegisterCallback<NavigationSubmitEvent>(submit => { if (submit.target == e) Press(); });
            return e;
        }

        /// <summary>Aparece con un fundido corto y un crecimiento mínimo. Con menos movimiento queda solo el fundido.</summary>
        public static T Appear<T>(this T e, int delay = 0, float opacity = 1) where T : VisualElement
        {
            e.style.opacity = 0;
            if (!Preferences.LessMotion) e.style.scale = new Scale(Vector2.one * 0.95f);
            e.schedule.Execute(() =>
            {
                e.style.transitionProperty = new System.Collections.Generic.List<StylePropertyName> { "opacity", "scale" };
                e.style.transitionDuration = new System.Collections.Generic.List<TimeValue> { new TimeValue(180, TimeUnit.Millisecond) };
                e.style.opacity = opacity;
                e.style.scale = new Scale(Vector2.one);
            }).StartingIn(delay + 20);
            return e;
        }

        /// <summary>Crece apenas bajo el mouse, salvo que el jugador pida menos movimiento.</summary>
        public static T Grow<T>(this T e) where T : VisualElement
        {
            if (Preferences.LessMotion) return e;
            e.style.transitionProperty = new System.Collections.Generic.List<StylePropertyName> { "scale" };
            e.style.transitionDuration = new System.Collections.Generic.List<TimeValue> { new TimeValue(120, TimeUnit.Millisecond) };
            e.RegisterCallback<PointerEnterEvent>(_ => e.style.scale = new Scale(Vector2.one * 1.05f));
            e.RegisterCallback<PointerLeaveEvent>(_ => e.style.scale = new Scale(Vector2.one));
            return e;
        }

        /// <summary>Ícono con un número: se entiende sin depender del color.</summary>
        public static VisualElement Stat(Icon icon, string value, Color color, int size = Strong, string label = null)
        {
            var number = Text(value, size, bold: true).Gap(0, 5);
            return Row(new IconView(icon, size, color), number, label == null ? null : Text(label, Small, Palette.Muted).Gap(0, 5));
        }

        public static VisualElement Heading(string text, Icon icon, Color color) => Row(new IconView(icon, Title, color), Text(text, Title, color, true).Gap(0, 10));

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

        /// <summary>Ubica un elemento respecto de los bordes de su contenedor.</summary>
        public static T At<T>(this T e, float? left = null, float? top = null, float? right = null, float? bottom = null) where T : VisualElement
        {
            e.style.position = Position.Absolute;
            if (left.HasValue) e.style.left = left.Value;
            if (top.HasValue) e.style.top = top.Value;
            if (right.HasValue) e.style.right = right.Value;
            if (bottom.HasValue) e.style.bottom = bottom.Value;
            return e;
        }

        public static T With<T>(this T parent, params VisualElement[] children) where T : VisualElement
        {
            foreach (var child in children) if (child != null) parent.Add(child);
            return parent;
        }
    }

    /// <summary>Barra de vida con una marca cada 5 puntos. Lo perdido queda en blanco un instante.</summary>
    public sealed class LifeBar : VisualElement
    {
        private readonly Color _color;
        private float _value, _trail, _max = 1;
        private IVisualElementScheduledItem _fall;

        public LifeBar(Color color, float height)
        {
            _color = color;
            pickingMode = PickingMode.Ignore;
            style.height = height;
            style.flexShrink = 0;
            style.alignSelf = Align.Stretch;
            generateVisualContent += Draw;
        }

        public LifeBar Set(int value, int max)
        {
            _value = Mathf.Max(0, value);
            _max = Mathf.Max(1, max);
            if (panel == null || Preferences.LessMotion || _trail < _value) _trail = _value;
            else if (_trail > _value)
            {
                _fall?.Pause();
                _fall = schedule.Execute(() => { _trail = Mathf.MoveTowards(_trail, _value, _max * 0.02f); MarkDirtyRepaint(); }).StartingIn(250).Every(16).Until(() => _trail <= _value);
            }
            MarkDirtyRepaint();
            return this;
        }

        private void Draw(MeshGenerationContext context)
        {
            var p = context.painter2D;
            float w = layout.width, h = layout.height;
            void Band(float from, float to, Color color)
            {
                if (to <= from) return;
                p.fillColor = color;
                p.BeginPath();
                p.MoveTo(new Vector2(from, 0)); p.LineTo(new Vector2(to, 0)); p.LineTo(new Vector2(to, h)); p.LineTo(new Vector2(from, h));
                p.ClosePath();
                p.Fill();
            }
            Band(0, w, Palette.Background);
            float inner = w - 4;
            Band(2, 2 + inner * Mathf.Clamp01(_trail / _max), Color.white);
            Band(2, 2 + inner * Mathf.Clamp01(_value / _max), _color);
            for (int mark = 5; mark < _max; mark += 5) Band(2 + inner * mark / _max - 0.75f, 2 + inner * mark / _max + 0.75f, Palette.Background);
        }
    }
}
