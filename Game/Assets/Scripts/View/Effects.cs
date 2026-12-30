using System.Collections;
using System.Collections.Generic;
using CardGame.Core;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Chispas, ondas y proyectiles hechos con cubitos de luz, como el resto del holograma.</summary>
    public sealed class Effects : MonoBehaviour
    {
        private const int Limit = 500;

        private sealed class Spark
        {
            public Transform Body;
            public Renderer Renderer;
            public Vector3 Velocity, Size;
            public float Gravity, Age, Life;
        }

        private readonly List<Spark> _live = new List<Spark>();
        private readonly Stack<Spark> _free = new Stack<Spark>();
        private ModelPainter _painter;
        private Mesh _cube;

        public void Setup(ModelPainter painter)
        {
            _painter = painter;
            _cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        }

        // ---------- Piezas básicas ----------

        public void Emit(Vector3 at, Vector3 velocity, Color color, float size, float life, float gravity = 0) => Emit(at, velocity, color, Vector3.one * size, life, gravity);

        private void Emit(Vector3 at, Vector3 velocity, Color color, Vector3 size, float life, float gravity)
        {
            if (_live.Count >= Limit) return;
            Spark spark;
            if (_free.Count > 0) spark = _free.Pop();
            else
            {
                var body = new GameObject("Chispa", typeof(MeshFilter), typeof(MeshRenderer));
                body.transform.SetParent(transform, false);
                body.GetComponent<MeshFilter>().sharedMesh = _cube;
                spark = new Spark { Body = body.transform, Renderer = body.GetComponent<Renderer>() };
                spark.Renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            // El naranja con mucho brillo se vuelve amarillo y se confunde con la chatarra.
            spark.Renderer.sharedMaterial = _painter.Paint(color, color == Palette.Rival ? 0.7f : 3);
            spark.Body.gameObject.SetActive(true);
            spark.Body.position = at;
            spark.Body.localScale = spark.Size = size;
            spark.Body.rotation = velocity.sqrMagnitude > 0.001f ? Quaternion.LookRotation(velocity) : Quaternion.identity;
            spark.Velocity = velocity;
            spark.Gravity = gravity;
            spark.Age = 0;
            spark.Life = life;
            _live.Add(spark);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            for (int i = _live.Count - 1; i >= 0; i--)
            {
                var spark = _live[i];
                spark.Age += dt;
                if (spark.Age >= spark.Life)
                {
                    spark.Body.gameObject.SetActive(false);
                    _free.Push(spark);
                    _live[i] = _live[_live.Count - 1];
                    _live.RemoveAt(_live.Count - 1);
                    continue;
                }
                spark.Velocity += Vector3.down * (spark.Gravity * dt);
                spark.Body.position += spark.Velocity * dt;
                float left = 1 - spark.Age / spark.Life;
                spark.Body.localScale = spark.Size * left;
            }
        }

        // ---------- Efectos ----------

        /// <summary>Estallido hacia todos lados.</summary>
        public void Burst(Vector3 at, Color color, int count, float speed, float size = 0.07f)
        {
            for (int i = 0; i < count; i++)
            {
                var direction = Random.onUnitSphere;
                direction.y = Mathf.Abs(direction.y) * 1.2f;
                Emit(at, direction * (speed * Random.Range(0.4f, 1f)), color, new Vector3(size * 0.5f, size * 0.5f, size * Random.Range(1f, 2.4f)), Random.Range(0.25f, 0.55f), 6);
            }
        }

        /// <summary>Onda que se abre a ras del piso.</summary>
        public void Wave(Vector3 at, Color color, float radius, int count = 20)
        {
            for (int i = 0; i < count; i++)
            {
                var direction = Quaternion.Euler(0, 360f * i / count, 0) * Vector3.forward;
                Emit(at + Vector3.up * 0.06f + direction * 0.12f, direction * (radius / 0.35f), color, new Vector3(0.05f, 0.03f, 0.14f), 0.35f, 0);
            }
        }

        /// <summary>Anillo que recorre a la unidad: sube si la ayuda y baja si la perjudica.</summary>
        public void Aura(Vector3 at, Color color, float height, bool rising)
        {
            for (int ring = 0; ring < 2; ring++)
                for (int i = 0; i < 14; i++)
                {
                    var side = Quaternion.Euler(0, 360f * i / 14 + ring * 13, 0) * Vector3.forward * 0.46f;
                    float start = rising ? 0.05f + ring * 0.18f : height - ring * 0.18f;
                    Emit(at + side + Vector3.up * start, Vector3.up * ((rising ? height : -height) / 0.55f), color, new Vector3(0.045f, 0.045f, 0.12f), 0.55f, 0);
                }
        }

        /// <summary>Haz con el que la mesa proyecta algo nuevo.</summary>
        public void Projection(Vector3 at, Color color)
        {
            Wave(at, color, 0.6f);
            for (int i = 0; i < 26; i++)
            {
                var side = Quaternion.Euler(0, Random.Range(0, 360f), 0) * Vector3.forward * Random.Range(0.1f, 0.42f);
                Emit(at + side, Vector3.up * Random.Range(1f, 3.2f), color, new Vector3(0.025f, 0.025f, 0.22f), Random.Range(0.3f, 0.6f), 0);
            }
        }

        public void Explosion(Vector3 at, Color color, float force)
        {
            Burst(at, color, Mathf.RoundToInt(26 * force), 3.4f * force, 0.09f);
            Burst(at, Palette.Scrap, Mathf.RoundToInt(12 * force), 2.2f * force, 0.06f);
            at.y = 0;
            Wave(at, color, 0.9f * force, 26);
        }

        /// <summary>Lleva el disparo hasta su destino. Cada tipo de ataque viaja distinto.</summary>
        public IEnumerator Shoot(Vector3 from, Vector3 to, AttackDef attack, float seconds)
        {
            var color = attack.Type == DamageType.Ballistic ? Palette.Tracer : Palette.Energy;
            Burst(from, color, 6, 1.4f, 0.05f);
            if (attack.Aim == Aim.Line) { yield return Ray(from, to, color, seconds); }
            else
            {
                bool lob = attack.Aim == Aim.Cross || attack.IgnoresObstacles, swarm = attack.Type == DamageType.Energy && !lob;
                int shots = lob ? 1 : swarm ? 5 : 3;
                float flight = seconds * (lob ? 1 : 0.7f), gap = shots > 1 ? (seconds - flight) / (shots - 1) : 0;
                var side = Vector3.Cross(Vector3.up, (to - from).normalized);
                var last = new Vector3[shots];
                for (int i = 0; i < shots; i++) last[i] = from;
                for (float time = 0; time < seconds; time += Time.deltaTime)
                {
                    for (int i = 0; i < shots; i++)
                    {
                        float t = (time - gap * i) / flight;
                        if (t <= 0 || t > 1) continue;
                        float arc = Mathf.Sin(t * Mathf.PI);
                        var point = Vector3.Lerp(from, to, t) + (lob ? Vector3.up * (arc * 1.7f) : swarm ? side * (arc * (i - 2) * 0.22f) + Vector3.up * (arc * (i % 2) * 0.3f) : side * ((i - 1) * 0.06f));
                        var step = point - last[i];
                        // Trazo entre un cuadro y el siguiente: así la estela no depende de la velocidad del equipo.
                        if (step.sqrMagnitude > 0) Trace(last[i], point, color, lob ? 0.12f : swarm ? 0.07f : 0.05f, lob || swarm ? 0.16f : 0.07f);
                        last[i] = point;
                    }
                    yield return null;
                }
            }
            Burst(to, color, 12, 2.2f, 0.06f);
        }

        private void Trace(Vector3 from, Vector3 to, Color color, float width, float life)
        {
            var step = to - from;
            Emit((from + to) / 2, step.normalized * 0.01f, color, new Vector3(width, width, Mathf.Max(width, step.magnitude * 1.3f)), life, 0);
        }

        private IEnumerator Ray(Vector3 from, Vector3 to, Color color, float seconds)
        {
            var path = to - from;
            // Carga breve en la boca del arma y después la descarga entera de una vez.
            for (float time = 0; time < seconds * 0.45f; time += Time.deltaTime)
            {
                var offset = Random.onUnitSphere * 0.35f;
                Emit(from + offset, -offset / 0.14f, color, 0.045f, 0.14f);
                yield return null;
            }
            Emit(from + path / 2, path.normalized * 0.01f, color, new Vector3(0.16f, 0.16f, path.magnitude), Mathf.Max(0.12f, seconds * 0.8f), 0);
            for (float d = 0.2f; d < path.magnitude; d += 0.22f) Emit(from + path.normalized * d, Random.onUnitSphere * 0.7f, color, 0.045f, 0.35f);
        }
    }
}
