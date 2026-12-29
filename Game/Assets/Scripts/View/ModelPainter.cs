using System;
using System.Collections.Generic;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Crea modelos con los colores de su bando y administra sus materiales.</summary>
    public sealed class ModelPainter : IDisposable
    {
        private readonly Dictionary<(Color, float), Material> _materials = new Dictionary<(Color, float), Material>();
        private readonly ArtSet _art;

        public ModelPainter(ArtSet art) { _art = art; }

        /// <summary>Devuelve nulo si el modelo no existe.</summary>
        public GameObject Create(string id, Transform parent, int owner)
        {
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
                    var paint = _art.PaintOf(name);
                    var color = name == "Equipo" || name == "Luz" ? Palette.Of(owner) : name == "LuzRival" ? Palette.Rival : paint?.Color ?? Color.magenta;
                    materials[i] = Paint(color, paint?.Glow ?? 0);
                }
                renderer.sharedMaterials = materials;
            }
            // Los robots de dos formas se muestran en la primera hasta que alguien los transforme.
            foreach (var part in model.GetComponentsInChildren<Transform>())
                if (part.name.StartsWith(UnitAnimator.SecondPart)) part.gameObject.SetActive(false);
            return model;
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
            _materials.Clear();
        }
    }
}
