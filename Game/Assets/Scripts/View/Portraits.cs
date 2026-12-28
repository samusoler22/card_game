using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Fotos de los modelos para la interfaz. Cada una se saca una sola vez, la primera que se pide.</summary>
    public sealed class Portraits : IDisposable
    {
        /// <summary>Lejos del tablero, para que no aparezca nada más en la foto.</summary>
        private static readonly Vector3 Studio = new Vector3(0, -500, 0);

        private readonly Dictionary<(string, int, int, int), RenderTexture> _photos = new Dictionary<(string, int, int, int), RenderTexture>();
        private readonly ModelPainter _painter;

        public Portraits(ArtSet art) { _painter = new ModelPainter(art); }

        /// <summary>Recuadro con la foto del modelo; vacío si no tiene.</summary>
        public VisualElement View(string id, int owner, float width, float height)
        {
            var view = Ui.Box(Palette.Art).Size(width, height);
            view.pickingMode = PickingMode.Ignore;
            var photo = Take(id, owner, Mathf.RoundToInt(width), Mathf.RoundToInt(height));
            if (photo != null) view.style.backgroundImage = Background.FromRenderTexture(photo);
            return view;
        }

        private RenderTexture Take(string id, int owner, int width, int height)
        {
            var key = (id, owner, width, height);
            if (_photos.TryGetValue(key, out var photo) && photo.IsCreated()) return photo;
            if (photo != null) photo.Release();
            var model = _painter.Create(id, null, owner);
            if (model == null) return null;

            // De espaldas al eje, para que la luz de la escena le dé de frente.
            model.transform.SetPositionAndRotation(Studio, Quaternion.Euler(0, 180, 0));
            var bounds = new Bounds();
            foreach (var renderer in model.GetComponentsInChildren<Renderer>())
                if (bounds.size == Vector3.zero) bounds = renderer.bounds; else bounds.Encapsulate(renderer.bounds);

            photo = new RenderTexture(width * 2, height * 2, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4, name = "Retrato " + id };
            var camera = new GameObject("Retratista").AddComponent<Camera>();
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Palette.Art;
            camera.fieldOfView = 24;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 40;
            camera.targetTexture = photo;
            camera.aspect = width / (float)height;
            camera.transform.rotation = Quaternion.LookRotation(new Vector3(0.5f, -0.42f, 1));
            camera.transform.position = bounds.center - camera.transform.forward * Fit(camera, bounds) * 0.86f;
            camera.Render();
            camera.targetTexture = null;
            // Destroy recién actúa al final del cuadro; apagarlos evita que salgan en la foto siguiente.
            camera.gameObject.SetActive(false);
            model.SetActive(false);
            UnityEngine.Object.Destroy(camera.gameObject);
            UnityEngine.Object.Destroy(model);
            _photos[key] = photo;
            return photo;
        }

        /// <summary>Distancia justa para que el modelo entre entero, con un margen que se recorta después: las esquinas de la caja suelen estar vacías.</summary>
        private static float Fit(Camera camera, Bounds bounds)
        {
            float vertical = Mathf.Tan(camera.fieldOfView * Mathf.Deg2Rad / 2) * 0.92f, horizontal = vertical * camera.aspect, distance = 0;
            for (int i = 0; i < 8; i++)
            {
                var corner = Vector3.Scale(bounds.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1));
                var local = Quaternion.Inverse(camera.transform.rotation) * corner;
                distance = Mathf.Max(distance, Mathf.Max(Mathf.Abs(local.x) / horizontal, Mathf.Abs(local.y) / vertical) - local.z);
            }
            return distance;
        }

        public void Dispose()
        {
            foreach (var photo in _photos.Values)
            {
                photo.Release();
                UnityEngine.Object.Destroy(photo);
            }
            _photos.Clear();
            _painter.Dispose();
        }
    }
}
