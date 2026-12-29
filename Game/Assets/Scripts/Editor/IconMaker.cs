using System.IO;
using CardGame.View;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace CardGame.EditorTools
{
    /// <summary>Dibuja el ícono de la aplicación con el modelo real: la cabeza de Vanta sobre los colores de los dos bandos.</summary>
    public static class IconMaker
    {
        private const string IconPath = "Assets/Art/Icono.png";
        private const int Size = 1024;

        [MenuItem("CardGame/Dibujar el ícono")]
        public static void Make()
        {
            File.WriteAllBytes(IconPath, Draw(38, 1.62f, new Vector2(-0.125f, 0.07f)));
            AssetDatabase.ImportAsset(IconPath);
            var import = (TextureImporter)AssetImporter.GetAtPath(IconPath);
            import.mipmapEnabled = false;
            import.alphaIsTransparency = true;
            import.textureCompression = TextureImporterCompression.Uncompressed;
            import.SaveAndReimport();
            // El mismo dibujo para todos los tamaños: Unity lo achica.
            var icons = new Texture2D[PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Any).Length];
            for (int i = 0; i < icons.Length; i++) icons[i] = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            PlayerSettings.SetIcons(NamedBuildTarget.Standalone, icons, IconKind.Any);
            AssetDatabase.SaveAssets();
        }

        /// <summary>PNG con el giro del robot, el alto del encuadre en cabezas y su corrimiento.</summary>
        public static byte[] Draw(float yaw, float zoom, Vector2 shift)
        {
            var robot = Photo(yaw, zoom, shift);
            var picture = new Color[Size * Size];
            Color cyan = Palette.Mine, orange = Palette.Rival, ink = Palette.Background;
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    // Placa redondeada con aire alrededor, como los demás íconos de Mac.
                    float plate = Mathf.Clamp01(0.5f - Plate(x + 0.5f - Size / 2f, y + 0.5f - Size / 2f));
                    if (plate <= 0) continue;
                    float cut = (x - Size / 2f) * 0.9f - (y - Size / 2f) * 0.42f - 60, light = y / (float)Size;
                    var color = Color.Lerp(cyan * 0.3f, cyan * 0.8f, light);
                    color = Color.Lerp(color, Color.Lerp(orange * 0.5f, orange, light), Mathf.Clamp01(cut + 0.5f));
                    color = Color.Lerp(color, Color.white, Mathf.Clamp01(13.5f - Mathf.Abs(cut)));
                    // Contorno oscuro: despega la silueta también cuando el ícono es chico.
                    color = Color.Lerp(color, ink, Around(robot, x, y, 24));
                    var top = robot[y * Size + x];
                    color = Color.Lerp(color, new Color(top.r, top.g, top.b), top.a);
                    color.a = plate;
                    picture[y * Size + x] = color;
                }
            var image = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            image.SetPixels(picture);
            var png = image.EncodeToPNG();
            Object.DestroyImmediate(image);
            return png;
        }

        /// <summary>Distancia al borde de la placa; negativa adentro.</summary>
        private static float Plate(float x, float y)
        {
            const float half = 412, round = 186;
            float dx = Mathf.Abs(x) - half + round, dy = Mathf.Abs(y) - half + round;
            return new Vector2(Mathf.Max(dx, 0), Mathf.Max(dy, 0)).magnitude + Mathf.Min(Mathf.Max(dx, dy), 0) - round;
        }

        private static float Around(Color[] robot, int x, int y, float radius)
        {
            float most = robot[y * Size + x].a;
            for (int i = 0; i < 24 && most < 1; i++)
            {
                float turn = i * Mathf.PI / 12, far = i % 2 == 0 ? radius : radius * 0.96f;
                int px = Mathf.RoundToInt(x + Mathf.Cos(turn) * far), py = Mathf.RoundToInt(y + Mathf.Sin(turn) * far);
                if (px >= 0 && py >= 0 && px < Size && py < Size) most = Mathf.Max(most, robot[py * Size + px].a);
            }
            return most;
        }

        /// <summary>El robot solo, sobre fondo transparente. Usa los colores originales, no los que eligió el jugador.</summary>
        private static Color[] Photo(float yaw, float zoom, Vector2 shift)
        {
            var root = new GameObject("Ícono") { hideFlags = HideFlags.HideAndDontSave };
            var photo = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 8 };
            var copy = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            try
            {
                root.transform.position = new Vector3(0, -540, 0);
                var painter = new ModelPainter(AssetDatabase.LoadAssetAtPath<ArtSet>("Assets/Data/Arte.asset"));
                var model = painter.Create("vanta", root.transform, 0);
                model.transform.rotation = Quaternion.Euler(0, 180 + yaw, 0);
                // Solo la cabeza: el cuerpo se empasta en un dibujo tan chico.
                var head = new Bounds();
                foreach (var renderer in model.GetComponentsInChildren<Renderer>())
                {
                    renderer.enabled = false;
                    for (var part = renderer.transform; part != null && !renderer.enabled; part = part.parent) renderer.enabled = part.name == "Cabeza";
                    if (!renderer.enabled) continue;
                    if (head.size == Vector3.zero) head = renderer.bounds; else head.Encapsulate(renderer.bounds);
                }
                var camera = new GameObject("Cámara") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<Camera>();
                camera.transform.SetParent(root.transform);
                camera.enabled = false;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Color.clear;
                camera.fieldOfView = 30;
                camera.nearClipPlane = 0.02f;
                camera.targetTexture = photo;
                camera.transform.rotation = Quaternion.LookRotation(new Vector3(0, 0.14f, 1));
                float tall = head.size.y * zoom;
                camera.transform.position = head.center + camera.transform.right * (tall * shift.x) + camera.transform.up * (tall * shift.y)
                    - camera.transform.forward * (tall / 2 / Mathf.Tan(15 * Mathf.Deg2Rad));
                camera.Render();
                RenderTexture.active = photo;
                copy.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
                RenderTexture.active = null;
                camera.targetTexture = null;
                // Espejado: mira al color del rival y la luz le da en la cara.
                var pixels = copy.GetPixels();
                for (int y = 0; y < Size; y++) System.Array.Reverse(pixels, y * Size, Size);
                return pixels;
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(photo);
                Object.DestroyImmediate(copy);
            }
        }
    }
}
