using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Pestaña del hangar para pintar el robot: tres colores, con muestras listas y ajuste fino, y el robot en vivo al lado.</summary>
    public sealed class PaintPanel
    {
        public readonly VisualElement Root = Ui.Box(row: true);

        private static readonly (string name, string about)[] Channels =
        {
            ("Primario", "La carrocería"), ("Secundario", "Metal y articulaciones"), ("Terciario", "Detalles y luces")
        };

        private static readonly (string name, string hex)[] Swatches =
        {
            ("Blanco", "F2F5FA"), ("Gris claro", "AEB8C6"), ("Gris", "6C7686"), ("Grafito", "3A424F"), ("Negro", "171B22"), ("Rojo", "D93A3A"), ("Bordó", "7E1F33"),
            ("Naranja", "F07A2B"), ("Amarillo", "F5C832"), ("Dorado", "B98A34"), ("Marrón", "704A32"), ("Lima", "A4D838"), ("Verde", "36A35A"), ("Militar", "5B6B3C"),
            ("Turquesa", "25C7B7"), ("Celeste", "57C4F2"), ("Azul", "2F6FE0"), ("Marino", "1F3568"), ("Violeta", "7D4FE0"), ("Rosa", "F06CB0"), ("Arena", "D8C49A")
        };

        private const string Place = "pintura";
        private const float WheelDegrees = 10;
        private readonly Livery _livery;
        private readonly Portraits _portraits;
        private readonly VisualElement _controls = Ui.Box().Size(640);
        private readonly VisualElement[] _chips = new VisualElement[Livery.Count];
        private readonly Label[] _codes = new Label[Livery.Count];
        private readonly ColorBar[] _bars = new ColorBar[3];
        private int _channel;
        /// <summary>Tono, saturación y brillo. Se guardan aparte: en gris o negro el color ya no dice el tono.</summary>
        private float _hue, _saturation, _value;

        public PaintPanel(string mainId, Livery livery, Portraits portraits)
        {
            _livery = livery;
            _portraits = portraits;
            var view = portraits.Live(Place, mainId, 0, true, 740, 720);
            view.name = "pintura-robot";
            view.Border(Palette.Line, 1).Gap(0, 24);
            view.Add(Ui.Text("Girá el robot con la rueda del mouse o arrastrándolo", Ui.Body, Palette.Muted).At(left: 16, bottom: 12));
            Spin(view);
            Root.With(_controls, view);
            Build();
        }

        /// <summary>Rueda, arrastre o flechas para ver el robot de todos lados.</summary>
        private void Spin(VisualElement view)
        {
            view.pickingMode = PickingMode.Position;
            view.focusable = true;
            view.RegisterCallback<WheelEvent>(e =>
            {
                _portraits.Turn(Place, Mathf.Clamp((e.delta.y + e.delta.x) * WheelDegrees, -45, 45));
                // Sin esto, la rueda también desplazaría la lista.
                e.StopPropagation();
            });
            view.RegisterCallback<PointerDownEvent>(e => view.CapturePointer(e.pointerId));
            view.RegisterCallback<PointerMoveEvent>(e => { if (view.HasPointerCapture(e.pointerId)) _portraits.Turn(Place, -e.deltaPosition.x * 0.5f); });
            view.RegisterCallback<PointerUpEvent>(e => view.ReleasePointer(e.pointerId));
            view.RegisterCallback<NavigationMoveEvent>(e =>
            {
                if (e.direction != NavigationMoveEvent.Direction.Left && e.direction != NavigationMoveEvent.Direction.Right) return;
                _portraits.Turn(Place, e.direction == NavigationMoveEvent.Direction.Left ? 30 : -30);
                e.StopPropagation();
                view.focusController?.IgnoreEvent(e);
            });
            view.RegisterCallback<FocusInEvent>(_ => view.Border(Palette.Mine, 1));
            view.RegisterCallback<FocusOutEvent>(_ => view.Border(Palette.Line, 1));
        }

        private Color Shown(int channel) => _livery[channel] ?? _portraits.Original(channel);

        private void Build()
        {
            _controls.Clear();
            Color.RGBToHSV(Shown(_channel), out _hue, out _saturation, out _value);
            var channels = Ui.Box(row: true);
            for (int i = 0; i < Livery.Count; i++) channels.Add(Channel(i));

            var swatches = Ui.Box(row: true).Gap(4);
            swatches.style.flexWrap = Wrap.Wrap;
            foreach (var (name, hex) in Swatches) swatches.Add(Swatch(name, hex));

            _bars[0] = new ColorBar(_hue, at => Color.HSVToRGB(at, 1, 1), at => { _hue = at; Mix(); }, Save) { name = "barra-tono" };
            _bars[1] = new ColorBar(_saturation, at => Color.HSVToRGB(_hue, at, Mathf.Max(0.35f, _value)), at => { _saturation = at; Mix(); }, Save) { name = "barra-saturacion" };
            _bars[2] = new ColorBar(_value, at => Color.HSVToRGB(_hue, _saturation, at), at => { _value = at; Mix(); }, Save) { name = "barra-brillo" };

            var one = Ui.Button("Original: " + Channels[_channel].name.ToLowerInvariant(), () => Pick(null, "color-original"));
            one.name = "color-original";
            one.SetEnabled(_livery[_channel].HasValue);
            var all = Ui.Button("Todos los originales", () => { for (int i = 0; i < Livery.Count; i++) _livery.Set(i, null); Pick(null, "color-originales"); });
            all.name = "color-originales";
            all.SetEnabled(!_livery.IsOriginal);
            foreach (var button in new[] { one, all }) button.style.opacity = button.enabledSelf ? 1 : 0.4f;

            _controls.With(channels, Ui.Text("Colores listos", Ui.Strong, Palette.Muted, true).Gap(18, 4), swatches,
                Ui.Text("Ajuste fino", Ui.Strong, Palette.Muted, true).Gap(18, 4), Bar("Tono", _bars[0]), Bar("Saturación", _bars[1]), Bar("Brillo", _bars[2]),
                Ui.Row(one, all).Gap(16),
                Ui.Text("Las piezas que compres toman los mismos colores. En la partida, la barra de vida sigue mostrando de quién es cada robot.", Ui.Body, Palette.Muted).Gap(14, 4));
        }

        private VisualElement Channel(int channel)
        {
            bool on = channel == _channel;
            var chip = _chips[channel] = Ui.Box(Shown(channel)).Size(44, 44).Border(Palette.Text, 1);
            chip.pickingMode = PickingMode.Ignore;
            _codes[channel] = Ui.Text(Code(channel), Ui.Small, Palette.Muted);
            var text = Ui.Box().Gap(0, 10).With(Ui.Text(Channels[channel].name, Ui.Strong, bold: true), _codes[channel]);
            text.pickingMode = PickingMode.Ignore;
            var face = Ui.Box().Size(204, 100).Pad(12).Skin(on ? Palette.PanelLight : Palette.Panel, on ? Palette.Mine : Palette.Line, on ? 3 : 1, interactive: true);
            face.name = "canal-" + channel;
            face.style.marginLeft = face.style.marginRight = 4;
            face.With(Ui.Row(chip, text), Ui.Text(Channels[channel].about, Ui.Small, Palette.Muted).Gap(8));
            face.OnPress(() => { _channel = channel; Build(); Focus("canal-" + channel); });
            return face;
        }

        private string Code(int channel) => _livery[channel].HasValue ? "#" + ColorUtility.ToHtmlStringRGB(_livery[channel].Value) : "Original";

        private VisualElement Swatch(string name, string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var color);
            bool on = _livery[_channel].HasValue && ColorUtility.ToHtmlStringRGB(_livery[_channel].Value) == hex;
            var swatch = Ui.Box().Size(80, 52).Skin(color, on ? Palette.Text : Palette.Line, on ? 4 : 1, 8, interactive: true);
            swatch.name = "color-" + hex;
            swatch.style.marginLeft = swatch.style.marginRight = swatch.style.marginTop = swatch.style.marginBottom = 4;
            swatch.style.alignItems = Align.Center;
            swatch.style.justifyContent = Justify.Center;
            // La marca lleva fondo propio: tiene que verse sobre cualquier color.
            if (on) swatch.Add(Ui.Row(new IconView(Icon.Check, Ui.Body, Palette.Text)).Pad(4).Round(4));
            if (on) swatch[0].style.backgroundColor = Palette.Background;
            swatch.Help(name, $"Pinta el color {Channels[_channel].name.ToLowerInvariant()} de {name.ToLowerInvariant()}.");
            swatch.OnPress(() => Pick(color, swatch.name));
            return swatch;
        }

        private static VisualElement Bar(string name, ColorBar bar)
        {
            var row = Ui.Box(row: true).Gap(6, 4).With(Ui.Text(name, Ui.Body).Size(100), bar);
            row.style.alignItems = Align.Center;
            return row;
        }

        private void Pick(Color? color, string focus)
        {
            _livery.Set(_channel, color);
            Save();
            _portraits.Repaint(_livery);
            Build();
            Focus(focus);
        }

        /// <summary>Mientras se arrastra solo se repinta lo que cambia: rehacer la pantalla soltaría la barra.</summary>
        private void Mix()
        {
            _livery.Set(_channel, Color.HSVToRGB(_hue, _saturation, _value));
            _portraits.Repaint(_livery);
            _chips[_channel].style.backgroundColor = Shown(_channel);
            _codes[_channel].text = Code(_channel);
            foreach (var bar in _bars) bar.MarkDirtyRepaint();
        }

        private void Save() => _livery.Save();

        private void Focus(string name) => Root.schedule.Execute(() => Root.Q(name)?.Focus());
    }

    /// <summary>Barra que muestra los colores posibles y deja elegir uno arrastrando o con las flechas.</summary>
    public sealed class ColorBar : VisualElement
    {
        private const int Slices = 48;
        private readonly Func<float, Color> _sample;
        private readonly Action<float> _changed;
        private readonly Action _done;
        private float _at;
        private bool _focused;

        public ColorBar(float at, Func<float, Color> sample, Action<float> changed, Action done)
        {
            _at = at;
            _sample = sample;
            _changed = changed;
            _done = done;
            focusable = true;
            style.height = 40;
            style.width = 500;
            generateVisualContent += Draw;
            RegisterCallback<PointerDownEvent>(e => { this.CapturePointer(e.pointerId); Move(e.localPosition.x / layout.width); });
            RegisterCallback<PointerMoveEvent>(e => { if (this.HasPointerCapture(e.pointerId)) Move(e.localPosition.x / layout.width); });
            RegisterCallback<PointerUpEvent>(e => this.ReleasePointer(e.pointerId));
            RegisterCallback<PointerCaptureOutEvent>(_ => _done());
            RegisterCallback<NavigationMoveEvent>(e =>
            {
                if (e.direction != NavigationMoveEvent.Direction.Left && e.direction != NavigationMoveEvent.Direction.Right) return;
                Move(_at + (e.direction == NavigationMoveEvent.Direction.Right ? 0.02f : -0.02f));
                _done();
                // Las flechas a los costados mueven el valor, no el foco.
                e.StopPropagation();
                focusController?.IgnoreEvent(e);
            });
            RegisterCallback<FocusInEvent>(_ => { _focused = true; MarkDirtyRepaint(); });
            RegisterCallback<FocusOutEvent>(_ => { _focused = false; MarkDirtyRepaint(); });
        }

        public void Move(float at)
        {
            _at = Mathf.Clamp01(at);
            _changed(_at);
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            var p = context.painter2D;
            float w = layout.width, h = layout.height;
            void Block(float x, float y, float right, float bottom, Color color)
            {
                p.fillColor = color;
                p.BeginPath();
                p.MoveTo(new Vector2(x, y)); p.LineTo(new Vector2(right, y)); p.LineTo(new Vector2(right, bottom)); p.LineTo(new Vector2(x, bottom));
                p.ClosePath();
                p.Fill();
            }
            if (_focused) Block(0, 2, w, h - 2, Palette.Mine);
            float inner = w - 8;
            for (int i = 0; i < Slices; i++) Block(4 + inner * i / Slices, 6, Mathf.Min(4 + inner, 5 + inner * (i + 1) / Slices), h - 6, _sample((i + 0.5f) / Slices));
            float mark = 4 + inner * _at;
            Block(mark - 5, 0, mark + 5, h, Palette.Background);
            Block(mark - 3, 2, mark + 3, h - 2, Color.white);
        }
    }
}
