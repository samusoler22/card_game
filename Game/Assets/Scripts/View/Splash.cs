using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace CardGame.View
{
    /// <summary>Ilustración de un robot: primer plano en pose de combate, con su arma y un fondo propio.
    /// Se dibuja con el modelo real, así respeta los colores elegidos.</summary>
    public static class Splash
    {
        private enum Motif { Rays, Rings, Hexagons, Streaks, Web, Embers }

        private sealed class Shot
        {
            public Color Theme;
            public Motif Motif;
            /// <summary>Hacia dónde mira el robot (0 es a cámara), parte de su alto que entra, y corrimiento del encuadre.</summary>
            public float Yaw = 30, Zoom = 0.6f, Right, Up;
            /// <summary>Giros de las partes: "Parte x y z; ...".</summary>
            public string Pose = Ready;
            /// <summary>Con dos cuerpos: la segunda forma posa y la primera pasa por detrás, corrida (derecha, arriba, al fondo) y girada.</summary>
            public Vector3 Beside, Bank;
        }

        private const string Ready = "Torso 8 -10 0; Cabeza -6 -8 0; Brazo_D -22 28 0; Brazo_I 26 -14 0; Muslo_D -24 0 0; Muslo_I 18 0 0; Canilla_I 18 0 0";
        private static readonly Vector3 Studio = new Vector3(0, -540, 0);

        private static Color Hex(string text) { ColorUtility.TryParseHtmlString("#" + text, out var color); return color; }

        private static readonly Dictionary<string, Shot> Shots = new Dictionary<string, Shot>
        {
            ["vanta"] = new Shot { Theme = Hex("2F8FE0"), Motif = Motif.Streaks },
            ["bastion"] = new Shot { Theme = Hex("5A7391"), Motif = Motif.Hexagons, Yaw = -32, Zoom = 1.2f, Right = 0.02f, Up = -0.04f, Pose = "Torso 4 6 0; Cabeza -4 8 0; Brazo_D 6 16 0; Brazo_I 12 0 0; Muslo_D -12 0 0; Pie_D 12 0 0; Muslo_I 10 0 0; Pie_I -10 0 0" },
            ["aguja"] = new Shot
            {
                Theme = Hex("2FA88C"), Motif = Motif.Rings, Zoom = 0.78f, Up = 0.09f,
                Pose = "Torso 12 -4 0; Cabeza 14 -20 -6; Brazo_D -26 24 0; Brazo_I 26 -14 0; Muslo_D -24 0 0; Muslo_I 18 0 0; Canilla_I 18 0 0"
            },
            ["ariete"] = new Shot { Theme = Hex("C9483B"), Motif = Motif.Streaks, Zoom = 0.78f },
            ["colmena"] = new Shot { Theme = Hex("D6A02C"), Motif = Motif.Hexagons, Yaw = 36, Zoom = 1.08f, Up = 0.03f },
            ["forja"] = new Shot { Theme = Hex("D9742B"), Motif = Motif.Embers, Yaw = 26, Zoom = 1.1f, Right = 0.03f, Up = 0.04f },
            ["jano"] = new Shot { Theme = Hex("8058D8"), Motif = Motif.Rays, Yaw = 26, Zoom = 1f, Right = 0.03f, Up = 0.01f },
            ["azor"] = new Shot
            {
                Theme = Hex("3FA9E8"), Motif = Motif.Streaks, Yaw = 42, Zoom = 1.16f, Up = 0.28f, Beside = new Vector3(0.1f, 0.98f, 0.5f), Bank = new Vector3(-4, 20, 35),
                Pose = "Torso_F2 -4 -6 0; Cabeza 20 -16 -4; Brazo_D 2 4 0; Ala_D_F2 0 0 -16; Ala_I_F2 0 0 16; Muslo_D -10 0 0; Canilla_D 10 0 0; Muslo_I 8 0 0"
            },
            ["nautilo"] = new Shot { Theme = Hex("1F63C4"), Motif = Motif.Rings, Yaw = 34, Zoom = 1.5f, Right = -0.02f, Up = 0.12f, Pose = "Pinza_D -14 10 0; Pinza_I -8 -10 0; Cabeza 4 -6 0" },
            ["parca"] = new Shot { Theme = Hex("6E3BB0"), Motif = Motif.Embers },
            ["pirana"] = new Shot { Theme = Hex("1E9E9A"), Motif = Motif.Streaks, Yaw = 46, Zoom = 1.2f, Right = -0.06f, Up = 0.35f, Pose = "Cabeza -10 0 0; Cola 0 24 0" },
            ["brasa"] = new Shot { Theme = Hex("E2502A"), Motif = Motif.Embers },
            ["nemea"] = new Shot { Theme = Hex("D9A441"), Motif = Motif.Rays, Yaw = 62, Zoom = 1.05f, Right = 0.12f, Up = 0.14f, Pose = "Cabeza -4 -20 0; Pata_AD -30 0 0; Cola 0 14 0; Brazo_D 0 -14 0" },
            ["tejedora"] = new Shot { Theme = Hex("5E9E3A"), Motif = Motif.Web, Yaw = 26, Zoom = 1.05f, Up = 0, Pose = "Pata_AD -16 0 0; Cabeza 4 -8 0" },
            ["orbita"] = new Shot { Theme = Hex("B04BC8"), Motif = Motif.Rings, Zoom = 0.7f },
            ["eco"] = new Shot { Theme = Hex("8B5BD6"), Motif = Motif.Rings, Yaw = 34, Zoom = 1.2f, Right = 0.02f, Up = 0.07f, Pose = "Cabeza -4 -10 0; Pata_AD -14 0 0; Cola 0 -16 0; Bocina_D 0 0 -5; Bocina_I 0 0 5" }
        };

        private static Material _paint;

        /// <summary>El robot en pose, su cámara y sus fondos, listos para una foto o para animarse.</summary>
        public sealed class Scene
        {
            public GameObject Root;
            public Camera Camera;
            public Transform Model, Front, Back;
            /// <summary>Alto del robot: los movimientos se miden con él.</summary>
            public float Size;
            public Color Theme;
            public readonly Dictionary<string, Transform> Parts = new Dictionary<string, Transform>();
            /// <summary>Partes que se mueven, con su giro en la foto.</summary>
            public readonly List<(string name, Quaternion rest)> Rest = new List<(string, Quaternion)>();
            public readonly List<(Transform part, Quaternion rest)> Spinners = new List<(Transform, Quaternion)>();
            internal Transform Weapon;

            public Vector3 Chest => Parts.TryGetValue("Torso", out var torso) ? torso.position : Model.position + Vector3.up * Size / 2;

            /// <summary>Onda que se abre detrás del robot.</summary>
            public Transform Shock(Vector3 at, float thick) => Place(at + Camera.transform.forward * (Size * 0.6f), pen =>
            {
                pen.Ring(Vector2.zero, 0.5f, thick, Fade(Tint(Theme, 0.85f), 0.95f));
                pen.Ring(Vector2.zero, 0.4f, thick * 0.35f, Fade(Tint(Theme, 0.6f), 0.7f));
            });

            /// <summary>Fogonazo en la punta del arma.</summary>
            public Transform Flash()
            {
                var gun = Weapon != null ? Portraits.BoundsOf(Weapon.gameObject) : new Bounds(Chest, Vector3.zero);
                var tip = gun.center + Model.forward * Vector3.Dot(gun.extents, new Vector3(Mathf.Abs(Model.forward.x), 0, Mathf.Abs(Model.forward.z)));
                return Place(tip - Camera.transform.forward * (Size * 0.1f), pen =>
                {
                    pen.Glow(Vector2.zero, 0.5f, Fade(Tint(Theme, 0.75f), 0.95f));
                    for (int i = 0; i < 6; i++) pen.Line(Vector2.zero, Pen.Round(i / 6f + 0.04f) * (i % 2 == 0 ? 0.5f : 0.3f), 0.07f, Color.white, Fade(Color.white, 0));
                });
            }

            private Transform Place(Vector3 at, Action<Pen> draw)
            {
                var shape = Shape(draw, Camera.aspect);
                shape.SetParent(Root.transform, false);
                shape.SetPositionAndRotation(at, Camera.transform.rotation);
                return shape;
            }

            public void Remove(Transform shape)
            {
                UnityEngine.Object.DestroyImmediate(shape.GetComponent<MeshFilter>().sharedMesh);
                UnityEngine.Object.DestroyImmediate(shape.gameObject);
            }

            /// <summary>Saca la foto y desarma todo ya mismo, para que no salga en la próxima.</summary>
            public void Finish()
            {
                Camera.enabled = false;
                Camera.Render();
                Camera.targetTexture = null;
                Remove(Front);
                Remove(Back);
                UnityEngine.Object.DestroyImmediate(Root);
            }
        }

        /// <summary>Nulo si el robot no tiene modelo.</summary>
        public static RenderTexture Take(ModelPainter painter, string id, int owner, Livery livery, string weapon, int width, int height)
        {
            var photo = new RenderTexture(width * 2, height * 2, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4, name = "Ilustración " + id };
            var scene = Build(painter, id, owner, livery, weapon, photo, Studio);
            if (scene == null) return null;
            scene.Finish();
            return photo;
        }

        /// <summary>Arma la escena de la ilustración en ese lugar, apuntada a esa textura. Nulo si el robot no tiene modelo.</summary>
        public static Scene Build(ModelPainter painter, string id, int owner, Livery livery, string weapon, RenderTexture photo, Vector3 at)
        {
            var root = new GameObject("Ilustración " + id);
            root.transform.position = at;
            var model = painter.Create(id, root.transform, owner, livery);
            if (model == null) { UnityEngine.Object.DestroyImmediate(root); return null; }
            if (!Shots.TryGetValue(id, out var shot)) shot = new Shot { Theme = Palette.Mine };
            model.transform.rotation = Quaternion.Euler(0, 180 + shot.Yaw, 0);

            var scene = new Scene { Root = root, Model = model.transform, Theme = shot.Theme };
            var parts = scene.Parts;
            foreach (var part in model.GetComponentsInChildren<Transform>(true)) parts[part.name] = part;
            bool pair = shot.Beside != Vector3.zero;
            if (pair)
                foreach (var part in parts.Values) if (part.name.StartsWith(UnitAnimator.SecondPart)) part.gameObject.SetActive(true);
            var size = Portraits.BoundsOf(model).size;
            if (pair)
                foreach (var part in parts.Values)
                    if (part.name.StartsWith(UnitAnimator.FirstPart)) { part.position += shot.Beside; part.localRotation *= Quaternion.Euler(shot.Bank); }
            scene.Size = size.y;
            foreach (var turn in Parse(shot.Pose))
                if (parts.TryGetValue(turn.Key, out var part)) part.localRotation *= Quaternion.Euler(turn.Value);
            foreach (var entry in parts)
            {
                if (entry.Value == model.transform) continue;
                if (entry.Key.StartsWith("Aro") || entry.Key.StartsWith("Turbina") || entry.Key.StartsWith("Reticula")) scene.Spinners.Add((entry.Value, entry.Value.localRotation));
                else if (Moves(entry.Key)) scene.Rest.Add((entry.Key, entry.Value.localRotation));
            }
            foreach (var body in new[] { "", UnitAnimator.Twin, UnitAnimator.SecondBody })
            {
                if (parts.TryGetValue("Arma_serie" + body, out var stock)) scene.Weapon = stock;
                if (weapon == null || !(parts.TryGetValue(UnitAnimator.OwnSpot + weapon, out var hand) || parts.TryGetValue("Ancla_Arma" + body, out hand)) || !(painter.Create(weapon, hand, owner, livery ?? painter.LiveryOf(id, owner)) is GameObject gun)) continue;
                scene.Weapon = gun.transform;
                if (stock != null) stock.gameObject.SetActive(false);
            }

            // Desde abajo y con lente abierto: el robot se ve enorme y lo que está adelante, más grande.
            var camera = scene.Camera = new GameObject("Ilustrador").AddComponent<Camera>();
            camera.enabled = false;
            camera.transform.SetParent(root.transform, false);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Shade(shot.Theme, 0.15f);
            camera.fieldOfView = 38;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 12;
            camera.targetTexture = photo;
            camera.aspect = photo.width / (float)photo.height;
            camera.transform.rotation = Quaternion.LookRotation(new Vector3(0.1f, 0.2f, 1)) * Quaternion.Euler(0, 0, -5);
            var head = parts.TryGetValue("Cabeza", out var top) ? top.position : at + Vector3.up * size.y * 0.7f;
            float tall = size.y * shot.Zoom, distance = tall / 2 / Mathf.Tan(camera.fieldOfView * Mathf.Deg2Rad / 2);
            var focus = head + camera.transform.up * (tall * (shot.Up - 0.12f)) + camera.transform.right * (tall * shot.Right);
            camera.transform.position = focus - camera.transform.forward * distance;

            scene.Back = Canvas(camera, distance + size.magnitude, pen => Back(pen, shot, id));
            scene.Front = Canvas(camera, 0.3f, pen => Front(pen, shot, id));
            return scene;
        }

        private static bool Moves(string part) =>
            part.StartsWith("Torso") || part == UnitAnimator.FirstPart + "_Avion" || part == "Cabeza" || part == "Careta" || part == "Mandibula" || part == "Cola" || part.StartsWith("Brazo") || part.StartsWith("Ala_") || part.StartsWith("Bocina") || part.StartsWith("Pata_") || part.StartsWith("Pinza_") || part.StartsWith("Tentaculo");

        /// <summary>"Parte x y z; Parte x y z".</summary>
        internal static Dictionary<string, Vector3> Parse(string pose)
        {
            var turns = new Dictionary<string, Vector3>();
            foreach (var turn in pose.Split(';'))
            {
                var words = turn.Trim().Split(' ');
                turns[words[0]] = new Vector3(Number(words[1]), Number(words[2]), Number(words[3]));
            }
            return turns;
        }

        internal static float Number(string text) => float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
        private static Color Shade(Color color, float amount) => new Color(color.r * amount, color.g * amount, color.b * amount);
        private static Color Tint(Color color, float white) => Color.Lerp(color, Color.white, white);
        private static Color Fade(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);

        // ---------- Fondo y frente ----------

        /// <summary>Formas planas con color por vértice. El alto del cuadro va de -1 a 1 y el ancho, según su proporción.</summary>
        private sealed class Pen
        {
            public readonly List<Vector3> Points = new List<Vector3>();
            public readonly List<Color> Colors = new List<Color>();
            public readonly List<int> Faces = new List<int>();
            public float Wide;

            private int Add(Vector2 at, Color color)
            {
                Points.Add(at);
                Colors.Add(color.linear);
                return Points.Count - 1;
            }

            public void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color ab, Color cd)
            {
                int i = Add(a, ab);
                Add(b, ab);
                Add(c, cd);
                Add(d, cd);
                Faces.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
            }

            public void Line(Vector2 a, Vector2 b, float thick, Color from, Color to)
            {
                var side = Vector2.Perpendicular((b - a).normalized) * (thick / 2);
                Quad(a - side, a + side, b + side, b - side, from, to);
            }

            public void Glow(Vector2 at, float radius, Color color, float power = 1)
            {
                // Dos anillos, para que la luz caiga con suavidad.
                const int sides = 40;
                int center = Add(at, color);
                for (int i = 0; i <= sides; i++)
                {
                    var way = Round(i / (float)sides);
                    Add(at + way * (radius * 0.45f), Fade(color, color.a * 0.42f * power));
                    Add(at + way * radius, Fade(color, 0));
                    if (i == 0) continue;
                    int k = center + 1 + i * 2;
                    Faces.AddRange(new[] { center, k - 2, k, k - 2, k - 1, k + 1, k - 2, k + 1, k });
                }
            }

            public void Ring(Vector2 at, float radius, float thick, Color color, int sides = 48, float turn = 0)
            {
                for (int i = 0; i < sides; i++)
                {
                    Vector2 a = Round(i / (float)sides + turn), b = Round((i + 1) / (float)sides + turn);
                    Quad(at + a * (radius - thick), at + a * radius, at + b * radius, at + b * (radius - thick), color, color);
                }
            }

            public static Vector2 Round(float turn) => new Vector2(Mathf.Cos(turn * Mathf.PI * 2), Mathf.Sin(turn * Mathf.PI * 2));
        }

        /// <summary>Plano que llena el cuadro a esa distancia; va pegado a la cámara.</summary>
        private static Transform Canvas(Camera camera, float depth, Action<Pen> draw)
        {
            var canvas = Shape(draw, camera.aspect);
            canvas.SetParent(camera.transform, false);
            canvas.localPosition = Vector3.forward * depth;
            canvas.localScale = Vector3.one * (depth * Mathf.Tan(camera.fieldOfView * Mathf.Deg2Rad / 2));
            return canvas;
        }

        private static Transform Shape(Action<Pen> draw, float wide)
        {
            var pen = new Pen { Wide = wide };
            draw(pen);
            var mesh = new Mesh();
            mesh.SetVertices(pen.Points);
            mesh.SetColors(pen.Colors);
            mesh.SetTriangles(pen.Faces, 0);
            var shape = new GameObject("Forma", typeof(MeshFilter), typeof(MeshRenderer));
            shape.GetComponent<MeshFilter>().sharedMesh = mesh;
            if (_paint == null) _paint = new Material(Shader.Find("Sprites/Default"));
            shape.GetComponent<Renderer>().sharedMaterial = _paint;
            return shape.transform;
        }

        private static void Back(Pen pen, Shot shot, string id)
        {
            var random = new Random(id.Length * 31 + id[0]);
            float Any(float from, float to) => from + (to - from) * (float)random.NextDouble();
            Color theme = shot.Theme, light = Tint(theme, 0.45f);
            float w = pen.Wide * 1.1f;
            pen.Quad(new Vector2(-w, -1.1f), new Vector2(w, -1.1f), new Vector2(w, 1.1f), new Vector2(-w, 1.1f), Shade(theme, 0.12f), Shade(theme, 0.55f));
            var heart = new Vector2(0.12f, 0.2f);
            pen.Glow(heart, 1.5f, Fade(light, 0.85f));

            // Tajo diagonal detrás del robot: ordena la composición y despega la silueta.
            pen.Line(new Vector2(-w - 0.4f, -0.95f), new Vector2(w + 0.4f, 0.75f), 0.62f, Fade(theme, 0.55f), Fade(light, 0.6f));
            pen.Line(new Vector2(-w - 0.4f, -0.5f), new Vector2(w + 0.4f, 1.2f), 0.05f, Fade(Color.white, 0.1f), Fade(Color.white, 0.75f));

            switch (shot.Motif)
            {
                case Motif.Rays:
                    for (int i = 0; i < 22; i++)
                    {
                        float turn = i / 22f + Any(-0.01f, 0.01f), half = Any(0.004f, 0.014f);
                        var near = heart + Pen.Round(turn) * 0.35f;
                        pen.Quad(near, near, heart + Pen.Round(turn + half) * 3, heart + Pen.Round(turn - half) * 3, Fade(Color.white, 0.5f), Fade(light, 0.12f));
                    }
                    break;
                case Motif.Rings:
                    for (int i = 0; i < 5; i++) pen.Ring(heart, 0.45f + i * 0.27f, i % 2 == 0 ? 0.035f : 0.012f, Fade(Tint(theme, 0.65f), 0.75f - i * 0.13f));
                    break;
                case Motif.Hexagons:
                    for (int x = -5; x <= 5; x++)
                        for (int y = -4; y <= 4; y++)
                        {
                            var at = new Vector2(x * 0.45f, (y + (x & 1) * 0.5f) * 0.52f);
                            pen.Ring(at, 0.27f, 0.022f, Fade(Tint(theme, 0.6f), Any(0.1f, 0.6f)), 6);
                        }
                    break;
                case Motif.Streaks:
                    for (int i = 0; i < 26; i++)
                    {
                        var from = new Vector2(Any(-w - 0.6f, w * 0.6f), Any(-1.2f, 1.1f));
                        pen.Line(from, from + new Vector2(0.9f, 0.5f) * Any(0.4f, 1.3f), Any(0.008f, 0.035f), Fade(light, 0), Fade(Tint(theme, 0.8f), Any(0.3f, 0.9f)));
                    }
                    break;
                case Motif.Web:
                    for (int i = 0; i < 12; i++) pen.Line(heart, heart + Pen.Round(i / 12f + 0.02f) * 3, 0.014f, Fade(Color.white, 0.6f), Fade(light, 0.25f));
                    for (int i = 1; i < 7; i++) pen.Ring(heart, i * 0.27f, 0.014f, Fade(Tint(theme, 0.7f), 0.6f - i * 0.05f), 12, 0.02f);
                    break;
                case Motif.Embers:
                    for (int i = 0; i < 9; i++)
                    {
                        // Lenguas de fuego que suben desde abajo.
                        float x = -w + 2 * w * i / 8f + Any(-0.1f, 0.1f), high = Any(-0.1f, 0.9f), half = Any(0.12f, 0.26f);
                        var tip = new Vector2(x + Any(0.05f, 0.3f), high);
                        pen.Quad(new Vector2(x - half, -1.2f), new Vector2(x + half, -1.2f), tip, tip, Fade(light, 0.75f), Fade(theme, 0));
                    }
                    break;
            }
        }

        private static void Front(Pen pen, Shot shot, string id)
        {
            var random = new Random(id.Length * 17 + id[1]);
            float Any(float from, float to) => from + (to - from) * (float)random.NextDouble();
            float w = pen.Wide * 1.02f;
            for (int i = 0; i < 16; i++)
            {
                var at = new Vector2(Any(-w, w), Any(-0.8f, 0.95f));
                var way = new Vector2(0.6f, 1).normalized * Any(0.02f, 0.09f);
                pen.Line(at, at + way, Any(0.008f, 0.026f), Fade(Tint(shot.Theme, 0.75f), 0.95f), Fade(Tint(shot.Theme, 0.4f), 0.5f));
            }
            // El pie se oscurece: ahí va el nombre.
            pen.Quad(new Vector2(-w, -1.05f), new Vector2(w, -1.05f), new Vector2(w, -0.2f), new Vector2(-w, -0.2f), new Color(0.03f, 0.05f, 0.09f, 1), new Color(0.03f, 0.05f, 0.09f, 0));
        }
    }
}
