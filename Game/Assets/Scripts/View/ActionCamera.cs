using System.Collections.Generic;
using CardGame.Core;
using UnityEngine;
using EventType = CardGame.Core.EventType;

namespace CardGame.View
{
    /// <summary>El golpe más importante del turno, si merece un acercamiento.</summary>
    public sealed class Highlight
    {
        public const int BigHit = 5;

        /// <summary>Disparo que lo causó. Nulo si el robot cayó sin que le dispararan, por una mina o la sobrecarga.</summary>
        public GameEvent Shot { get; private set; }
        public GameEvent Hit { get; private set; }
        /// <summary>Destrucción del robot principal, si pasó este turno.</summary>
        public GameEvent Fall { get; private set; }

        /// <summary>Busca el golpe: el que derribó a un principal o, si ninguno cayó, el más fuerte de 5 o más. Nulo si no hay.</summary>
        public static Highlight Find(List<GameEvent> events, ICollection<int> mains)
        {
            var found = new Highlight { Fall = events.Find(e => e.Type == EventType.Destroyed && mains.Contains(e.UnitId)) };
            foreach (var e in events)
            {
                if (e.Type != EventType.Damaged || e.Phase != Phase.Attack || !mains.Contains(e.TargetId)) continue;
                if (found.Fall != null ? e.TargetId != found.Fall.UnitId : e.Amount < BigHit) continue;
                if (found.Hit != null && e.Amount <= found.Hit.Amount) continue;
                var shot = events.Find(s => s.Type == EventType.AttackFired && s.UnitId == e.UnitId && s.Ref == e.Ref);
                if (shot == null) continue;
                found.Hit = e;
                found.Shot = shot;
            }
            return found.Hit == null && found.Fall == null ? null : found;
        }

        /// <summary>
        /// Deja el disparo para el final y su daño justo después, para mostrarlos seguidos.
        /// El daño del turno es simultáneo: solo cambia el orden en que se ve.
        /// </summary>
        public List<GameEvent> Arrange(List<GameEvent> events)
        {
            if (Shot == null) return events;
            var order = new List<GameEvent>(events);
            // Lo que sigue a un disparo hasta el próximo, como una mina que explota, es parte de él.
            int start = order.IndexOf(Shot), end = start + 1;
            while (end < order.Count && (order[end].Type == EventType.MineDestroyed || order[end].Type == EventType.AttackMissed)) end++;
            var shot = order.GetRange(start, end - start);
            order.RemoveRange(start, end - start);
            order.Remove(Hit);
            int damage = order.FindIndex(e => e.Phase == Phase.Attack && e.Type == EventType.Damaged);
            int last = order.FindLastIndex(e => e.Phase == Phase.Attack && (e.Type == EventType.AttackFired || e.Type == EventType.AttackMissed || e.Type == EventType.MineDestroyed));
            int at = damage >= 0 ? damage : last >= 0 ? last + 1 : start;
            shot.Add(Hit);
            order.InsertRange(at, shot);
            return order;
        }
    }

    /// <summary>Acerca la cámara a un golpe y la devuelve a su lugar.</summary>
    public sealed class ActionCamera
    {
        private readonly Camera _camera;
        private readonly Pose _home;
        private Pose _from, _now, _to;
        private float _travel = 1;

        public bool Active { get; private set; }

        public ActionCamera(Camera camera)
        {
            _camera = camera;
            _home = _from = _now = _to = new Pose(camera.transform.position, camera.transform.rotation);
        }

        /// <summary>Encuadra a los dos, más cerca del que recibe. Si es uno solo, lo encuadra a él.</summary>
        public void Focus(Vector3 from, Vector3 to)
        {
            float apart = Vector3.Distance(from, to);
            // Se corre un poco hacia el lado del que dispara, para ver venir el golpe.
            float side = Mathf.Clamp((from.x - to.x) * 4, -14, 14);
            var turn = Quaternion.Euler(41, -side, 0);
            var center = Vector3.Lerp(to, from, apart > 0 ? 0.4f : 0) + Vector3.up * 0.35f;
            Travel(new Pose(center - turn * Vector3.forward * (6.2f + apart * 0.75f), turn));
            Active = true;
        }

        public void Release()
        {
            if (Active) Travel(_home);
            Active = false;
        }

        /// <summary>Sale de donde esté, así un encuadre puede seguir a otro sin saltos.</summary>
        private void Travel(Pose to) => (_from, _to, _travel) = (_now, to, 0);

        /// <summary>Hay que llamarlo en cada cuadro, antes de ubicar la interfaz.</summary>
        public void Tick(float seconds)
        {
            _travel = seconds <= 0 ? 1 : Mathf.MoveTowards(_travel, 1, Time.deltaTime / seconds);
            float t = Mathf.SmoothStep(0, 1, _travel);
            _now = new Pose(Vector3.Lerp(_from.position, _to.position, t), Quaternion.Slerp(_from.rotation, _to.rotation, t));
            _camera.transform.SetPositionAndRotation(_now.position, _now.rotation);
        }

        public void Reset()
        {
            Active = false;
            if (_camera != null) _camera.transform.SetPositionAndRotation(_home.position, _home.rotation);
        }
    }
}
