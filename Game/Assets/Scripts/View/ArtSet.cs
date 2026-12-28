using System;
using System.Collections.Generic;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Modelos y colores del juego, editables desde el Inspector.</summary>
    public sealed class ArtSet : ScriptableObject
    {
        [Serializable]
        public sealed class Paint
        {
            public string Name;
            public Color Color = Color.white;
            /// <summary>Cuánto brilla. 0 es pintura común.</summary>
            public float Glow;
        }

        public Shader Shader;
        /// <summary>El nombre de cada modelo es el identificador de su robot, tropa o pieza.</summary>
        public List<GameObject> Models = new List<GameObject>();
        /// <summary>Un color por material de Blender. Equipo y Luz usan el color del bando.</summary>
        public List<Paint> Paints = new List<Paint>();

        public GameObject Find(string id) => Models.Find(model => model != null && model.name == id);
        public Paint PaintOf(string material) => Paints.Find(paint => paint.Name == material);
    }
}
