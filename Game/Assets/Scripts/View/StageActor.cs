using System.Collections;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Un robot vivo dentro de un recuadro de la interfaz, con su propia cámara.</summary>
    public sealed class StageActor : MonoBehaviour
    {
        /// <summary>Arriba de la cámara del tablero, que mira hacia abajo y así nunca los ve.</summary>
        private static readonly Vector3 Stage = new Vector3(0, 500, 0);
        private const float Apart = 30, FrontYaw = 180;

        public RenderTexture Photo { get; private set; }

        private int _place;
        private Camera _camera;
        private UnitAnimator _animator;
        private Effects _effects;
        private Color _color;
        private bool _heavy, _selected, _defeated;
        private float _spark;
        private float _still, _next, _age;
        /// <summary>Giro que le dio el jugador, y cuánto falta para que el robot vuelva a moverse solo.</summary>
        private float _turn, _turnTo, _held;
        private Coroutine _gesture;

        /// <summary>Devuelve nulo si el modelo no existe.</summary>
        public static StageActor Create(ModelPainter painter, string id, int owner, int place, int width, int height)
        {
            var root = new GameObject("Robot del menú " + id);
            root.transform.position = Stage + Vector3.right * (Apart * place);
            root.transform.rotation = Quaternion.Euler(0, FrontYaw, 0);
            var model = painter.Create(id, root.transform, owner);
            if (model == null) { Destroy(root); return null; }
            var actor = root.AddComponent<StageActor>();
            actor._place = place;
            actor.Setup(painter, model.transform, id, owner, width, height);
            return actor;
        }

        private void Setup(ModelPainter painter, Transform model, string id, int owner, int width, int height)
        {
            _color = Palette.Of(owner);
            _heavy = UnitAnimator.IsHeavy(id);
            // La cámara y los efectos van sueltos: el robot gira y ellos no.
            _camera = Portraits.Shoot(Portraits.BoundsOf(model.gameObject, true), width, height, 0.98f);
            Photo = _camera.targetTexture;
            _effects = new GameObject("Efectos del menú").AddComponent<Effects>();
            _effects.Setup(painter);
            _animator = gameObject.AddComponent<UnitAnimator>();
            _animator.Setup(model, FrontYaw, Portraits.BoundsOf(model.gameObject, true).size.y + 0.1f, UnitAnimator.Hovers(id));
            _animator.Soar = 0.08f;
            _animator.Gait(_heavy, UnitAnimator.Trails(id) ? _effects : null, _effects, _color);
            _effects.Projection(transform.position, _color);
            _next = 1.2f;
        }

        /// <summary>El elegido se luce cada tanto; los demás esperan respirando.</summary>
        public bool Selected
        {
            set
            {
                if (value && !_selected && _age > 0) Perform();
                _selected = value;
            }
        }

        /// <summary>El vencido queda caído y echando chispas.</summary>
        public bool Defeated
        {
            set
            {
                _defeated = value;
                _animator.Slump = value ? 1 : 0;
            }
        }

        /// <summary>Corre o marcha en el lugar y dispara. Si ya lo está haciendo, sigue.</summary>
        public void Perform()
        {
            if (_gesture == null && !_defeated && !Preferences.LessMotion) _gesture = StartCoroutine(Gesture());
        }

        /// <summary>Lo gira el jugador. Mientras tanto se queda quieto, para poder mirarlo bien.</summary>
        public void Turn(float degrees)
        {
            _turnTo += degrees;
            _held = 5;
            if (_gesture == null) return;
            StopCoroutine(_gesture);
            _gesture = null;
            _animator.March = Vector3.zero;
        }

        private void Update()
        {
            _age += Time.deltaTime;
            if (_held > 0)
            {
                _held -= Time.deltaTime;
                _still = 0;
                _next = _age + 3;
                _camera.enabled = true;
                // De a poco: de un salto, el modelo iría por el camino más corto y a veces al revés.
                _turn = Mathf.MoveTowards(_turn, _turnTo, 720 * Time.deltaTime);
                Look(0);
                return;
            }
            if (Preferences.LessMotion)
            {
                if (_gesture != null) StopCoroutine(_gesture);
                _gesture = null;
                _animator.March = Vector3.zero;
                Look(0);
                // Se le da tiempo a volver a su pose y queda como una foto.
                _still += Time.deltaTime;
                _camera.enabled = _still < 1;
                return;
            }
            _still = 0;
            // Con tantos robots a la vez, los que no están elegidos se dibujan un cuadro de cada tres.
            _camera.enabled = _selected || _gesture != null || _age < 0.2f || (Time.frameCount + _place) % 3 == 0;
            if (_gesture != null) return;
            if (_defeated)
            {
                Look(-18);
                _spark -= Time.deltaTime;
                if (_spark > 0) return;
                _spark = Random.Range(0.25f, 0.9f);
                _effects.Burst(transform.position + Vector3.up * Random.Range(0.6f, 1f) + transform.forward * 0.15f, Palette.Scrap, 5, 1.2f, 0.035f);
                return;
            }
            Look(Mathf.Sin(_age * 0.7f) * (_selected ? 14 : 7));
            if (!_selected || _age < _next) return;
            Perform();
        }

        private IEnumerator Gesture()
        {
            _animator.Second = !_animator.Second;
            // De costado se nota mejor el paso.
            Look(_heavy ? 25 : 40);
            yield return new WaitForSeconds(0.2f);
            _animator.March = transform.forward * (_heavy ? 1.6f : 2.4f);
            yield return new WaitForSeconds(_heavy ? 1.7f : 1.1f);
            _animator.March = Vector3.zero;
            Look(12);
            yield return new WaitForSeconds(_heavy ? 0.7f : 0.45f);
            for (int shot = 0; shot < (_heavy ? 1 : 3); shot++)
            {
                _animator.Recoil();
                _effects.Burst(_animator.Muzzle, _color, _heavy ? 16 : 7, _heavy ? 2.4f : 1.5f, 0.05f);
                if (_animator.TwinMuzzle is Vector3 twin) _effects.Burst(twin, _color, 7, 1.5f, 0.05f);
                yield return new WaitForSeconds(0.16f);
            }
            if (_heavy) _effects.Wave(transform.position, _color, 0.6f);
            yield return new WaitForSeconds(0.5f);
            _next = _age + Random.Range(4f, 6f);
            _gesture = null;
        }

        private void Look(float degrees) => _animator.Face(Quaternion.Euler(0, FrontYaw + _turn + degrees, 0) * Vector3.forward);

        private void OnDestroy()
        {
            if (_effects != null) Destroy(_effects.gameObject);
            if (_camera != null)
            {
                _camera.targetTexture = null;
                Destroy(_camera.gameObject);
            }
            if (Photo == null) return;
            Photo.Release();
            Destroy(Photo);
        }
    }
}
