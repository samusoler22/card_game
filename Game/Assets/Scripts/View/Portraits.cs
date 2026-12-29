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
        private readonly Dictionary<string, StageActor> _actors = new Dictionary<string, StageActor>();
        private readonly ModelPainter _painter;
        private readonly ArtSet _art;

        public Portraits(ArtSet art, Liveries colors = null) { _art = art; _painter = new ModelPainter(art, colors); }

        /// <summary>Color que trae el modelo para el primario, el secundario o el terciario.</summary>
        public Color Original(int channel) => _painter.Original(channel == Livery.Primary ? "Cuerpo" : channel == Livery.Secondary ? "Metal" : "Equipo", 0);

        /// <summary>Aplica un cambio de colores a los robots en vivo y descarta sus fotos viejas.</summary>
        public void Repaint(Livery livery)
        {
            _painter.Repaint(livery);
            foreach (var key in new List<(string id, int owner, int, int)>(_photos.Keys))
            {
                if (_painter.LiveryOf(key.id, key.owner) != livery) continue;
                _photos[key].Release();
                UnityEngine.Object.Destroy(_photos[key]);
                _photos.Remove(key);
            }
        }

        /// <summary>Ilustración fija de una carta; nulo si no tiene.</summary>
        public Texture2D CardOf(string id) => _art.CardOf(id);

        /// <summary>Recuadro con la foto del modelo; vacío si no tiene.</summary>
        public VisualElement View(string id, int owner, float width, float height)
        {
            var view = Ui.Box(Palette.Art).Size(width, height);
            view.pickingMode = PickingMode.Ignore;
            var photo = Take(id, owner, Mathf.RoundToInt(width), Mathf.RoundToInt(height));
            if (photo != null) view.style.backgroundImage = Background.FromRenderTexture(photo);
            return view;
        }

        /// <summary>Recuadro con el robot en vivo. Con el mismo lugar devuelve el mismo robot, así no arranca de nuevo al redibujar.</summary>
        public VisualElement Live(string place, string id, int owner, bool selected, float width, float height, bool defeated = false)
        {
            if (!_actors.TryGetValue(place, out var actor))
            {
                actor = StageActor.Create(_painter, id, owner, _actors.Count, Mathf.RoundToInt(width), Mathf.RoundToInt(height));
                if (actor == null) return View(id, owner, width, height);
                _actors[place] = actor;
            }
            actor.Selected = selected;
            actor.Defeated = defeated;
            var view = Ui.Box(Palette.Art).Size(width, height);
            view.pickingMode = PickingMode.Ignore;
            view.style.backgroundImage = Background.FromRenderTexture(actor.Photo);
            return view;
        }

        /// <summary>El robot de ese lugar se luce; no hace nada si no hay.</summary>
        public void Perform(string place)
        {
            if (_actors.TryGetValue(place, out var actor)) actor.Perform();
        }

        /// <summary>Gira el robot de ese lugar; no hace nada si no hay.</summary>
        public void Turn(string place, float degrees)
        {
            if (_actors.TryGetValue(place, out var actor)) actor.Turn(degrees);
        }

        /// <summary>Al salir del menú se apagan los robots en vivo, para no gastar en lo que no se ve.</summary>
        public void CloseStage()
        {
            foreach (var actor in _actors.Values) if (actor != null) UnityEngine.Object.Destroy(actor.gameObject);
            _actors.Clear();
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
            var camera = Shoot(BoundsOf(model), width, height, 0.86f);
            photo = camera.targetTexture;
            photo.name = "Retrato " + id;
            camera.enabled = false;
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

        internal static Bounds BoundsOf(GameObject model)
        {
            var bounds = new Bounds();
            foreach (var renderer in model.GetComponentsInChildren<Renderer>())
                if (bounds.size == Vector3.zero) bounds = renderer.bounds; else bounds.Encapsulate(renderer.bounds);
            return bounds;
        }

        /// <summary>Cámara que encuadra esa caja y dibuja en una textura propia. Con más margen entra también el movimiento.</summary>
        internal static Camera Shoot(Bounds bounds, int width, int height, float margin)
        {
            var camera = new GameObject("Retratista").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Palette.Art;
            camera.fieldOfView = 24;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 15;
            camera.targetTexture = new RenderTexture(width * 2, height * 2, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            camera.aspect = width / (float)height;
            camera.transform.rotation = Quaternion.LookRotation(new Vector3(0.5f, -0.42f, 1));
            camera.transform.position = bounds.center - camera.transform.forward * (Fit(camera, bounds) * margin);
            return camera;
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
            CloseStage();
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
