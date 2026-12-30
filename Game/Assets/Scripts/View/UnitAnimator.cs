using System.Collections.Generic;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Vida de un modelo hecho por código: respira, se inclina al moverse, gira, retrocede y se materializa.</summary>
    public sealed class UnitAnimator : MonoBehaviour
    {
        /// <summary>Los que marchan con pasos pesados en vez de deslizarse.</summary>
        public static bool IsHeavy(string id) => id == "bastion" || id == "ariete" || id == "forja" || id == "orbita";
        /// <summary>Los que no tocan el piso.</summary>
        public static bool Hovers(string id) => id == "colibri" || id == "nodriza" || id == "avispa" || id == "nautilo" || id == "parca" || id == "pirana";
        /// <summary>Los que dejan una estela al moverse.</summary>
        public static bool Trails(string id) => id == "vanta" || id == "azor" || id == "brasa" || id == "parca";

        public const string FirstPart = "Forma1", SecondPart = "Forma2";
        /// <summary>Un robot con dos cuerpos completos repite partes y anclajes; los del segundo llevan esta terminación.</summary>
        public const string SecondBody = "_F2";
        /// <summary>Terminación de la segunda arma, en los que llevan una de cada lado.</summary>
        public const string Twin = "_I";

        private static readonly int Reveal = Shader.PropertyToID("_Reveal"), Flash = Shader.PropertyToID("_Flash"), RevealHeight = Shader.PropertyToID("_RevealHeight"), RevealBase = Shader.PropertyToID("_RevealBase");

        private readonly Dictionary<string, (Transform part, Vector3 position, Quaternion rotation)> _parts = new Dictionary<string, (Transform, Vector3, Quaternion)>();
        private readonly List<Transform> _rotors = new List<Transform>(), _wheels = new List<Transform>(), _halos = new List<Transform>(), _screws = new List<Transform>(), _reticles = new List<Transform>();
        private readonly List<(Transform part, bool second, Vector3 size)> _forms = new List<(Transform, bool, Vector3)>();
        private readonly List<string> _legs = new List<string>();
        private readonly List<string> _tentacles = new List<string>();
        private Transform _body;
        private Renderer[] _renderers;
        private MaterialPropertyBlock _block;
        private Vector3 _last, _velocity;
        private float _yaw, _recoil, _flash, _reveal, _revealSpeed = 2.2f, _phase, _height;
        private bool _flies, _vanishing, _heavy;
        private Effects _trail, _effects;
        private Color _color;
        private float _stride, _rest, _trailClock, _soles;
        private readonly List<(Transform part, Vector3 size, float age)> _pops = new List<(Transform, Vector3, float)>();

        /// <summary>Forma que muestra un robot de dos formas, o si Eco está cargado; los demás la ignoran.</summary>
        public bool Second;

        /// <summary>Bajo el piso, con solo el lomo y el arma a la vista.</summary>
        public bool Submerged;

        /// <summary>Cuánto se eleva en vuelo.</summary>
        public float Soar = 0.3f;
        private const float DiveDepth = 0.88f;
        private float _form, _sink, _lift;
        private bool _bird, _spider, _tailGun;
        private readonly List<Transform> _horns = new List<Transform>();
        private float _sway, _jaw;
        // La boca se modela abierta: esto es lo que gira para cerrarse.
        private const float JawShut = 25;

        /// <summary>De 0 a 1: vencido, con el cuerpo caído hacia adelante.</summary>
        public float Slump;

        /// <summary>Velocidad fingida, para correr o marchar sin salir del lugar.</summary>
        public Vector3 March;

        public void Setup(Transform body, float yaw, float height, bool flies)
        {
            _body = body;
            _yaw = yaw;
            _height = height;
            _flies = flies;
            _phase = transform.position.x * 1.7f + transform.position.z;
            _last = transform.position;
            _block = new MaterialPropertyBlock();
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            _bird = body.name == "azor";
            foreach (var part in body.GetComponentsInChildren<Transform>(true))
            {
                if (part.name.StartsWith("Turbina")) _screws.Add(part);
                if (part.name.StartsWith("Reticula")) _reticles.Add(part);
                if (part.name.StartsWith("Pata_M")) _spider = true;
                if (part.name.StartsWith(FirstPart) || part.name.StartsWith(SecondPart)) _forms.Add((part, part.name.StartsWith(SecondPart), part.localScale));
                _parts[part.name] = (part, part.localPosition, part.localRotation);
                if (part.name.StartsWith("Helice")) _rotors.Add(part);
                if (part.name.StartsWith("Rueda")) _wheels.Add(part);
                if (part.name.StartsWith("Aro")) _halos.Add(part);
                if (part.name.StartsWith("Pata")) _legs.Add(part.name);
                if (part.name.StartsWith("Bocina")) _horns.Add(part);
                if (part.name.StartsWith("Tentaculo")) _tentacles.Add(part.name);
            }
            _tailGun = Part("Brazo_D") is Transform arm && arm.parent.name == "Cola";
            Refresh();
        }

        /// <summary>Cómo se desplaza: con pasos pesados, o deslizándose y dejando una estela.</summary>
        public void Gait(bool heavy, Effects trail, Effects effects, Color color)
        {
            _heavy = heavy;
            _trail = trail;
            _effects = effects;
            _color = color;
            if (heavy) _soles = LowestFoot();
        }

        /// <summary>Una pieza recién puesta crece hasta su tamaño.</summary>
        public void Pop(Transform part)
        {
            _pops.Add((part, part.localScale, 0));
            part.localScale = Vector3.one * 0.01f;
        }

        /// <summary>Hay que llamarlo al agregar o quitar partes.</summary>
        public void Refresh()
        {
            _renderers = _body.GetComponentsInChildren<Renderer>(true);
            Apply();
        }

        public Transform Part(string name) => _parts.TryGetValue(name, out var entry) ? entry.part : null;

        public List<string> PartsNamed(string prefix)
        {
            var names = new List<string>();
            foreach (var name in _parts.Keys) if (name.StartsWith(prefix)) names.Add(name);
            return names;
        }

        /// <summary>Prefijo del lugar propio que un robot puede tener para una pieza que no calza en el de todas.</summary>
        public const string OwnSpot = "Lugar_";

        /// <summary>De dónde sale el disparo: del arma si el modelo tiene una. En la cola, de la punta, para librar la cabeza también contra un rival pegado.</summary>
        public Vector3 Muzzle
        {
            get
            {
                var other = Second ? Part("Ancla_Arma" + SecondBody) : null;
                var gun = other != null ? other : Part("Ancla_Arma");
                return gun != null ? gun.position + _body.forward * (_tailGun || other != null ? 0.42f : 0.25f) : transform.position + Vector3.up * 0.5f;
            }
        }

        /// <summary>Boca de la segunda arma, en los que llevan dos iguales; nulo en los demás.</summary>
        public Vector3? TwinMuzzle => !Second && Part("Ancla_Arma" + Twin) is Transform gun ? gun.position + _body.forward * 0.25f : (Vector3?)null;

        public void Face(Vector3 direction)
        {
            direction.y = 0;
            if (direction.sqrMagnitude > 0.001f) _yaw = Quaternion.LookRotation(direction).eulerAngles.y;
        }

        public void Recoil() => _recoil = _jaw = 1;
        public void Hit() => _flash = 1;

        /// <summary>Vuelve a materializarse desde cero.</summary>
        public void Rekindle() => _reveal = 0;

        /// <summary>Se deshace en luz.</summary>
        public void Dissolve() => _vanishing = true;

        /// <summary>Se deshace en luz y se borra.</summary>
        public void Vanish()
        {
            Dissolve();
            Destroy(gameObject, 0.6f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0 || _body == null) return;
            var speed = (transform.position - _last) / dt + March;
            _last = transform.position;
            _velocity = Vector3.Lerp(_velocity, Vector3.ClampMagnitude(speed, 4), 1 - Mathf.Exp(-10 * dt));
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, _yaw, 0), 1 - Mathf.Exp(-12 * dt));

            _recoil = Mathf.MoveTowards(_recoil, 0, dt * 4);
            _flash = Mathf.MoveTowards(_flash, 0, dt * 5);
            _reveal = Mathf.MoveTowards(_reveal, _vanishing ? 0 : 1, dt * _revealSpeed);

            // Se inclina hacia donde va, como si patinara.
            var local = transform.InverseTransformDirection(_velocity);
            float time = Time.time + _phase, breath = Mathf.Sin(time * 2.1f), moving = Mathf.Clamp01(_velocity.magnitude / 2);
            // El que cambia de cuerpo entero da una vuelta mientras se transforma.
            _body.localRotation = Quaternion.Euler(local.z * 7f - _recoil * 5, _bird ? Mathf.SmoothStep(0, 360, _form) : 0, -local.x * 7f);
            _sink = Mathf.MoveTowards(_sink, Submerged ? 1 : 0, dt * 1.8f);
            _lift = Mathf.MoveTowards(_lift, _bird && !Second ? 1 : 0, dt * 1.6f);
            float bob = _flies || _bird ? Mathf.Sin(time * 2.6f) * 0.035f * (_flies ? 1 : _lift) : 0;
            _body.localPosition = new Vector3(0, bob + Mathf.SmoothStep(0, Soar, _lift) * (1 - Slump) - Mathf.SmoothStep(0, DiveDepth, _sink), -_recoil * 0.05f);
            Morph(dt);
            Swim(time, moving);

            // El que tiene bocinas abre más la boca al disparar, y vencido la cierra sin pasarse.
            bool loud = _horns.Count > 0;
            Turn("Cabeza", (loud ? -_recoil * 14 : 0) - moving * 8 + Slump * (loud ? 9 : 26), Mathf.Sin(time * 0.9f + 1) * 7 * (1 - Slump), Slump * 8);
            Bite(dt);
            if (_heavy) Stomp(dt, moving, breath);
            else Glide(dt, moving, breath, time);
            Grow(dt);
            Turn("Pilon_D", -_recoil * 9, 0, 0);
            Turn("Pilon_I", -_recoil * 9, 0, 0);
            Turn("Grua", 0, Mathf.Sin(time * 0.8f) * 14, 0);
            // Trote: se mueven juntas las patas opuestas (delantera derecha con trasera izquierda).
            foreach (var leg in _legs) Turn(leg, Mathf.Sin(time * 16 + (leg == "Pata_AD" || leg == (_spider ? "Pata_TD" : "Pata_TI") || leg == "Pata_MI" ? 0 : Mathf.PI)) * (_spider ? 13 : 26) * moving, 0, 0);
            foreach (var wheel in _wheels) wheel.Rotate(local.z * 600 * dt, 0, 0, Space.Self);
            foreach (var horn in _horns) horn.localScale = Vector3.one * (1 + (0.02f * Mathf.Sin(time * 7) + 0.12f * _recoil) * (1 - Slump));
            // La retícula busca despacio y pega un giro rápido al disparar.
            foreach (var reticle in _reticles) reticle.Rotate(0, 0, (22 + 620 * _recoil) * (1 - Slump) * dt, Space.Self);
            foreach (var halo in _halos) halo.Rotate(0, 50 * dt, 0, Space.Self);
            foreach (var rotor in _rotors) rotor.Rotate(0, 1400 * dt, 0, Space.Self);
            Apply();
        }

        /// <summary>Boca articulada: cerrada en reposo, entreabierta si está cargado, y se abre de golpe al disparar. Con un arma comprada adentro no se cierra.</summary>
        private void Bite(float dt)
        {
            var gun = Part("Arma_serie");
            bool full = gun != null && !gun.gameObject.activeInHierarchy;
            _jaw = Mathf.MoveTowards(_jaw, full ? 1 : Slump > 0.5f ? 0.6f : Second ? 0.4f : 0, dt * 1.6f);
            Turn("Mandibula", -JawShut * (1 - Mathf.SmoothStep(0, 1, _jaw)), 0, 0);
        }

        /// <summary>Primero se pliega lo de una forma y después se despliega lo de la otra.</summary>
        private void Morph(float dt)
        {
            float target = Second ? 1 : 0;
            if (_forms.Count == 0 || _form == target) return;
            _form = Mathf.MoveTowards(_form, target, dt * 2.2f);
            // La careta de dos caras da media vuelta y muestra la otra.
            Turn("Careta", 0, Mathf.SmoothStep(0, 180, _form), 0);
            // Un cuerpo se achica mientras crece el otro, bajo un destello, para que nunca desaparezca.
            if (_bird) _flash = Mathf.Max(_flash, Mathf.Sin(_form * Mathf.PI));
            foreach (var (part, second, size) in _forms)
            {
                float open = Mathf.Clamp01(_bird ? (second ? _form : 1 - _form) * 1.7f - 0.35f : second ? _form * 2 - 1 : 1 - _form * 2);
                part.gameObject.SetActive(open > 0.01f);
                part.localScale = size * Mathf.SmoothStep(0, 1, open);
            }
        }

        /// <summary>Alas, cola y hélice: aletean solas y más rápido al moverse.</summary>
        private void Swim(float time, float moving)
        {
            // Las del avión son rígidas: apenas vibran.
            float beat = _bird ? 5 : 3 + moving * 5, flap = Mathf.Sin(time * beat) * (_bird ? 1.5f : 8 + 6 * moving) * (1 - Slump);
            // Las de insecto casi no se mueven quietas, y zumban al avanzar o disparar.
            if (_spider) flap = (Mathf.Sin(time * 2.4f) * 4 + Mathf.Sin(time * 46) * 11 * Mathf.Max(moving, _recoil)) * (1 - Slump);
            Turn("Ala_D", 0, 0, flap - Slump * 40);
            Turn("Ala_I", 0, 0, -flap + Slump * 40);
            _sway = Mathf.Sin(time * (3 + moving * 9)) * (6 + 14 * moving);
            Turn("Cola", 0, _sway, 0);
            // Cada tentáculo ondula a destiempo, y al avanzar quedan todos hacia atrás.
            for (int i = 0; i < _tentacles.Count; i++)
                Turn(_tentacles[i], (Mathf.Sin(time * 2.2f + i * 1.9f) * 7 + moving * 16) * (1 - Slump), Mathf.Sin(time * 1.6f + i * 2.7f) * 10 * (1 - Slump), 0);
            // Las pinzas tantean, y se abren de golpe al disparar.
            float grip = Mathf.Sin(time * 1.3f) * 5 * (1 - Slump) + _recoil * 24;
            Turn("Pinza_D", Slump * 22, grip, 0);
            Turn("Pinza_I", Slump * 22, -grip, 0);
            foreach (var screw in _screws) screw.Rotate(0, 0, (200 + 1200 * moving) * Time.deltaTime, Space.Self);
        }

        /// <summary>Se desliza con las piernas en posición de carrera.</summary>
        private void Glide(float dt, float moving, float breath, float time)
        {
            Turn("Torso", breath * 1.2f + moving * 8 + Slump * 24, Mathf.Sin(time * 0.7f) * 2.5f, 0);
            // Con el arma en la cola, la punta compensa el balanceo para seguir apuntando al frente.
            Turn("Brazo_D", breath * 1.5f - _recoil * 14 + Slump * 22, _tailGun ? -_sway : 0, 0);
            Turn("Brazo_I", breath * -1.5f + moving * 22 + Slump * 30, 0, 0);
            Turn("Muslo_D", -moving * 16, 0, 0);
            Turn("Muslo_I", moving * 12, 0, 0);
            Turn("Canilla_I", moving * 14, 0, 0);
            Shift("Cadera", new Vector3(0, breath * 0.006f - moving * 0.05f, 0));
            _trailClock -= dt;
            if (_trail == null || moving < 0.35f || _trailClock > 0) return;
            _trailClock = 0.02f;
            foreach (float height in _lift > 0.5f ? new[] { 0.9f, 1.15f } : new[] { 0.12f, 0.55f, 1.05f })
                _trail.Emit(transform.position + Vector3.up * height + Random.insideUnitSphere * 0.12f, -_velocity * 0.15f, _color, 0.06f, 0.4f);
        }

        /// <summary>Camina paso a paso; quieto, baja el cuerpo y se ancla.</summary>
        private void Stomp(float dt, float moving, float breath)
        {
            float before = Mathf.Sin(_stride);
            _stride += dt * 11 * moving;
            float swing = Mathf.Sin(_stride);
            // Un pie toca el piso cada vez que las piernas se cruzan.
            if (moving > 0.3f && before * swing < 0) _effects?.Wave(transform.position, _color, 0.45f, 12);
            float rest = _rest;
            _rest = Mathf.MoveTowards(_rest, moving < 0.1f ? 1 : 0, dt * 3.5f);
            if (rest < 1 && _rest >= 1) _effects?.Wave(transform.position, _color, 0.55f, 16);

            float bend = 24 * _rest;
            foreach (var (side, phase) in new[] { ("D", swing), ("I", -swing) })
            {
                float lift = Mathf.Max(0, phase) * 26 * moving;
                Turn("Muslo_" + side, -bend - phase * 24 * moving, 0, 0);
                Turn("Canilla_" + side, bend * 2 + lift, 0, 0);
                Turn("Pie_" + side, -bend, 0, 0);
            }
            // La cadera baja lo justo para que el pie de apoyo toque siempre el piso.
            Shift("Cadera", Vector3.zero);
            Shift("Cadera", new Vector3(0, _soles - LowestFoot(), 0));
            Turn("Torso", breath * 0.8f + moving * 5 + 3 * _rest + Slump * 16, swing * 6 * moving, 0);
            Turn("Brazo_D", breath - _recoil * 14 + swing * 12 * moving, 0, 0);
            Turn("Brazo_I", -breath - swing * 12 * moving, 0, 0);
        }

        private float LowestFoot()
        {
            float lowest = float.MaxValue;
            foreach (var foot in new[] { "Pie_D", "Pie_I" })
                if (_parts.TryGetValue(foot, out var entry) && entry.part != null) lowest = Mathf.Min(lowest, _body.InverseTransformPoint(entry.part.position).y);
            return lowest == float.MaxValue ? 0 : lowest;
        }

        private void Grow(float dt)
        {
            for (int i = _pops.Count - 1; i >= 0; i--)
            {
                var (part, size, age) = _pops[i];
                age += dt / 0.3f;
                if (part == null) { _pops.RemoveAt(i); continue; }
                // Se pasa un poco del tamaño final y vuelve.
                float t = Mathf.Clamp01(age) - 1;
                part.localScale = size * (1 + 2.2f * t * t * t + 1.2f * t * t);
                if (age >= 1) { part.localScale = size; _pops.RemoveAt(i); }
                else _pops[i] = (part, size, age);
            }
        }

        private void Turn(string name, float x, float y, float z)
        {
            if (_parts.TryGetValue(name, out var entry) && entry.part != null) entry.part.localRotation = entry.rotation * Quaternion.Euler(x, y, z);
            if (_bird && _parts.TryGetValue(name + SecondBody, out entry) && entry.part != null) entry.part.localRotation = entry.rotation * Quaternion.Euler(x, y, z);
        }

        private void Shift(string name, Vector3 offset)
        {
            if (_parts.TryGetValue(name, out var entry) && entry.part != null) entry.part.localPosition = entry.position + offset;
        }

        private void Apply()
        {
            foreach (var renderer in _renderers)
            {
                if (renderer == null) continue;
                // Sin efectos en curso no hace falta bloque propio, y Unity agrupa mejor los dibujos.
                if (_reveal >= 1 && _flash <= 0) { renderer.SetPropertyBlock(null); continue; }
                _block.SetFloat(Reveal, _reveal);
                _block.SetFloat(Flash, _flash);
                _block.SetFloat(RevealHeight, _height);
                _block.SetFloat(RevealBase, transform.position.y);
                renderer.SetPropertyBlock(_block);
            }
        }
    }
}
