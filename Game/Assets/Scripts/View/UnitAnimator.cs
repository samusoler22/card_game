using System.Collections.Generic;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Vida de un modelo hecho por código: respira, se inclina al moverse, gira, retrocede y se materializa.</summary>
    public sealed class UnitAnimator : MonoBehaviour
    {
        private static readonly int Reveal = Shader.PropertyToID("_Reveal"), Flash = Shader.PropertyToID("_Flash"), RevealHeight = Shader.PropertyToID("_RevealHeight");

        private readonly Dictionary<string, (Transform part, Vector3 position, Quaternion rotation)> _parts = new Dictionary<string, (Transform, Vector3, Quaternion)>();
        private readonly List<Transform> _rotors = new List<Transform>(), _wheels = new List<Transform>(), _halos = new List<Transform>();
        private readonly List<string> _legs = new List<string>();
        private Transform _body;
        private Renderer[] _renderers;
        private MaterialPropertyBlock _block;
        private Vector3 _last, _velocity;
        private float _yaw, _recoil, _flash, _reveal, _revealSpeed = 2.2f, _phase, _height;
        private bool _flies, _vanishing;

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
            foreach (var part in body.GetComponentsInChildren<Transform>())
            {
                _parts[part.name] = (part, part.localPosition, part.localRotation);
                if (part.name.StartsWith("Helice")) _rotors.Add(part);
                if (part.name.StartsWith("Rueda")) _wheels.Add(part);
                if (part.name.StartsWith("Aro")) _halos.Add(part);
                if (part.name.StartsWith("Pata")) _legs.Add(part.name);
            }
            Refresh();
        }

        /// <summary>Hay que llamarlo al agregar o quitar partes.</summary>
        public void Refresh()
        {
            _renderers = _body.GetComponentsInChildren<Renderer>();
            Apply();
        }

        public Transform Part(string name) => _parts.TryGetValue(name, out var entry) ? entry.part : null;

        /// <summary>De dónde sale el disparo: del arma si el modelo tiene una.</summary>
        public Vector3 Muzzle => Part("Ancla_Arma") is Transform gun ? gun.position + _body.forward * 0.25f : transform.position + Vector3.up * 0.5f;

        public void Face(Vector3 direction)
        {
            direction.y = 0;
            if (direction.sqrMagnitude > 0.001f) _yaw = Quaternion.LookRotation(direction).eulerAngles.y;
        }

        public void Recoil() => _recoil = 1;
        public void Hit() => _flash = 1;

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
            var speed = (transform.position - _last) / dt;
            _last = transform.position;
            _velocity = Vector3.Lerp(_velocity, Vector3.ClampMagnitude(speed, 4), 1 - Mathf.Exp(-10 * dt));
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, _yaw, 0), 1 - Mathf.Exp(-12 * dt));

            _recoil = Mathf.MoveTowards(_recoil, 0, dt * 4);
            _flash = Mathf.MoveTowards(_flash, 0, dt * 5);
            _reveal = Mathf.MoveTowards(_reveal, _vanishing ? 0 : 1, dt * _revealSpeed);

            // Se inclina hacia donde va, como si patinara.
            var local = transform.InverseTransformDirection(_velocity);
            float time = Time.time + _phase, breath = Mathf.Sin(time * 2.1f), moving = Mathf.Clamp01(_velocity.magnitude / 2);
            _body.localRotation = Quaternion.Euler(local.z * 7f - _recoil * 5, 0, -local.x * 7f);
            _body.localPosition = new Vector3(0, _flies ? Mathf.Sin(time * 2.6f) * 0.035f : 0, -_recoil * 0.05f);

            Turn("Torso", breath * 1.2f + moving * 8, Mathf.Sin(time * 0.7f) * 2.5f, 0);
            Turn("Cabeza", -moving * 8, Mathf.Sin(time * 0.9f + 1) * 7, 0);
            Turn("Brazo_D", breath * 1.5f - _recoil * 14, 0, 0);
            Turn("Brazo_I", breath * -1.5f + moving * 22, 0, 0);
            Turn("Muslo_D", -moving * 16, 0, 0);
            Turn("Muslo_I", moving * 12, 0, 0);
            Turn("Canilla_I", moving * 14, 0, 0);
            Shift("Cadera", new Vector3(0, breath * 0.006f - moving * 0.05f, 0));
            Turn("Grua", 0, Mathf.Sin(time * 0.8f) * 14, 0);
            // Trote: se mueven juntas las patas opuestas (delantera derecha con trasera izquierda).
            foreach (var leg in _legs) Turn(leg, Mathf.Sin(time * 16 + (leg == "Pata_AD" || leg == "Pata_TI" ? 0 : Mathf.PI)) * 26 * moving, 0, 0);
            foreach (var wheel in _wheels) wheel.Rotate(local.z * 600 * dt, 0, 0, Space.Self);
            foreach (var halo in _halos) halo.Rotate(0, 50 * dt, 0, Space.Self);
            foreach (var rotor in _rotors) rotor.Rotate(0, 1400 * dt, 0, Space.Self);
            Apply();
        }

        private void Turn(string name, float x, float y, float z)
        {
            if (_parts.TryGetValue(name, out var entry) && entry.part != null) entry.part.localRotation = entry.rotation * Quaternion.Euler(x, y, z);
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
                renderer.SetPropertyBlock(_block);
            }
        }
    }
}
