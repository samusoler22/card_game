using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using CardGame.AI;
using CardGame.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using EventType = CardGame.Core.EventType;

namespace CardGame.View
{
    /// <summary>Lleva una partida: planear, pedir el plan de la IA, resolver y animar.</summary>
    public sealed class MatchController : MonoBehaviour
    {
        private const int Viewer = 0;
        /// <summary>Cuánto tarda la cámara en acercarse o volver, en pasos de animación.</summary>
        private const float CameraSteps = 0.95f;

        public MatchState State { get; private set; }
        public MatchSummary Summary { get; } = new MatchSummary();
        public bool IsPlanning => _planner != null;
        /// <summary>Segundos por paso de animación. Las pruebas lo bajan a cero.</summary>
        public float StepSeconds = 0.32f;

        private BoardView _board;
        private MatchHud _hud;
        private Camera _camera;
        private ActionCamera _action;
        private Highlight _highlight;
        private float _shake;
        private RivalDef _rival;
        private Difficulty _difficulty;
        private System.Random _random;
        private Action<Outcome> _finished;
        private Planner _planner;
        private Shortcuts _keys;
        private Task<PlayerPlan> _rivalPlan;
        private Tutorial _tutorial;
        private TutorialView _guide;
        private int? _selectedCard;
        private bool _aimingBasic, _threats;
        private int _speed = 1;
        private Cell? _hover;
        private readonly Dictionary<int, string> _names = new Dictionary<int, string>();

        private float Step => StepSeconds / _speed;

        public void Begin(MatchState state, RivalDef rival, Difficulty difficulty, int seed, MatchHud hud, Shortcuts keys, ArtSet art, Camera camera, Action<Outcome> finished, Liveries colors = null, Tutorial tutorial = null, Action skipped = null)
        {
            _tutorial = tutorial;
            State = state;
            _rival = rival;
            _difficulty = difficulty;
            _random = new System.Random(seed);
            _hud = hud;
            _keys = keys;
            _camera = camera;
            camera.backgroundColor = ArenaLook.Of(state.Board.Id).Back;
            _action = new ActionCamera(camera);
            _finished = finished;
            _board = new GameObject("Tablero").AddComponent<BoardView>();
            _board.transform.SetParent(transform);
            _board.Build(state.Board, art, colors);
            _board.Sync(state);

            hud.CardClicked += OnCard;
            hud.PieceClicked += id => { if (Allowed(Tutorial.Act.Piece, id)) Act(_planner.ToggleBuy(id), Cue.Buy); };
            hud.AttackClicked += ToggleAim;
            hud.ClearClicked += ClearPlan;
            hud.DiveClicked += ToggleDive;
            hud.ConfirmClicked += Ready;
            hud.ThreatsClicked += ToggleThreats;
            hud.SpeedClicked += () => { _speed = _speed == 1 ? 2 : _speed == 2 ? 4 : 1; hud.SetSpeed(_speed); };
            hud.MulliganClicked += () => { MatchFactory.Mulligan(State, Viewer); StartPlanning(); };
            hud.SetSpeed(_speed);

            if (tutorial != null)
            {
                _guide = new TutorialView(hud.Root, tutorial, Shortcuts.Label(keys.Resolve));
                _guide.NextClicked += Ready;
                _guide.SkipClicked += () => skipped?.Invoke();
            }
            else if (AiPlayer.WantsMulligan(state, 1 - Viewer)) MatchFactory.Mulligan(state, 1 - Viewer);
            StartPlanning();
        }

        // ---------- Planear ----------

        private void StartPlanning()
        {
            _planner = new Planner(State, Viewer);
            CancelAim();
            // La IA planea sobre el mismo estado inicial, sin ver el plan del jugador.
            var snapshot = State.Clone();
            var random = new System.Random(_random.Next());
            _tutorial?.Begin(State.Turn);
            _rivalPlan = _tutorial != null ? Task.FromResult(Tutorial.RivalPlan(State)) : Task.Run(() => AiPlayer.Choose(snapshot, 1 - Viewer, _rival, _difficulty, random));
            Sound.Music(Tense() ? Track.Final : Track.Battle);
            Say(Cue.Turn);
            _hud.SetPhase(-1);
            _hud.Deal();
            if (StepSeconds > 0) _hud.Announce("Turno " + State.Turn);
            Redraw();
        }

        /// <summary>La música cambia cuando la partida puede definirse pronto.</summary>
        private bool Tense() => State.Turn >= State.Catalog.Rules.OverloadTurn || State.MainOf(0).Hp * 4 <= State.MainOf(0).MaxHp || State.MainOf(1).Hp * 4 <= State.MainOf(1).MaxHp;

        /// <summary>Suena solo si la partida se está mostrando: las pruebas la resuelven sin animar.</summary>
        private void Say(Cue cue, float steps = 0) { if (StepSeconds > 0) Sound.Play(cue, steps * Step); }

        private void CancelAim() { _selectedCard = null; _aimingBasic = false; }

        /// <summary>En el tutorial solo se puede hacer lo que pide el paso; lo demás recuerda qué falta.</summary>
        private bool Allowed(Tutorial.Act act, string id = null)
        {
            if (_tutorial == null || _tutorial.Allows(act, id)) return true;
            _hud.Prompt(_tutorial.Current.Reads ? "Leé el cartel y tocá Seguir" : "Seguí el cartel: " + _tutorial.Current.Title, true);
            Say(Cue.Error);
            return false;
        }

        /// <summary>Confirma el turno o, en el tutorial, pasa al paso siguiente si solo había que leer.</summary>
        private void Ready()
        {
            if (!IsPlanning) return;
            if (_tutorial != null && _tutorial.Current.Reads) { _tutorial.Next(); Say(Cue.Click); Redraw(); }
            else if (Allowed(Tutorial.Act.Resolve)) Confirm(_planner.Plan);
        }

        private void ToggleAim() { if (!Allowed(Tutorial.Act.Attack)) return; _aimingBasic = !_aimingBasic; _selectedCard = null; Redraw(); }
        private void ToggleDive()
        {
            if (!Allowed(Tutorial.Act.Dive)) return;
            bool diving = _planner.Diving;
            _planner.ToggleDive();
            CancelAim();
            // Un arma que no apunta sola necesita que se elija el objetivo.
            if (diving && _planner.Diving) _aimingBasic = true;
            Act(null);
        }

        private void ToggleThreats() { if (!Allowed(Tutorial.Act.Threats)) return; _threats = !_threats; Redraw(); }
        private void ClearPlan() { if (!Allowed(Tutorial.Act.Clear)) return; _planner.Clear(); CancelAim(); Redraw(); }

        private void Act(string error, Cue done = Cue.Card)
        {
            Redraw();
            Say(error == null ? done : Cue.Error);
            if (error != null) _hud.Prompt(error, true);
        }

        private void OnCard(int index)
        {
            if (!Allowed(Tutorial.Act.Card, _planner.Own.Hand[index])) return;
            _aimingBasic = false;
            if (_planner.IsPlanned(index)) { _planner.Unplay(index); _selectedCard = null; Act(null); return; }
            var card = _planner.Card(index);
            if (card.Energy > _planner.EnergyLeft) { _selectedCard = null; Act("No alcanza la energía"); return; }
            if (!Planner.NeedsTarget(card)) { _selectedCard = null; Act(_planner.Play(index)); return; }
            _selectedCard = _selectedCard == index ? (int?)null : index;
            Act(null);
        }

        private void OnCell(Cell cell)
        {
            // Con la carta sin elegir, tocar su objetivo haría otra cosa.
            if (!Allowed(Tutorial.Act.Cell, cell.ToString())) return;
            if (_tutorial?.Current.Card != null && !_selectedCard.HasValue) { _hud.Prompt("Primero tocá la carta marcada", true); return; }
            if (_aimingBasic)
            {
                var target = _planner.TargetFor(_planner.Weapon, cell);
                if (target == null) { Act("Elegí una unidad o mina rival"); return; }
                var error = _planner.SetBasicAttack(target.Value);
                if (error == null) _aimingBasic = false;
                Act(error);
            }
            else if (_selectedCard.HasValue)
            {
                var card = _planner.Card(_selectedCard.Value);
                var target = _planner.TargetFor(card, cell);
                if (target == null) { Act(card.Effect == SupportEffect.TroopModule ? "Elegí una tropa tuya" : "Elegí un objetivo rival"); return; }
                var error = _planner.Play(_selectedCard.Value, target.Value);
                if (error == null) _selectedCard = null;
                Act(error);
            }
            else
            {
                var unit = State.UnitAt(cell);
                bool shoot = unit != null && unit.Owner != Viewer && _planner.Weapon.Aim == Aim.Guided;
                Act(shoot ? _planner.SetBasicAttack(Target.Unit(unit.Id)) : _planner.MoveTo(cell));
            }
        }

        private void Redraw()
        {
            if (IsPlanning) _tutorial?.Check(_planner, _threats);
            _guide?.Refresh(IsPlanning);
            _hud.Refresh(State, _planner, Viewer, _selectedCard, _aimingBasic, IsPlanning && State.Turn == 1 && !State.Players[Viewer].Mulliganed, _threats);
            DrawBoard();
            _hud.Prompt(PromptText());
        }

        private string PromptText()
        {
            if (!IsPlanning) return "";
            if (_aimingBasic) return "Ataque básico: elegí el objetivo en el tablero";
            if (_selectedCard.HasValue) return _planner.Card(_selectedCard.Value).Name + $": elegí el objetivo en el tablero (clic derecho o {Shortcuts.Label(_keys.Cancel)} cancela)";
            string basic = _planner.Diving ? " · Vas a sumergirte: los ataques guiados fallan" : _planner.Plan.BasicAttack == null ? " · Falta elegir el ataque básico" : "";
            return $"Movimiento {_planner.Plan.Path.Count}/{_planner.MaxMove}: tocá casillas para moverte{basic}";
        }

        private void DrawBoard()
        {
            _board.ClearHighlights();
            if (!IsPlanning) return;
            var aimed = _aimingBasic ? _planner.Weapon : _selectedCard.HasValue ? _planner.Card(_selectedCard.Value).Attack : null;
            var card = _selectedCard.HasValue ? _planner.Card(_selectedCard.Value) : null;

            if (_threats) foreach (var cell in RivalThreats()) _board.Highlight(cell, Palette.Threat);
            if (card != null && card.Kind != CardKind.Attack)
            {
                foreach (var cell in AllCells())
                    if (_planner.TargetFor(card, cell) is Target target && CanPlay(_selectedCard.Value, target)) _board.Highlight(cell, Palette.Deploy);
            }
            else if (aimed != null)
            {
                foreach (var cell in AllCells()) if (_planner.InReach(aimed, cell)) _board.Highlight(cell, Palette.Aim);
                if (_hover.HasValue && _planner.TargetFor(aimed, _hover.Value) is Target target)
                    foreach (var cell in _planner.Area(aimed, target)) _board.Highlight(cell, Palette.Area);
            }
            else if (!_threats) foreach (var cell in _planner.Reachable().Keys) _board.Highlight(cell, Palette.Reach);

            var from = _planner.Main.Cell;
            foreach (var cell in _planner.Plan.Path) { _board.MarkLine(from, cell, Palette.Path); from = cell; }
            if (_planner.Plan.Path.Count > 0) _board.MarkGhost(from, Palette.Path);

            if (_planner.Plan.BasicAttack is Target basic) DrawAttack(_planner.Weapon, basic);
            foreach (var play in _planner.Plan.Cards)
            {
                var planned = _planner.Card(play.HandIndex);
                if (planned.Kind == CardKind.Attack) DrawAttack(planned.Attack, play.Target);
                else if (planned.Kind != CardKind.Support) _board.MarkGhost(play.Target.Cell, Palette.Good);
            }
            foreach (var unit in State.Units)
            {
                if (unit.IsMain) continue;
                var (cell, _) = TroopForecast.Of(State, unit);
                _board.MarkLine(unit.Cell, cell, Palette.Of(unit.Owner), 0.2f);
            }
        }

        private void DrawAttack(AttackDef attack, Target target)
        {
            if (attack.Aim == Aim.Guided)
            {
                var aimed = _planner.AimedCell(target);
                _board.MarkLine(_planner.Destination, aimed, _planner.InReach(attack, aimed) ? Palette.Area : Palette.Obstacle, 0.5f);
            }
            else foreach (var cell in _planner.Area(attack, target)) _board.Highlight(cell, Palette.Area);
        }

        private bool CanPlay(int index, Target target)
        {
            if (_planner.Play(index, target) != null) return false;
            _planner.Plan.Cards.RemoveAt(_planner.Plan.Cards.Count - 1);
            return true;
        }

        private IEnumerable<Cell> AllCells()
        {
            for (int x = 0; x < State.Board.Width; x++)
                for (int y = 0; y < State.Board.Height; y++) yield return new Cell(x, y);
        }

        /// <summary>Casillas que el rival puede golpear con lo que está a la vista, contando su movimiento.</summary>
        private HashSet<Cell> RivalThreats()
        {
            var cells = new HashSet<Cell>();
            var main = State.MainOf(1 - Viewer);
            var origins = new List<(Unit unit, Cell cell)> { (main, main.Cell) };
            foreach (var cell in PathFinder.Reachable(State, main, Stats.Move(State, main), Stats.Leaps(State, main)).Keys) origins.Add((main, cell));
            foreach (var unit in State.Units)
                if (!unit.IsMain && unit.Owner != Viewer && unit.Troop.Attack != null) origins.Add((unit, TroopForecast.Of(State, unit).cell));
            foreach (var (unit, origin) in origins)
            {
                var ghost = unit.Clone();
                ghost.Cell = origin;
                var attack = Stats.BasicAttack(State, unit);
                foreach (var cell in AllCells())
                    if (cell != origin && (attack.Aim != Aim.Line || cell.X == origin.X || cell.Y == origin.Y) && Stats.CanHit(State, ghost, attack, cell)) cells.Add(cell);
            }
            return cells;
        }

        // ---------- Resolver ----------

        public void Confirm(PlayerPlan plan)
        {
            if (!IsPlanning) return;
            var error = PlanValidator.Validate(State, Viewer, plan);
            if (error != null) { _hud.Prompt(error, true); Say(Cue.Error); return; }
            Say(Cue.Resolve);
            StartCoroutine(ResolveTurn(plan));
        }

        private IEnumerator ResolveTurn(PlayerPlan plan)
        {
            _planner = null;
            CancelAim();
            Redraw();
            while (!_rivalPlan.IsCompleted) yield return null;
            // Si la IA falló, el error se muestra en la consola en vez de colgar la partida.
            var result = TurnResolver.Resolve(State, plan, _rivalPlan.Result);
            Summary.Add(State, result.Events);

            foreach (var unit in State.Units) _names[unit.Id] = NameFor(unit.IsMain ? unit.Main.Name : unit.Troop.Name, unit.Owner);
            _hud.Log($"Turno {State.Turn}", Palette.Text);
            yield return Animate(result.Events);
            State = result.State;
            _board.Sync(State);
            if (State.Outcome == Outcome.Ongoing) { ShowForms(); StartPlanning(); }
            else
            {
                Redraw();
                _finished(State.Outcome);
            }
        }

        /// <summary>Avisa en qué modo quedó cada robot de dos formas.</summary>
        private void ShowForms()
        {
            if (Step <= 0) return;
            foreach (var unit in State.Units)
            {
                if (!Stats.HasForms(unit)) continue;
                var view = _board.Units[unit.Id];
                _board.Effects.Aura(view.Root.position, Palette.Of(unit.Owner), view.Height, true);
                _hud.Float(Texts.Form(State, unit), Palette.Of(unit.Owner), view.Root.position + Vector3.up * view.Height, _camera, 1.4f);
                Say(Cue.Equip);
            }
        }

        private static string NameFor(string name, int owner) => owner == Viewer ? "Tu " + name : name + " rival";
        private string NameOf(int id) => _names.TryGetValue(id, out var name) ? name : "?";

        /// <summary>Acerca la cámara y espera a que llegue. Con un solo punto, encuadra ese lugar.</summary>
        private object Focus(Vector3 from, Vector3 to)
        {
            _action.Focus(from, to);
            return Wait(CameraSteps);
        }

        private IEnumerator Animate(List<GameEvent> events)
        {
            _highlight = Step > 0 && Preferences.ActionCamera && !Preferences.LessMotion ? Highlight.Find(events, new[] { State.MainOf(0).Id, State.MainOf(1).Id }) : null;
            if (_highlight != null) events = _highlight.Arrange(events);
            for (int i = 0; i < events.Count; i++)
            {
                var e = events[i];
                _hud.SetPhase((int)e.Phase);
                if (e.Type == EventType.Deployed && e.UnitId != 0) _names[e.UnitId] = NameFor(Texts.NameOf(State.Catalog, e.Ref), e.Player);
                var line = Texts.Event(e, State.Catalog, NameOf, Viewer);
                if (line != null) _hud.Log(line, e.Type == EventType.Damaged || e.Type == EventType.Destroyed ? Palette.Bad : (Color?)null);

                switch (e.Type)
                {
                    case EventType.Moved when e.Ref != null:
                        // Salto de Nemea.
                        Say(Cue.Glide);
                        yield return _board.Slide(_board.Units[e.UnitId].Root, e.To, Step * 1.3f, 0.7f);
                        Say(Cue.Impact);
                        if (Step > 0) _board.Effects.Wave(_board.World(e.To), Palette.Of(e.Player), 0.6f);
                        break;
                    case EventType.Moved:
                        // Los pasos seguidos de unidades distintas se muestran a la vez.
                        var moving = new HashSet<int> { e.UnitId };
                        Say(StepOf(e.UnitId));
                        StartCoroutine(_board.Slide(_board.Units[e.UnitId].Root, e.To, Step));
                        while (i + 1 < events.Count && events[i + 1].Type == EventType.Moved && events[i + 1].Ref == null && moving.Add(events[i + 1].UnitId))
                        {
                            i++;
                            Say(StepOf(events[i].UnitId));
                            StartCoroutine(_board.Slide(_board.Units[events[i].UnitId].Root, events[i].To, Step));
                        }
                        yield return Wait(1.1f);
                        break;
                    case EventType.Pushed:
                        Say(Cue.Impact);
                        yield return _board.Slide(_board.Units[e.TargetId].Root, e.To, Step * 0.6f);
                        break;
                    case EventType.Deployed:
                        Say(Cue.Deploy);
                        if (e.UnitId == 0) _board.AddMine(e.To, e.Player, e.Ref);
                        else
                        {
                            var troop = State.Catalog.Cards[e.Ref].Troop;
                            int hp = Stats.TroopHp(State, e.Player, troop);
                            if (Step > 0) _board.Effects.Projection(_board.World(e.To), Palette.Of(e.Player));
                            _board.Add(new Unit { Id = e.UnitId, Owner = e.Player, Troop = troop, Cell = e.To, Hp = hp, MaxHp = hp });
                        }
                        yield return Wait(1.2f);
                        break;
                    case EventType.MineDestroyed:
                        _hud.Float("¡Explota!", Palette.Energy, _board.World(e.To), _camera, 0.9f);
                        _board.RemoveMine(e.To);
                        Explode(_board.World(e.To) + Vector3.up * 0.1f, Palette.Energy, 0.8f);
                        yield return Wait(0.8f);
                        break;
                    case EventType.MineTriggered:
                        _board.RemoveMine(e.To);
                        Explode(_board.World(e.To) + Vector3.up * 0.1f, Palette.Energy, 0.8f);
                        break;
                    case EventType.AttackFired:
                        if (_highlight != null && e == _highlight.Shot) yield return Focus(_board.World(e.From), _board.Units[_highlight.Hit.TargetId].Root.position);
                        if (_board.Units.TryGetValue(e.UnitId, out var shooter))
                        {
                            shooter.Animator.Face(_board.World(e.To) - _board.World(e.From));
                            shooter.Animator.Recoil();
                        }
                        var muzzle = shooter != null ? shooter.Animator.Muzzle : _board.World(e.From) + Vector3.up * 0.7f;
                        Fire(Texts.AttackOf(State.Catalog, e.Ref));
                        if (Step > 0 && shooter != null && shooter.Animator.TwinMuzzle is Vector3 twin)
                            _board.Effects.StartCoroutine(_board.Effects.Shoot(twin, _board.World(e.To) + Vector3.up * 0.45f, Texts.AttackOf(State.Catalog, e.Ref), Step * 1.3f));
                        if (Step > 0) yield return _board.Effects.Shoot(muzzle, _board.World(e.To) + Vector3.up * 0.45f, Texts.AttackOf(State.Catalog, e.Ref), Step * 1.3f);
                        yield return Wait(0.2f);
                        break;
                    case EventType.AttackMissed:
                        Say(Cue.Miss);
                        _hud.Float(Texts.ShortMiss(e.Reason), Palette.Muted, _board.World(e.To), _camera, 0.9f);
                        break;
                    case EventType.Damaged:
                    case EventType.Overload:
                        Say(e.Type == EventType.Overload ? Cue.Overload : Cue.Impact);
                        ChangeHp(e.TargetId, -e.Amount, Palette.Bad);
                        yield return Wait(0.8f);
                        if (_highlight != null && e == _highlight.Hit)
                        {
                            yield return Wait(1.4f);
                            // Si el robot va a caer, la cámara se queda hasta verlo.
                            if (_highlight.Fall == null) _action.Release();
                        }
                        break;
                    case EventType.Repaired:
                        Say(Cue.Repair);
                        ChangeHp(e.TargetId, e.Amount, Palette.Good);
                        yield return Wait(0.8f);
                        break;
                    case EventType.PieceEquipped:
                    case EventType.PieceUpgraded:
                    case EventType.EffectApplied:
                    case EventType.EffectResisted:
                        if (e.Type == EventType.PieceEquipped) _board.Wear(_board.Units[e.UnitId], State.Catalog.Pieces[e.Ref].Slot, e.Ref);
                        int subject = e.TargetId != 0 ? e.TargetId : e.UnitId;
                        State.Catalog.Cards.TryGetValue(e.Ref, out var played);
                        bool harmful = _board.Units[subject].Owner != e.Player;
                        if (e.Ref == "inmersion") _board.Units[subject].Animator.Submerged = true;
                        Say(e.Type == EventType.PieceEquipped || e.Type == EventType.PieceUpgraded ? Cue.Equip : harmful ? Cue.Weaken : played != null && Texts.Kind(played) == "Defensa" ? Cue.Shield : Cue.Boost);
                        if (Step > 0) _board.Effects.Aura(_board.Units[subject].Root.position, harmful ? Palette.Bad : Palette.Of(e.Player), _board.Units[subject].Height, !harmful);
                        _hud.Float(Texts.NameOf(State.Catalog, e.Ref) + (e.Type == EventType.PieceUpgraded ? " +" + e.Amount : ""), Palette.Of(e.Player), _board.Units[subject].Root.position + Vector3.up, _camera, 0.9f);
                        yield return Wait(2.8f);
                        break;
                    case EventType.Reborn:
                        var ember = _board.Units[e.UnitId];
                        Explode(ember.Root.position + Vector3.up * 0.4f, Palette.Scrap, 1.4f);
                        ember.Hp = e.Amount;
                        ember.Animator.Rekindle();
                        _hud.SetLife(ember.Owner, ember.Hp, ember.MaxHp);
                        _hud.Float("¡Renace!", Palette.Scrap, ember.Root.position + Vector3.up * ember.Height, _camera, 1.4f);
                        Say(Cue.Repair);
                        yield return Wait(3f);
                        break;
                    case EventType.DepotControlled:
                        Say(Cue.Depot);
                        if (Step > 0) _board.Effects.Projection(_board.World(e.To), Palette.Scrap);
                        break;
                    case EventType.Destroyed:
                        bool falls = _highlight != null && e == _highlight.Fall;
                        if (falls)
                        {
                            var place = _board.Units[e.UnitId].Root.position;
                            yield return Focus(place, place);
                        }
                        Explode(_board.Units[e.UnitId].Root.position + Vector3.up * 0.4f, Palette.Of(_board.Units[e.UnitId].Owner), _board.Units[e.UnitId].IsMain ? 2 : 1);
                        if (_board.Units[e.UnitId].IsMain) _board.Units[e.UnitId].Animator.Dissolve();
                        else _board.Remove(e.UnitId);
                        yield return Wait(falls ? 2.2f : 1f);
                        if (falls) _action.Release();
                        break;
                }
            }
            _action.Release();
            yield return Wait(1f);
        }

        private void ChangeHp(int id, int amount, Color color)
        {
            var view = _board.Units[id];
            view.Hp += amount;
            if (amount < 0) view.Animator.Hit();
            if (Step > 0)
            {
                if (amount < 0) _board.Effects.Burst(view.Root.position + Vector3.up * (view.Height * 0.55f), color, 8 - amount * 2, 2.6f);
                else _board.Effects.Aura(view.Root.position, color, view.Height, true);
            }
            if (amount < 0 && view.IsMain) Shake(-amount * 0.02f);
            if (view.IsMain) _hud.SetLife(view.Owner, view.Hp, view.MaxHp);
            _hud.Float((amount > 0 ? "+" : "") + amount, color, view.Root.position + Vector3.up * view.Height, _camera, 0.9f);
        }

        private void Explode(Vector3 at, Color color, float force)
        {
            if (Step <= 0) return;
            _board.Effects.Explosion(at, color, force);
            Shake(0.06f * force);
            Say(force > 1 ? Cue.Destroyed : Cue.Explosion);
        }

        private Cue StepOf(int unit) => !_board.Units[unit].IsMain ? Cue.Troop : UnitAnimator.IsHeavy(_board.Units[unit].DefId) ? Cue.Step : Cue.Glide;

        /// <summary>Un sonido por cada proyectil que se ve salir.</summary>
        private void Fire(AttackDef attack)
        {
            bool lob = attack.Aim == Aim.Cross || attack.IgnoresObstacles;
            if (attack.Aim == Aim.Line) Say(Cue.Beam);
            else if (lob) Say(Cue.Mortar);
            else if (attack.Type == DamageType.Energy) for (int i = 0; i < 5; i++) Say(Cue.Energy, i * 0.1f);
            else for (int i = 0; i < 3; i++) Say(Cue.Ballistic, i * 0.2f);
        }

        private void Shake(float strength)
        {
            if (Step > 0 && !Preferences.LessMotion) _shake = Mathf.Min(0.16f, Mathf.Max(_shake, strength));
        }

        private object Wait(float steps) => Step <= 0 ? null : new WaitForSeconds(Step * steps);

        // ---------- Entrada ----------

        private void Update()
        {
            if (_hud == null) return;
            // El temblor se suma después de ubicar la interfaz, para que solo se mueva el tablero.
            _action.Tick(Step * CameraSteps);
            _hud.TrackUnits(_board.Units.Values, _camera);
            _guide?.Point(_hud.Root, _planner, _selectedCard.HasValue, cell => _hud.CellRect(_board, cell, _camera));
            if (IsPlanning && !_hud.Blocked) Keyboard();
            var mouse = Mouse.current;
            if (mouse == null || _hud.Root.panel == null) return;

            var screen = mouse.position.ReadValue();
            var panelPoint = RuntimePanelUtils.ScreenToPanel(_hud.Root.panel, new Vector2(screen.x, Screen.height - screen.y));
            bool overUi = _hud.Root.panel.Pick(panelPoint) != null;
            var cell = overUi ? null : _board.CellAt(_camera.ScreenPointToRay(screen));
            if (cell != _hover)
            {
                _hover = cell;
                if (IsPlanning && (_aimingBasic || _selectedCard.HasValue)) DrawBoard();
            }
            ShowTip(cell, panelPoint);

            if (!IsPlanning) return;
            if (mouse.rightButton.wasPressedThisFrame && (_aimingBasic || _selectedCard.HasValue)) { CancelAim(); Redraw(); }
            else if (mouse.leftButton.wasPressedThisFrame && cell.HasValue) OnCell(cell.Value);
        }

        private void Keyboard()
        {
            if (_keys.Cancel.WasPressedThisFrame() && (_aimingBasic || _selectedCard.HasValue)) { CancelAim(); Redraw(); }
            else if (_keys.Attack.WasPressedThisFrame()) ToggleAim();
            else if (_keys.Threats.WasPressedThisFrame()) ToggleThreats();
            else if (_keys.Clear.WasPressedThisFrame()) ClearPlan();
            else if (_keys.Resolve.WasPressedThisFrame()) Ready();
            else
                for (int i = 0; i < _keys.Cards.Length && i < _planner.Own.Hand.Count; i++)
                    if (_keys.Cards[i].WasPressedThisFrame()) { OnCard(i); return; }
        }

        private void LateUpdate()
        {
            if (_shake <= 0) return;
            _camera.transform.position += (Vector3)(UnityEngine.Random.insideUnitCircle * _shake);
            _shake = Mathf.MoveTowards(_shake, 0, Time.deltaTime * 0.35f);
        }

        private void OnDestroy()
        {
            _keys?.Dispose();
            _action?.Reset();
        }

        private void ShowTip(Cell? cell, Vector2 at)
        {
            var unit = cell.HasValue && IsPlanning ? State.UnitAt(cell.Value) : null;
            if (unit == null)
            {
                if (cell.HasValue && IsPlanning && State.HasMine(cell.Value))
                {
                    bool rival = State.HasRivalMine(Viewer, cell.Value);
                    _hud.Tip(at, rival ? "Mina rival" : "Tu mina", rival
                        ? "Te daña si la pisás. Para destruirla, tocá Ataque y después la mina, o usá una carta de ataque. El paso queda libre el turno siguiente."
                        : "Daña a la primera unidad rival que la pise. El rival puede destruirla de un disparo.");
                }
                else if (cell.HasValue && IsPlanning && State.Board.IsDepot(cell.Value)) _hud.Tip(at, "Depósito " + cell, "Da chatarra extra a quien esté encima al final del turno.");
                else _hud.Tip(null);
                return;
            }
            string body = $"Vida {unit.Hp}/{unit.MaxHp} · {Words.ArmorTitle} {Stats.Defense(State, unit, DamageType.Ballistic)} · {Words.ShieldTitle} {Stats.Defense(State, unit, DamageType.Energy)}";
            if (unit.IsMain) body += "\n" + Texts.Passive(unit.Main, State.Catalog.Rules);
            else
            {
                var (goal, target) = TroopForecast.Of(State, unit);
                body += "\n" + Texts.Behaviour(unit.Troop) + (goal != unit.Cell ? $"\nIría a {goal}" : "\nSe quedaría en su lugar");
                if (target != null) body += " y atacaría a " + (target.IsMain ? target.Main.Name : target.Troop.Name);
            }
            _hud.Tip(at, NameFor(unit.IsMain ? unit.Main.Name : unit.Troop.Name, unit.Owner), body);
        }
    }
}
