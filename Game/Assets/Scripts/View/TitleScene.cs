using System.Collections;
using CardGame.Core;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>
    /// Duelo que se ve detrás del menú principal: Vanta y Bastión pelean sin parar en la arena del juego.
    /// Es una coreografía, no una partida. Con menos movimiento quedan frente a frente, quietos.
    /// </summary>
    public sealed class TitleScene : MonoBehaviour
    {
        private static readonly Vector3 VantaHome = new Vector3(-0.3f, 0, -2.1f), BastionHome = new Vector3(2.45f, 0, -2.1f);
        private static readonly AttackDef
            Swarm = new AttackDef { Damage = 4, Type = DamageType.Energy, Aim = Aim.Guided, Range = 4 },
            Burst = new AttackDef { Damage = 3, Type = DamageType.Ballistic, Aim = Aim.Guided, Range = 3 },
            Rail = new AttackDef { Damage = 5, Type = DamageType.Energy, Aim = Aim.Line, Range = 5 },
            Mortar = new AttackDef { Damage = 4, Type = DamageType.Ballistic, Aim = Aim.Cross, Range = 4 };

        // Todos los encuadres dejan la acción a la derecha: a la izquierda va el menú.
        private static readonly Pose Wide = Look(new Vector3(-0.45f, 1.35f, -7.4f), new Vector3(-0.15f, 0.85f, -2)),
            Behind = Look(new Vector3(-2.7f, 1.5f, -4.9f), new Vector3(-0.3f, 0.75f, -1.9f)),
            Low = Look(new Vector3(0.3f, 0.45f, -7.5f), new Vector3(-0.1f, 1, -2)),
            High = Look(new Vector3(-1.1f, 3.6f, -7.2f), new Vector3(-0.25f, 0.35f, -1.8f));

        private Camera _camera;
        private Pose _home, _from, _to, _now;
        private float _travel = 1, _seconds = 1, _shake;
        private BoardView _board;
        private UnitView _vanta, _bastion;
        private AttackDef _vantaAttack = Swarm;
        private Catalog _catalog;
        private int _nextId = 10;

        public static TitleScene Create(Catalog catalog, ArtSet art, Camera camera, Liveries colors)
        {
            var scene = new GameObject("Portada").AddComponent<TitleScene>();
            scene._catalog = catalog;
            scene._camera = camera;
            scene._home = new Pose(camera.transform.position, camera.transform.rotation);
            scene._from = scene._to = scene._now = Wide;
            scene._board = new GameObject("Tablero").AddComponent<BoardView>();
            scene._board.transform.SetParent(scene.transform);
            scene._board.Build(Board.Default(), art, colors);
            scene.Backdrop();
            scene._vanta = scene.Fighter(1, 0, "vanta", VantaHome, "enjambre_plasma", "propulsores");
            scene._bastion = scene.Fighter(2, 1, "bastion", BastionHome, "canon_riel", "orugas");
            scene.FaceOff();
            scene.StartCoroutine(scene.Fight());
            return scene;
        }

        /// <summary>Se cierra ya mismo: la partida que sigue necesita la cámara en su lugar.</summary>
        public void Close()
        {
            StopAllCoroutines();
            enabled = false;
            _camera.transform.SetPositionAndRotation(_home.position, _home.rotation);
            Destroy(gameObject);
        }

        private static Pose Look(Vector3 from, Vector3 to) => new Pose(from, Quaternion.LookRotation(to - from));

        private UnitView Fighter(int id, int owner, string main, Vector3 at, string weapon, string legs)
        {
            var view = _board.Add(new Unit { Id = id, Owner = owner, Main = _catalog.Mains[main], Hp = 1, MaxHp = 1 });
            view.Root.position = at;
            _board.Wear(view, Slot.Weapon, weapon);
            _board.Wear(view, Slot.Legs, legs);
            return view;
        }

        private void FaceOff()
        {
            _vanta.Animator.Face(_bastion.Root.position - _vanta.Root.position);
            _bastion.Animator.Face(_vanta.Root.position - _bastion.Root.position);
        }

        /// <summary>Torres lejanas con luces, para que atrás no haya solo oscuridad.</summary>
        private void Backdrop()
        {
            var random = new System.Random(4);
            for (int i = 0; i < 34; i++)
            {
                float x = -13 + i * 0.85f, height = 1.5f + (float)random.NextDouble() * 5, depth = 7 + (float)random.NextDouble() * 6, width = 0.5f + (float)random.NextDouble() * 0.6f;
                _board.Prop(new Vector3(x, height / 2 - 1.5f, depth), new Vector3(width, height, 0.6f), Palette.Panel);
                var color = i % 5 == 0 ? Palette.Rival : Palette.Mine;
                _board.Prop(new Vector3(x - width * 0.3f, height / 2 - 1.5f, depth - 0.32f), new Vector3(0.035f, height * 0.8f, 0.02f), color * 0.55f, 0.6f);
                if (i % 3 == 0) _board.Prop(new Vector3(x, height - 1.52f, depth - 0.32f), new Vector3(width, 0.05f, 0.02f), color * 0.7f, 0.8f);
            }
        }

        // ---------- Coreografía ----------

        private IEnumerator Fight()
        {
            yield return new WaitForSeconds(0.8f);
            for (int round = 0; ; round++)
            {
                while (Preferences.LessMotion) { Cut(Wide, 0); yield return null; }
                yield return Skirmish();
                yield return Beam();
                yield return Drones();
                yield return Clash();
                // Cada vuelta cambian de arma, como en una partida.
                bool mortar = round % 2 == 0;
                yield return Swap(_vanta, mortar ? "mortero_nova" : "enjambre_plasma");
                _vantaAttack = mortar ? Mortar : Swarm;
            }
        }

        /// <summary>Vanta esquiva y responde.</summary>
        private IEnumerator Skirmish()
        {
            Cut(Wide, 1.6f);
            StartCoroutine(Shoot(_bastion, _vanta.Root.position, Burst, 0.5f, false));
            yield return new WaitForSeconds(0.15f);
            yield return Dash(_vanta, new Vector3(0.25f, 0, -2.95f), 0.4f);
            yield return Shoot(_vanta, _bastion.Root.position, _vantaAttack, 0.55f, true);
            yield return new WaitForSeconds(0.25f);
            StartCoroutine(Shoot(_bastion, _vanta.Root.position, Burst, 0.5f, false));
            yield return new WaitForSeconds(0.12f);
            yield return Dash(_vanta, new Vector3(-0.4f, 0, -1.95f), 0.45f);
            _board.Effects.Aura(_bastion.Root.position, Palette.Rival, _bastion.Height, true);
            yield return new WaitForSeconds(0.35f);
            yield return Shoot(_vanta, _bastion.Root.position, _vantaAttack, 0.55f, true);
            yield return new WaitForSeconds(0.5f);
        }

        /// <summary>Bastión avanza y descarga el cañón; Vanta salta por encima.</summary>
        private IEnumerator Beam()
        {
            Cut(Behind, 1.8f);
            yield return Dash(_bastion, new Vector3(1.65f, 0, -2.05f), 1.3f);
            yield return new WaitForSeconds(0.3f);
            var target = _vanta.Root.position;
            StartCoroutine(Shoot(_bastion, target + Vector3.left * 1.9f, Rail, 0.75f, false));
            yield return new WaitForSeconds(0.2f);
            yield return Dash(_vanta, new Vector3(0.05f, 0, -2.75f), 0.75f, 1.15f);
            Blast(target + Vector3.left * 1.9f + Vector3.up * 0.4f, Palette.Energy, 1.1f);
            yield return Shoot(_vanta, _bastion.Root.position, _vantaAttack, 0.5f, true);
            yield return new WaitForSeconds(0.6f);
        }

        /// <summary>Entran dos drones y el mortero alcanza a uno.</summary>
        private IEnumerator Drones()
        {
            Cut(High, 1.8f);
            var first = Drone(new Vector3(-0.75f, 0, -0.95f));
            yield return new WaitForSeconds(0.3f);
            var second = Drone(new Vector3(0.6f, 0, -3));
            yield return new WaitForSeconds(0.8f);
            StartCoroutine(Dash(first, new Vector3(0.35f, 0, -1.05f), 0.7f));
            yield return Dash(second, new Vector3(1.05f, 0, -3), 0.7f);
            StartCoroutine(Shoot(first, _bastion.Root.position, Burst, 0.4f, true));
            yield return Shoot(second, _bastion.Root.position, Burst, 0.4f, true);
            yield return Shoot(_bastion, first.Root.position, Mortar, 0.8f, false);
            Blast(first.Root.position + Vector3.up * 0.5f, Palette.Mine, 1);
            _board.Remove(first.Id);
            yield return new WaitForSeconds(0.7f);
            StartCoroutine(Shoot(second, _bastion.Root.position, Burst, 0.4f, true));
            yield return Shoot(_vanta, _bastion.Root.position, _vantaAttack, 0.5f, true);
            _board.Remove(second.Id);
            yield return new WaitForSeconds(0.4f);
        }

        /// <summary>Se encuentran en el medio y el choque los separa.</summary>
        private IEnumerator Clash()
        {
            Cut(Low, 1.6f);
            yield return new WaitForSeconds(0.7f);
            StartCoroutine(Dash(_bastion, new Vector3(1.35f, 0, -2.1f), 0.5f));
            yield return Dash(_vanta, new Vector3(0.4f, 0, -2.1f), 0.42f);
            var middle = new Vector3(0.9f, 0.7f, -2.15f);
            Blast(middle, Palette.Mine, 1.4f);
            _board.Effects.Burst(middle, Palette.Rival, 24, 4);
            _bastion.Animator.Hit();
            _vanta.Animator.Hit();
            StartCoroutine(Dash(_bastion, BastionHome, 0.55f));
            yield return Dash(_vanta, VantaHome, 0.5f, 0.35f);
            yield return new WaitForSeconds(1.2f);
        }

        private IEnumerator Swap(UnitView unit, string weapon)
        {
            Cut(Wide, 2);
            _board.Effects.Aura(unit.Root.position, Palette.Mine, unit.Height, true);
            _board.Wear(unit, Slot.Weapon, weapon);
            yield return new WaitForSeconds(1.1f);
        }

        private UnitView Drone(Vector3 at)
        {
            var view = _board.Add(new Unit { Id = _nextId++, Owner = 0, Troop = _catalog.Cards["colibri"].Troop, Hp = 1, MaxHp = 1 });
            view.Root.position = at;
            view.Animator.Face(_bastion.Root.position - at);
            _board.Effects.Projection(at, Palette.Mine);
            return view;
        }

        private IEnumerator Dash(UnitView unit, Vector3 to, float seconds, float jump = 0)
        {
            var root = unit.Root;
            var from = root.position;
            for (float t = 0; t < 1; t += Time.deltaTime / seconds)
            {
                if (root == null) yield break;
                root.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0, 1, t)) + Vector3.up * (Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI) * jump);
                yield return null;
            }
            if (root == null) yield break;
            root.position = to;
            FaceOff();
        }

        private IEnumerator Shoot(UnitView unit, Vector3 at, AttackDef attack, float seconds, bool hits)
        {
            unit.Animator.Face(at - unit.Root.position);
            unit.Animator.Recoil();
            yield return _board.Effects.Shoot(unit.Animator.Muzzle, at + Vector3.up * (hits ? 0.75f : 0.4f), attack, seconds);
            if (!hits) yield break;
            _bastion.Animator.Hit();
            _shake = Mathf.Max(_shake, 0.025f);
        }

        private void Blast(Vector3 at, Color color, float force)
        {
            _board.Effects.Explosion(at, color, force);
            _shake = Mathf.Max(_shake, 0.06f * force);
        }

        // ---------- Cámara ----------

        private void Cut(Pose to, float seconds)
        {
            if (_to == to) return;
            (_from, _to, _travel, _seconds) = (_now, to, 0, Mathf.Max(0.01f, seconds));
        }

        private void LateUpdate()
        {
            _travel = Mathf.MoveTowards(_travel, 1, Time.deltaTime / _seconds);
            float t = Mathf.SmoothStep(0, 1, _travel);
            _now = new Pose(Vector3.Lerp(_from.position, _to.position, t), Quaternion.Slerp(_from.rotation, _to.rotation, t));
            var position = _now.position;
            if (!Preferences.LessMotion)
            {
                // Vaivén lento de cámara en mano, y el temblor de los golpes.
                position += _now.rotation * new Vector3(Mathf.Sin(Time.time * 0.35f) * 0.14f, Mathf.Sin(Time.time * 0.27f) * 0.07f, 0);
                position += (Vector3)(Random.insideUnitCircle * _shake);
            }
            _shake = Mathf.MoveTowards(_shake, 0, Time.deltaTime * 0.25f);
            _camera.transform.SetPositionAndRotation(position, _now.rotation);
        }
    }
}
