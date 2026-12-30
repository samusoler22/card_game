using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CardGame.View
{
    /// <summary>La ilustración cobra vida al pasar el mouse: el robot hace su gesto de guerra y vuelve a la pose de la foto.
    /// Dibuja sobre la misma textura que la foto, así la interfaz no cambia nada.</summary>
    public sealed class SplashActor : MonoBehaviour
    {
        /// <summary>Un gesto son poses sumadas a la de la foto. "Avance" corre al robot (derecha, arriba, hacia la cámara) y "Cuerpo" lo inclina.</summary>
        private sealed class Gesture
        {
            /// <summary>"segundo: Parte x y z; Parte x y z", separados por barras. Empieza y termina en la pose de la foto.</summary>
            public string Poses;
            public float Length = 1.5f;
            /// <summary>Momentos de la onda de choque y de los disparos.</summary>
            public float[] Shocks = { }, Shots = { };
            private List<(float time, Dictionary<string, Vector3> pose)> _keys;

            public List<(float time, Dictionary<string, Vector3> pose)> Keys
            {
                get
                {
                    if (_keys != null) return _keys;
                    _keys = new List<(float, Dictionary<string, Vector3>)> { (0, new Dictionary<string, Vector3>()) };
                    foreach (var key in Poses.Split('|'))
                    {
                        var halves = key.Split(':');
                        _keys.Add((Splash.Number(halves[0].Trim()), Splash.Parse(halves[1])));
                    }
                    _keys.Add((Length, new Dictionary<string, Vector3>()));
                    return _keys;
                }
            }
        }

        // Se encoge y después se abre de brazos, con la cabeza en alto.
        private static readonly Gesture Roar = new Gesture
        {
            Shocks = new[] { 0.42f, 0.62f },
            Poses = "0.22: Torso 14 0 0; Cabeza 16 0 0; Brazo_D 12 0 0; Brazo_I 12 0 0; Avance 0 -0.04 -0.03" +
                    "|0.4: Torso -12 0 0; Cabeza -6 0 0; Brazo_D -34 0 34; Brazo_I -40 0 -34; Bocina_D 0 0 -14; Bocina_I 0 0 14; Avance 0 0.03 0.12" +
                    "|1: Torso -10 0 0; Cabeza -3 0 0; Brazo_D -30 0 30; Brazo_I -36 0 -30; Bocina_D 0 0 -10; Bocina_I 0 0 10; Avance 0 0.03 0.12"
        };
        // Apunta y suelta tres tiros.
        private static readonly Gesture Burst = new Gesture
        {
            Shots = new[] { 0.42f, 0.58f, 0.74f },
            Poses = "0.3: Torso 4 16 0; Cabeza -4 -10 0; Brazo_D -34 -8 0; Brazo_I -12 0 0; Avance 0 0 0.05|1: Torso 2 14 0; Cabeza -6 -10 0; Brazo_D -38 -8 0; Brazo_I -12 0 0; Avance 0 0 0.02"
        };
        // Se planta y dispara una sola vez, muy fuerte.
        private static readonly Gesture Cannon = new Gesture
        {
            Shots = new[] { 0.6f }, Shocks = new[] { 0.62f }, Length = 1.6f,
            Poses = "0.45: Torso 10 14 0; Cabeza 6 -8 0; Brazo_D -30 -8 0; Brazo_I -16 0 0; Avance 0 -0.05 0.05|0.58: Torso 10 14 0; Cabeza 6 -8 0; Brazo_D -30 -8 0; Brazo_I -16 0 0; Avance 0 -0.05 0.05" +
                    "|0.7: Torso -12 20 0; Cabeza -8 -12 0; Brazo_D -62 -8 0; Brazo_I 10 0 0; Avance 0.03 0.02 -0.08|1: Torso -4 14 0; Cabeza -8 -8 0; Brazo_D -40 -8 0; Avance 0.01 0 -0.03"
        };
        // Carga el brazo hacia atrás y golpea hacia la cámara.
        private static readonly Gesture Strike = new Gesture
        {
            Shocks = new[] { 0.52f },
            Poses = "0.34: Torso -8 34 0; Cabeza 4 -26 0; Brazo_D -96 0 -16; Brazo_I -26 0 0; Avance -0.02 0.02 -0.05|0.5: Torso 18 -30 0; Cabeza -16 24 0; Brazo_D -18 -20 10; Brazo_I 26 0 0; Avance 0.02 -0.03 0.2" +
                    "|0.95: Torso 14 -26 0; Cabeza -14 20 0; Brazo_D -12 -18 10; Brazo_I 24 0 0; Avance 0.02 -0.02 0.18"
        };
        // Bate las alas, sube y las abre del todo.
        private static readonly Gesture Wings = new Gesture
        {
            Shocks = new[] { 0.8f }, Length = 1.8f,
            Poses = "0.18: Ala_D 0 0 22; Ala_I 0 0 -22; Torso 8 0 0; Cabeza 8 0 0; Avance 0 -0.03 0|0.3: Ala_D 0 0 -24; Ala_I 0 0 24; Avance 0 0.05 0.02|0.42: Ala_D 0 0 22; Ala_I 0 0 -22; Avance 0 0.03 0.02|0.54: Ala_D 0 0 -20; Ala_I 0 0 20; Avance 0 0.04 0.03" +
                    "|0.76: Ala_D 0 0 28; Ala_I 0 0 -28; Torso -8 0 0; Cabeza -4 0 0; Brazo_D -20 0 26; Brazo_I -30 0 -26; Cola 0 16 0; Avance 0 0.02 0.05" +
                    "|1.3: Ala_D 0 0 22; Ala_I 0 0 -22; Torso -6 0 0; Cabeza -2 0 0; Brazo_D -16 0 22; Brazo_I -26 0 -22; Cola 0 -12 0; Avance 0 0.02 0.05"
        };
        // El avión pega un giro completo por detrás mientras el francotirador apunta y tira.
        private static readonly Gesture Flyby = new Gesture
        {
            Shots = new[] { 0.95f }, Length = 1.9f,
            Poses = "0.3: Forma1_Avion -6 0 70; Torso_F2 4 6 0; Cabeza 6 4 0; Brazo_D 6 0 0; Avance 0 -0.03 0.02|0.6: Forma1_Avion -4 0 185; Torso_F2 4 8 0; Cabeza 8 2 0; Brazo_D 10 0 0; Avance 0 -0.03 0.03|0.9: Forma1_Avion 0 0 300; Torso_F2 4 8 0; Cabeza 8 2 0; Brazo_D 10 0 0; Avance 0 -0.03 0.03" +
                    "|1.02: Forma1_Avion 0 0 345; Torso_F2 -8 10 0; Cabeza 2 2 0; Brazo_D -14 0 0; Avance 0.02 0 -0.05|1.4: Forma1_Avion 0 0 360; Torso_F2 0 4 0; Brazo_D 0 0 0; Avance 0 0 0|1.899: Forma1_Avion 0 0 360"
        };
        // Toma impulso y se tira de cabeza hacia la cámara.
        private static readonly Gesture Lunge = new Gesture
        {
            Shocks = new[] { 0.46f }, Length = 1.4f,
            Poses = "0.28: Cuerpo -10 -10 0; Cabeza 10 0 0; Cola 0 -26 0; Ala_D 0 0 20; Ala_I 0 0 -20; Avance 0.06 0.02 -0.15|0.44: Cuerpo 8 2 6; Cabeza -16 0 0; Cola 0 26 0; Ala_D 0 0 -20; Ala_I 0 0 20; Avance -0.03 -0.04 0.17" +
                    "|0.62: Cuerpo 6 0 -4; Cabeza 8 0 0; Cola 0 -20 0; Avance -0.03 -0.04 0.15|0.8: Cuerpo 6 0 4; Cabeza -12 0 0; Cola 0 20 0; Avance -0.03 -0.03 0.14"
        };
        // Abre las pinzas, se tira hacia la cámara y las cierra de golpe.
        private static readonly Gesture Grab = new Gesture
        {
            Shocks = new[] { 0.52f }, Length = 1.6f,
            Poses = "0.32: Cuerpo -12 -8 0; Cabeza 8 0 0; Pinza_D -12 38 0; Pinza_I -12 -38 0; Cola 0 -22 0; Avance 0.04 0.03 -0.14|0.5: Cuerpo 8 0 4; Cabeza -12 0 0; Pinza_D 6 -20 0; Pinza_I 6 20 0; Cola 0 22 0; Avance -0.02 -0.03 0.15" +
                    "|0.75: Cuerpo 6 0 -3; Cabeza -6 0 0; Pinza_D 0 14 0; Pinza_I 0 -14 0; Cola 0 -16 0; Avance -0.02 -0.03 0.13|1.1: Cuerpo 6 0 3; Cabeza -10 0 0; Pinza_D 4 -12 0; Pinza_I 4 12 0; Cola 0 16 0; Avance -0.02 -0.02 0.11"
        };
        // Se encoge, y se levanta amenazante: patas de adelante arriba, alas abiertas y zumbando.
        private static readonly Gesture Threat = new Gesture
        {
            Shocks = new[] { 0.45f }, Length = 1.6f,
            Poses = "0.24: Torso 12 0 0; Cabeza 14 0 0; Ala_D 0 0 -14; Ala_I 0 0 14; Avance 0 -0.04 -0.03|0.44: Torso -10 0 0; Cabeza -6 0 0; Pata_AD -34 0 0; Pata_AI -44 0 0; Brazo_D -26 0 26; Brazo_I -34 0 -30; Ala_D 0 0 16; Ala_I 0 0 -16; Cola -10 0 0; Avance 0 0.03 0.11" +
                    "|0.54: Torso -10 0 0; Pata_AD -36 0 0; Pata_AI -42 0 0; Brazo_D -26 0 26; Brazo_I -34 0 -30; Ala_D 0 0 2; Ala_I 0 0 -2; Avance 0 0.03 0.11|0.64: Torso -10 0 0; Pata_AD -33 0 0; Pata_AI -44 0 0; Brazo_D -26 0 26; Brazo_I -34 0 -30; Ala_D 0 0 18; Ala_I 0 0 -18; Avance 0 0.03 0.11" +
                    "|0.74: Torso -9 0 0; Pata_AD -36 0 0; Pata_AI -42 0 0; Brazo_D -25 0 25; Brazo_I -32 0 -28; Ala_D 0 0 3; Ala_I 0 0 -3; Avance 0 0.03 0.1|1.1: Torso -8 0 0; Pata_AD -30 0 0; Pata_AI -38 0 0; Brazo_D -24 0 24; Brazo_I -30 0 -26; Ala_D 0 0 14; Ala_I 0 0 -14; Avance 0 0.02 0.1"
        };
        // Agacha la cabeza, la careta gira y aparece la otra cara.
        private static readonly Gesture Unmask = new Gesture
        {
            Shocks = new[] { 0.55f }, Length = 1.9f,
            Poses = "0.28: Torso 14 0 0; Cabeza 20 0 0; Brazo_D -14 0 -8; Brazo_I -24 0 8; Avance 0 -0.03 -0.03|0.56: Torso -6 0 0; Cabeza -8 0 0; Careta 0 180 0; Brazo_D -8 0 22; Brazo_I -30 0 -20; Avance 0 0.02 0.1" +
                    "|1.35: Torso -5 0 0; Cabeza -4 6 0; Careta 0 180 0; Brazo_D -6 0 20; Brazo_I -28 0 -18; Avance 0 0.02 0.09|1.6: Torso 6 0 0; Cabeza 10 0 0; Careta 0 60 0"
        };
        // Se para en las patas de atrás y ruge.
        private static readonly Gesture Rear = new Gesture
        {
            Shocks = new[] { 0.5f, 0.7f }, Length = 1.7f,
            Poses = "0.22: Cuerpo 8 0 0; Cabeza 14 0 0; Avance 0 -0.04 0|0.48: Cuerpo -20 0 0; Cabeza -14 0 0; Pata_AD -40 0 0; Pata_AI -18 0 0; Cola 0 24 0; Brazo_D 10 -24 0; Avance 0 0.02 0.05" +
                    "|1.1: Cuerpo -17 0 0; Cabeza -8 8 0; Pata_AD -20 0 0; Pata_AI -38 0 0; Cola 0 -24 0; Brazo_D 10 24 0; Avance 0 0.02 0.05"
        };

        // Cierra la boca, el mazo de la cola golpea la campana y ruge.
        private static readonly Gesture Toll = new Gesture
        {
            Shocks = new[] { 0.46f, 0.66f, 0.86f }, Length = 1.8f,
            Poses = "0.28: Mandibula -25 0 0; Cabeza 12 0 0; Cola 16 0 0; Avance 0 -0.03 -0.03|0.44: Mandibula -20 0 0; Cabeza 8 0 0; Cola -30 0 0; Avance 0 -0.03 0|0.58: Cabeza -12 0 0; Cola 6 0 0; Bocina_D 0 0 -10; Bocina_I 0 0 10; Pata_AD -10 0 0; Avance 0 0.02 0.1" +
                    "|1.3: Cabeza -9 6 0; Bocina_D 0 0 -7; Bocina_I 0 0 7; Pata_AD -8 0 0; Avance 0 0.02 0.09"
        };

        private static readonly Dictionary<string, Gesture> Gestures = new Dictionary<string, Gesture>
        {
            ["vanta"] = Strike, ["bastion"] = Cannon, ["aguja"] = Cannon, ["ariete"] = Strike, ["colmena"] = Roar, ["forja"] = Strike, ["jano"] = Unmask, ["azor"] = Flyby,
            ["nautilo"] = Grab, ["parca"] = Strike, ["pirana"] = Lunge, ["brasa"] = Wings, ["nemea"] = Rear, ["tejedora"] = Threat, ["orbita"] = Burst, ["eco"] = Toll
        };

        private const float Wait = 0.09f, Again = 3.2f;
        private static readonly int Tint = Shader.PropertyToID("_Color"), Flash = Shader.PropertyToID("_Flash");

        private Splash.Scene _scene;
        private Gesture _gesture;
        private Renderer[] _skin;
        private MaterialPropertyBlock _block;
        private Vector3 _home, _lens, _front, _back;
        private Quaternion _stand, _aim;
        private float _time, _weight, _shake, _glow, _spin;
        private bool _held, _once;
        private readonly List<(Transform shape, float age, float life, float from, float to)> _bursts = new List<(Transform, float, float, float, float)>();

        public static SplashActor Begin(Splash.Scene scene, string id)
        {
            var actor = scene.Root.AddComponent<SplashActor>();
            actor._scene = scene;
            actor._gesture = Gestures.TryGetValue(id, out var gesture) ? gesture : Roar;
            actor._skin = scene.Model.GetComponentsInChildren<Renderer>(true);
            actor._block = new MaterialPropertyBlock();
            actor._home = scene.Model.position;
            actor._stand = scene.Model.rotation;
            actor._lens = scene.Camera.transform.position;
            actor._aim = scene.Camera.transform.rotation;
            actor._front = scene.Front.localPosition;
            actor._back = scene.Back.localScale;
            actor._time = -Wait;
            scene.Camera.enabled = true;
            return actor;
        }

        /// <summary>Con el mouse encima sigue moviéndose; al salir vuelve a la pose de la foto y se apaga solo.</summary>
        public bool Held { set => _held = value; }

        /// <summary>Hace el gesto una sola vez, como al elegirlo.</summary>
        public void Once() => _once = true;

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), before = _time;
            _time += dt;
            _spin = Mathf.Repeat(_spin + dt * 260, 360);
            if (_time > _gesture.Length) _once = false;
            _weight = Mathf.MoveTowards(_weight, _held || _once ? 1 : 0, dt * 4);
            if (!_held && !_once && _weight <= 0) { Close(); return; }
            if (_held && _time > _gesture.Length + Again) { _time = 0; before = -1; }

            foreach (float at in _gesture.Shocks)
                if (before < at && _time >= at) { _shake = 1; _glow = 0.12f; Grow(_scene.Shock(_scene.Chest, 0.05f), 0.55f, 0.15f, 1.9f); }
            foreach (float at in _gesture.Shots)
                if (before < at && _time >= at) { _shake = Mathf.Max(_shake, 0.55f); Grow(_scene.Flash(), 0.16f, 0.5f, 1.2f); }
            Pose();
            Fade(dt);
        }

        private void Pose()
        {
            var keys = _gesture.Keys;
            int next = 1;
            while (next < keys.Count - 1 && _time > keys[next].time) next++;
            float span = keys[next].time - keys[next - 1].time, part = Mathf.SmoothStep(0, 1, (_time - keys[next - 1].time) / span);
            Vector3 At(string name)
            {
                keys[next - 1].pose.TryGetValue(name, out var from);
                keys[next].pose.TryGetValue(name, out var to);
                return Vector3.Lerp(from, to, part) * _weight;
            }

            // Entre gesto y gesto respira, para que nunca quede congelado.
            float time = Time.unscaledTime, breath = Mathf.Sin(time * 2.4f) * _weight;
            foreach (var (name, rest) in _scene.Rest)
            {
                var turn = At(name);
                if (name == "Torso") turn += new Vector3(breath * 1.6f, Mathf.Sin(time * 1.1f) * 2 * _weight, 0);
                else if (name == "Cabeza") turn += new Vector3(-breath * 2, Mathf.Sin(time * 0.9f) * 5 * _weight, 0);
                else if (name.StartsWith("Brazo")) turn += new Vector3(breath * 2.5f, 0, 0);
                else if (name.StartsWith("Ala_")) turn += new Vector3(0, 0, breath * (name.StartsWith("Ala_D") ? 4 : -4));
                else if (name.StartsWith("Tentaculo")) turn += new Vector3(Mathf.Sin(time * 2.6f + name.GetHashCode() % 7) * 9, Mathf.Sin(time * 1.9f + name.GetHashCode() % 5) * 12, 0) * _weight;
                else if (name == "Cola") turn += new Vector3(0, breath * 7, 0);
                _scene.Parts[name].localRotation = rest * Quaternion.Euler(turn);
            }
            // Con menos peso la vuelta se achica, así al apagarse terminan como en la foto.
            foreach (var (spinner, rest) in _scene.Spinners)
            {
                // La retícula se repite cada media vuelta: gira a la mitad sin que se note el corte.
                float turned = _spin * _weight;
                spinner.localRotation = rest * (spinner.name.StartsWith("Reticula") ? Quaternion.Euler(0, 0, turned / 2) : spinner.name.StartsWith("Turbina") ? Quaternion.Euler(0, 0, turned) : Quaternion.Euler(0, turned, 0));
            }

            var lens = _scene.Camera.transform;
            var move = At("Avance") * _scene.Size;
            _scene.Model.position = _home + _aim * new Vector3(move.x, move.y, -move.z);
            _scene.Model.rotation = _stand * Quaternion.Euler(At("Cuerpo"));
            var jolt = Random.insideUnitCircle * (_shake * _shake * 0.025f * _scene.Size);
            lens.position = _lens + _aim * new Vector3(jolt.x, jolt.y, 0);
            lens.rotation = _aim * Quaternion.Euler(0, 0, jolt.x * 30);
            _scene.Back.localScale = _back * (1 + 0.05f * _weight + 0.02f * breath);
            _scene.Front.localPosition = _front + new Vector3(0, Mathf.Sin(time * 1.3f) * 0.006f, 0) * _weight;
        }

        private void Fade(float dt)
        {
            _shake = Mathf.MoveTowards(_shake, 0, dt * 2.6f);
            _glow = Mathf.MoveTowards(_glow, 0, dt * 0.5f);
            foreach (var skin in _skin)
            {
                if (skin == null) continue;
                if (_glow <= 0) { skin.SetPropertyBlock(null); continue; }
                _block.Clear();
                _block.SetFloat(Flash, _glow);
                skin.SetPropertyBlock(_block);
            }
            for (int i = _bursts.Count - 1; i >= 0; i--)
            {
                var (shape, age, life, from, to) = _bursts[i];
                age += dt / life;
                if (age >= 1) { _scene.Remove(shape); _bursts.RemoveAt(i); continue; }
                Show(shape, age, from, to);
                _bursts[i] = (shape, age, life, from, to);
            }
        }

        private void Grow(Transform shape, float life, float from, float to)
        {
            _bursts.Add((shape, 0, life, from, to));
            Show(shape, 0, from, to);
        }

        private void Show(Transform shape, float age, float from, float to)
        {
            shape.localScale = Vector3.one * (_scene.Size * Mathf.Lerp(from, to, 1 - (1 - age) * (1 - age)));
            _block.Clear();
            _block.SetColor(Tint, new Color(1, 1, 1, 1 - age));
            shape.GetComponent<Renderer>().SetPropertyBlock(_block);
        }

        /// <summary>Deja la ilustración exactamente como estaba y desarma todo.</summary>
        public void Close()
        {
            if (_scene == null) return;
            foreach (var (shape, _, _, _, _) in _bursts) _scene.Remove(shape);
            _bursts.Clear();
            _weight = _shake = _glow = 0;
            Pose();
            Fade(0);
            var scene = _scene;
            _scene = null;
            scene.Finish();
        }
    }
}
