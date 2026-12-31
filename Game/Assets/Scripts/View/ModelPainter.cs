using System;
using System.Collections.Generic;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Crea modelos con los colores de su bando y administra sus materiales.</summary>
    public sealed class ModelPainter : IDisposable
    {
        private readonly Dictionary<(Color, float), Material> _materials = new Dictionary<(Color, float), Material>();
        private readonly Dictionary<(Livery, string), Material> _liveries = new Dictionary<(Livery, string), Material>();
        private readonly ArtSet _art;
        private readonly Liveries _colors;

        /// <summary>Con los colores del jugador, sus robots salen pintados; sin ellos, todo queda original.</summary>
        public ModelPainter(ArtSet art, Liveries colors = null) { _art = art; _colors = colors; }

        /// <summary>Nulo si no es un robot principal, o si es de un rival sin colores propios.</summary>
        public Livery LiveryOf(string id, int owner) => _colors?.Of(id, owner);

        /// <summary>Devuelve nulo si el modelo no existe. Una pieza recibe los colores del robot que la lleva.</summary>
        public GameObject Create(string id, Transform parent, int owner, Livery livery = null, Dictionary<string, Color> scenery = null)
        {
            livery = livery ?? LiveryOf(id, owner);
            var source = _art.Find(id);
            if (source == null) return null;
            var model = UnityEngine.Object.Instantiate(source, parent, false);
            model.name = id;
            foreach (var renderer in model.GetComponentsInChildren<Renderer>())
            {
                var materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    string name = materials[i].name;
                    materials[i] = livery == null ? Paint(scenery != null && scenery.TryGetValue(name, out var own) ? own : Original(name, owner), _art.PaintOf(name)?.Glow ?? 0) : Paint(livery, name);
                }
                renderer.sharedMaterials = materials;
            }
            // Los robots de dos formas se muestran en la primera hasta que alguien los transforme.
            foreach (var part in model.GetComponentsInChildren<Transform>())
                if (part.name.StartsWith(UnitAnimator.SecondPart)) part.gameObject.SetActive(false);
            return model;
        }

        /// <summary>Color de un material sin pintar.</summary>
        public Color Original(string name, int owner) =>
            name == "Equipo" || name == "Luz" ? Palette.Of(owner) : name == "LuzRival" ? Palette.Rival : _art.PaintOf(name)?.Color ?? Color.magenta;

        private Material Paint(Livery livery, string name)
        {
            if (_liveries.TryGetValue((livery, name), out var material)) return material;
            _liveries[(livery, name)] = material = new Material(_art.Shader);
            Tint(material, livery, name);
            return material;
        }

        /// <summary>Cambia los colores de lo que ya está en pantalla, sin rehacer los modelos.</summary>
        public void Repaint(Livery livery)
        {
            foreach (var entry in _liveries) if (entry.Key.Item1 == livery) Tint(entry.Value, livery, entry.Key.Item2);
        }

        private void Tint(Material material, Livery livery, string name)
        {
            var color = livery.Of(name, Original(name, livery.Owner));
            material.color = color;
            material.SetColor("_Emission", color.linear * (_art.PaintOf(name)?.Glow ?? 0));
        }

        public Material Paint(Color color, float glow = 0)
        {
            if (_materials.TryGetValue((color, glow), out var material)) return material;
            material = new Material(_art.Shader) { color = color };
            material.SetColor("_Emission", color.linear * glow);
            _materials[(color, glow)] = material;
            return material;
        }

        public void Dispose()
        {
            foreach (var material in _materials.Values) UnityEngine.Object.Destroy(material);
            foreach (var material in _liveries.Values) UnityEngine.Object.Destroy(material);
            _materials.Clear();
            _liveries.Clear();
        }
    }
}
