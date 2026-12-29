using System;
using System.Collections.Generic;

namespace CardGame.Core
{
    public sealed class TurnResult
    {
        public MatchState State;
        public List<GameEvent> Events;
    }

    /// <summary>
    /// Resuelve un turno: recibe el estado y los dos planes, y devuelve un estado nuevo y los eventos.
    /// No modifica el estado recibido y no usa azar.
    /// </summary>
    public sealed class TurnResolver
    {
        private readonly MatchState _state;
        private readonly PlayerPlan[] _plans;
        private readonly List<GameEvent> _events = new List<GameEvent>();
        private readonly CardDef[][] _cards = new CardDef[2][];
        private readonly HashSet<int> _exploded = new HashSet<int>(), _bitten = new HashSet<int>();
        private readonly Cell[] _starts = new Cell[2];
        private const string Web = "cepo";
        private Phase _phase;

        private Rules Rules => _state.Catalog.Rules;

        private TurnResolver(MatchState state, PlayerPlan[] plans) { _state = state; _plans = plans; }

        public static TurnResult Resolve(MatchState state, PlayerPlan first, PlayerPlan second)
        {
            var plans = new[] { first, second };
            for (int player = 0; player < 2; player++)
            {
                var error = PlanValidator.Validate(state, player, plans[player]);
                if (error != null) throw new ArgumentException($"Plan inválido del jugador {player}: {error}");
            }
            var resolver = new TurnResolver(state.Clone(), plans);
            resolver.Run();
            return new TurnResult { State = resolver._state, Events = resolver._events };
        }

        private void Run()
        {
            foreach (var unit in _state.Units) unit.Steps = 0;
            _phase = Phase.Equip; Equip();
            TakeCards();
            _phase = Phase.Support; Support();
            _phase = Phase.Deploy; Deploy();
            _phase = Phase.Move; MoveMains(); LeaveWebs(); MoveTroops(); Gravitate();
            _phase = Phase.Attack; Attack();
            _phase = Phase.Close; Close();
        }

        private GameEvent Emit(EventType type, int player = -1, int unit = 0, int target = 0, int amount = 0, string cause = null)
        {
            var e = new GameEvent { Phase = _phase, Type = type, Player = player, UnitId = unit, TargetId = target, Amount = amount, Ref = cause };
            _events.Add(e);
            return e;
        }

        // ---------- 1. Equipar ----------

        private void Equip()
        {
            for (int p = 0; p < 2; p++)
            {
                if (_plans[p].BuyPiece == null) continue;
                var player = _state.Players[p];
                var piece = _state.Catalog.Pieces[_plans[p].BuyPiece];
                player.Scrap -= PlanValidator.NetCost(_state, p, piece);
                if (PlanValidator.IsEquipped(_state, p, piece))
                {
                    int level = player.LevelOf(piece.Id) + 1;
                    player.Levels[piece.Id] = level;
                    Emit(EventType.PieceUpgraded, p, _state.MainOf(p).Id, amount: level, cause: piece.Id);
                    continue;
                }
                var old = player.Equipped[(int)piece.Slot];
                player.Hangar.Remove(piece.Id);
                if (old != null) player.Hangar.Add(old);
                player.Equipped[(int)piece.Slot] = piece.Id;
                Emit(EventType.PieceEquipped, p, _state.MainOf(p).Id, cause: piece.Id);
            }
        }

        /// <summary>Saca de la mano las cartas jugadas y paga su energía.</summary>
        private void TakeCards()
        {
            for (int p = 0; p < 2; p++)
            {
                var player = _state.Players[p];
                var plays = _plans[p].Cards;
                _cards[p] = new CardDef[plays.Count];
                var indexes = new List<int>();
                for (int i = 0; i < plays.Count; i++)
                {
                    _cards[p][i] = _state.Catalog.Cards[player.Hand[plays[i].HandIndex]];
                    player.Energy -= _cards[p][i].Energy;
                    indexes.Add(plays[i].HandIndex);
                }
                indexes.Sort();
                for (int i = indexes.Count - 1; i >= 0; i--) player.Hand.RemoveAt(indexes[i]);
            }
        }

        // ---------- 2. Soporte ----------

        private void Support()
        {
            // Los Estabilizadores van antes que todo, para que resistir un freno no dependa de quién juega primero.
            foreach (bool first in new[] { true, false })
                for (int p = 0; p < 2; p++)
                    for (int i = 0; i < _cards[p].Length; i++)
                        if (_cards[p][i].Kind == CardKind.Support && _cards[p][i].Effect == SupportEffect.Stabilize == first)
                            ApplySupport(p, _cards[p][i], _plans[p].Cards[i].Target);

            Submerge();
            for (int p = 0; p < 2; p++)
            {
                var main = _state.MainOf(p);
                for (int slot = 0; slot < 3; slot++)
                    if (Stats.Piece(_state, main, (Slot)slot) is PieceDef piece && piece.Repair > 0) Repair(main, main, piece.Repair, piece.Id);
                foreach (var effect in main.Effects) if (effect.Kind == SupportEffect.Regen) Repair(main, main, effect.Amount, "regeneracion");
            }
            foreach (var troop in _state.Units)
                if (!troop.IsMain && troop.Troop.Repair > 0 && TroopBrain.RepairTarget(_state, troop) is Unit ally)
                    Repair(troop, ally, troop.Troop.Repair, troop.DefId);
        }

        /// <summary>Inmersión: si no ataca, los guiados no lo encuentran y prepara un torpedo. Después tiene que salir a la superficie.</summary>
        private void Submerge()
        {
            for (int p = 0; p < 2; p++)
            {
                var main = _state.MainOf(p);
                if (!Stats.CanSubmerge(main) || _plans[p].BasicAttack.HasValue || Array.Exists(_cards[p], card => card.Kind == CardKind.Attack)) continue;
                main.Effects.Add(new ActiveEffect { Kind = SupportEffect.Submerged, Amount = 1, LastTurn = _state.Turn });
                main.Effects.Add(new ActiveEffect { Kind = SupportEffect.Torpedo, Amount = Rules.TorpedoDamage, LastTurn = _state.Turn + 1 });
                Emit(EventType.EffectApplied, p, main.Id, main.Id, Rules.TorpedoDamage, "inmersion");
            }
        }

        private void ApplySupport(int p, CardDef card, Target target)
        {
            var main = _state.MainOf(p);
            var unit = main;
            switch (card.Effect)
            {
                case SupportEffect.Repair:
                    Repair(main, main, card.Amount, card.Id);
                    return;
                case SupportEffect.TroopModule:
                    unit = _state.UnitById(target.UnitId);
                    unit.MaxHp += card.Amount;
                    unit.Hp += card.Amount;
                    unit.BonusDamage++;
                    Emit(EventType.EffectApplied, p, main.Id, unit.Id, card.Amount, card.Id);
                    return;
                case SupportEffect.FieldRepair:
                    foreach (var ally in _state.Units) if (ally.Owner == p) Repair(main, ally, card.Amount, card.Id);
                    return;
                case SupportEffect.Recycle:
                    _state.Players[p].Scrap += card.Amount;
                    Emit(EventType.EffectApplied, p, main.Id, main.Id, card.Amount, card.Id);
                    Emit(EventType.ScrapGained, p, amount: card.Amount);
                    return;
                case SupportEffect.Supplies:
                    Emit(EventType.EffectApplied, p, main.Id, main.Id, card.Amount, card.Id);
                    for (int i = 0; i < card.Amount; i++) DrawCard(p);
                    return;
                case SupportEffect.Sabotage:
                case SupportEffect.Interference:
                    unit = _state.MainOf(1 - p);
                    break;
                case SupportEffect.Corrosion:
                case SupportEffect.Emp:
                    unit = _state.UnitById(target.UnitId);
                    break;
            }
            if (card.Effect == SupportEffect.Emp && Stats.IsSteady(_state, unit))
            {
                Emit(EventType.EffectResisted, p, main.Id, unit.Id, 0, card.Id);
                return;
            }
            unit.Effects.Add(new ActiveEffect { Kind = card.Effect, Amount = card.Amount, LastTurn = _state.Turn + card.Turns - 1 });
            Emit(EventType.EffectApplied, p, main.Id, unit.Id, card.Amount, card.Id);
        }

        private void DrawCard(int p)
        {
            var player = _state.Players[p];
            if (player.Hand.Count >= Rules.MaxHand || player.Deck.Count == 0) return;
            var card = player.Deck[player.Deck.Count - 1];
            player.Deck.RemoveAt(player.Deck.Count - 1);
            player.Hand.Add(card);
            Emit(EventType.CardDrawn, p, cause: card);
        }

        private void Repair(Unit source, Unit target, int amount, string cause)
        {
            amount = Math.Min(amount, target.MaxHp - target.Hp);
            if (amount <= 0) return;
            target.Hp += amount;
            Emit(EventType.Repaired, target.Owner, source.Id, target.Id, amount, cause);
        }

        // ---------- 3. Desplegar ----------

        private void Deploy()
        {
            var contested = new HashSet<Cell>();
            foreach (var (_, _, cell) in Deployments(0))
                foreach (var (_, _, other) in Deployments(1))
                    if (cell == other) contested.Add(cell);

            for (int p = 0; p < 2; p++)
                foreach (var (card, _, cell) in Deployments(p))
                {
                    if (contested.Contains(cell))
                    {
                        // La energía no se acumula, así que solo importa recuperar la carta.
                        _state.Players[p].Hand.Add(card.Id);
                        _state.Players[p].Energy += card.Energy;
                        Emit(EventType.DeployCancelled, p, cause: card.Id).To = cell;
                        continue;
                    }
                    int id = 0;
                    if (card.Kind == CardKind.Mine) _state.Mines.Add(new Mine { Owner = p, Cell = cell, CardId = card.Id });
                    else
                    {
                        var troop = _state.AddUnit(p, null, card.Troop, cell, _state.Turn);
                        troop.Hp = troop.MaxHp = Stats.TroopHp(_state, p, card.Troop);
                        id = troop.Id;
                    }
                    Emit(EventType.Deployed, p, id, cause: card.Id).To = cell;
                }
        }

        private IEnumerable<(CardDef card, int index, Cell cell)> Deployments(int p)
        {
            for (int i = 0; i < _cards[p].Length; i++)
                if (_cards[p][i].Kind == CardKind.Troop || _cards[p][i].Kind == CardKind.Mine)
                    yield return (_cards[p][i], i, _plans[p].Cards[i].Target.Cell);
        }

        // ---------- 4. Mover ----------

        private sealed class Traveler
        {
            public Unit Unit;
            public List<Cell> Path;
            public Cell Start;
            public int Budget;
            public bool Leaps, Active, Steps;
            public bool Airborne => Leaps && Unit.Steps > 0 && Active;
            public Cell Want => Path[Unit.Steps];
            /// <summary>El próximo paso solo sobrevuela la casilla.</summary>
            public bool Passing => Leaps && Unit.Steps + 1 < Budget;
        }

        private void MoveMains()
        {
            var travelers = new Traveler[2];
            for (int p = 0; p < 2; p++)
            {
                var unit = _state.MainOf(p);
                _starts[p] = unit.Cell;
                int budget = Math.Min(_plans[p].Path.Count, Stats.Move(_state, unit));
                travelers[p] = new Traveler
                {
                    Unit = unit, Path = _plans[p].Path, Start = unit.Cell, Budget = budget,
                    Leaps = Stats.Leaps(_state, unit), Active = budget > 0
                };
            }

            Traveler a = travelers[0], b = travelers[1];
            while (a.Active || b.Active)
            {
                foreach (var t in travelers) t.Steps = t.Active && (t.Passing || !BlockedByTerrainOrTroop(t.Want));
                if (a.Steps && b.Steps && !a.Passing && !b.Passing
                    && (a.Want == b.Want || (a.Want == b.Unit.Cell && b.Want == a.Unit.Cell)))
                    a.Steps = b.Steps = false;
                StopBehind(a, b);
                StopBehind(b, a);
                StopBehind(a, b);

                foreach (var t in travelers)
                {
                    if (!t.Steps) continue;
                    bool passing = t.Passing;
                    StepTo(t.Unit, t.Want);
                    if (!passing && TriggerMine(t.Unit)) t.Budget = t.Unit.Steps;
                }
                foreach (var t in travelers) if (t.Steps) Bite(t.Unit);
                foreach (var t in travelers)
                {
                    if (!t.Active) continue;
                    if (!t.Steps)
                    {
                        Emit(EventType.MoveBlocked, t.Unit.Owner, t.Unit.Id).To = t.Want;
                        if (t.Airborne) Land(t, t == a ? b : a);
                        t.Active = false;
                    }
                    else if (t.Unit.Steps >= t.Budget) t.Active = false;
                }
            }
        }

        /// <summary>Dentellada: daña una vez por turno a cada rival al que pasa pegado.</summary>
        private void Bite(Unit main)
        {
            if (!Stats.HasPassive(main, Passive.Bite)) return;
            foreach (var enemy in _state.Units)
                if (enemy.Owner != main.Owner && enemy.Cell.DistanceTo(main.Cell) <= 1 && _bitten.Add(enemy.Id))
                    Hurt(enemy, Stats.FinalDamage(Rules.BiteDamage, Stats.Defense(_state, enemy, DamageType.Ballistic), 0), main.Id, "dentellada");
        }

        /// <summary>Telaraña: el que se mueve deja un Cepo de donde salió; si ya tiene el máximo, se rompe el más viejo.</summary>
        private void LeaveWebs()
        {
            for (int p = 0; p < 2; p++)
            {
                var main = _state.MainOf(p);
                var start = _starts[p];
                if (!Stats.HasPassive(main, Passive.Web) || main.Cell == start || !_state.IsFree(start) || _state.HasMine(start) || _state.Board.IsDepot(start)) continue;
                var webs = _state.Mines.FindAll(mine => mine.Owner == p && mine.Woven);
                if (webs.Count >= Rules.WebLimit) _state.Mines.Remove(webs[0]);
                _state.Mines.Add(new Mine { Owner = p, Cell = start, CardId = Web, Woven = true });
                Emit(EventType.Deployed, p, cause: Web).To = start;
            }
        }

        /// <summary>Gravedad: acerca una casilla a cada rival cercano, después de que todos se movieron.</summary>
        private void Gravitate()
        {
            var pulls = new List<(Unit unit, Unit center, Cell to)>();
            for (int p = 0; p < 2; p++)
            {
                var main = _state.MainOf(p);
                if (!Stats.HasPassive(main, Passive.Gravity)) continue;
                foreach (var unit in _state.Units)
                {
                    int distance = unit.Cell.DistanceTo(main.Cell);
                    if (unit.Owner == p || distance < 2 || distance > Rules.GravityRange || Stats.IsSteady(_state, unit)) continue;
                    int dx = main.Cell.X - unit.Cell.X, dy = main.Cell.Y - unit.Cell.Y;
                    var across = unit.Cell.Step(dx > 0 ? Direction.East : Direction.West);
                    var along = unit.Cell.Step(dy > 0 ? Direction.North : Direction.South);
                    var first = Math.Abs(dx) >= Math.Abs(dy) ? across : along;
                    var second = first == across ? along : across;
                    if (_state.IsFree(first)) pulls.Add((unit, main, first));
                    else if (dx != 0 && dy != 0 && _state.IsFree(second)) pulls.Add((unit, main, second));
                }
            }
            foreach (var (unit, center, to) in pulls)
            {
                // Dos que irían a la misma casilla se frenan entre sí.
                if (pulls.Exists(other => other.unit != unit && other.to == to)) continue;
                Shift(unit, to, "gravedad");
            }
        }

        private void Shift(Unit unit, Cell to, string cause = null)
        {
            var e = Emit(EventType.Pushed, unit.Owner, 0, unit.Id, cause: cause);
            e.From = unit.Cell; e.To = to;
            unit.Cell = to;
            TriggerMine(unit);
        }

        private bool BlockedByTerrainOrTroop(Cell cell)
        {
            if (!_state.Board.IsOpen(cell)) return true;
            foreach (var unit in _state.Units) if (!unit.IsMain && unit.Cell == cell) return true;
            return false;
        }

        /// <summary>No se puede entrar donde el otro principal se queda quieto.</summary>
        private static void StopBehind(Traveler mover, Traveler other)
        {
            if (mover.Steps && !mover.Passing && !other.Steps && !other.Airborne && mover.Want == other.Unit.Cell) mover.Steps = false;
        }

        /// <summary>Un salto interrumpido vuelve a la última casilla libre del recorrido.</summary>
        private void Land(Traveler t, Traveler other)
        {
            for (int steps = t.Unit.Steps; steps >= 0; steps--)
            {
                var cell = steps == 0 ? t.Start : t.Path[steps - 1];
                if (BlockedByTerrainOrTroop(cell) || other.Unit.Cell == cell) continue;
                SettleAt(t.Unit, cell, steps);
                return;
            }
            // Caso extremo: el otro principal ocupó la casilla inicial. Se busca la libre más cercana.
            Cell? best = null;
            for (int y = 0; y < _state.Board.Height; y++)
                for (int x = 0; x < _state.Board.Width; x++)
                {
                    var cell = new Cell(x, y);
                    if (_state.IsFree(cell) && (best == null || cell.DistanceTo(t.Start) < best.Value.DistanceTo(t.Start))) best = cell;
                }
            SettleAt(t.Unit, best.Value, 0);
        }

        private void SettleAt(Unit unit, Cell cell, int steps)
        {
            if (unit.Cell != cell)
            {
                var e = Emit(EventType.Moved, unit.Owner, unit.Id);
                e.From = unit.Cell; e.To = cell;
            }
            unit.Cell = cell;
            unit.Steps = steps;
            TriggerMine(unit);
        }

        private void StepTo(Unit unit, Cell cell)
        {
            var e = Emit(EventType.Moved, unit.Owner, unit.Id);
            e.From = unit.Cell; e.To = cell;
            unit.Cell = cell;
            unit.Steps++;
        }

        private void MoveTroops()
        {
            var movers = new List<Unit>();
            int longest = 0;
            foreach (var unit in _state.Units)
                if (!unit.IsMain && unit.DeployedTurn < _state.Turn && Stats.Move(_state, unit) > 0)
                {
                    movers.Add(unit);
                    longest = Math.Max(longest, Stats.Move(_state, unit));
                }

            var stopped = new HashSet<int>();
            for (int step = 0; step < longest; step++)
            {
                var wants = new List<(Unit unit, Cell cell)>();
                foreach (var unit in movers)
                    if (!stopped.Contains(unit.Id) && Stats.Move(_state, unit) > step && TroopBrain.NextStep(_state, unit) is Cell cell)
                        wants.Add((unit, cell));

                foreach (var (unit, cell) in wants)
                {
                    bool rivalWants = false, allyFirst = false;
                    foreach (var (other, otherCell) in wants)
                    {
                        if (other == unit || otherCell != cell) continue;
                        if (other.Owner != unit.Owner) rivalWants = true;
                        else if (other.Id < unit.Id) allyFirst = true;
                    }
                    if (rivalWants)
                    {
                        stopped.Add(unit.Id);
                        Emit(EventType.MoveBlocked, unit.Owner, unit.Id).To = cell;
                    }
                    else if (!allyFirst)
                    {
                        StepTo(unit, cell);
                        if (TriggerMine(unit)) stopped.Add(unit.Id);
                    }
                }
            }
        }

        /// <summary>Devuelve si la mina, además, le corta el paso.</summary>
        private bool TriggerMine(Unit unit)
        {
            for (int i = 0; i < _state.Mines.Count; i++)
            {
                var mine = _state.Mines[i];
                if (mine.Cell != unit.Cell || mine.Owner == unit.Owner) continue;
                _state.Mines.RemoveAt(i);
                if (Stats.Total(_state, unit, piece => piece.MineProof ? 1 : 0) > 0)
                {
                    Emit(EventType.MineDestroyed, unit.Owner, unit.Id, cause: mine.CardId).To = mine.Cell;
                    return false;
                }
                var attack = _state.Catalog.Cards[mine.CardId].Attack;
                Emit(EventType.MineTriggered, mine.Owner, 0, unit.Id, cause: mine.CardId).To = mine.Cell;
                Hurt(unit, Stats.FinalDamage(attack.Damage, Stats.Defense(_state, unit, attack.Type), attack.Penetration), 0, mine.CardId);
                return attack.Stops;
            }
            return false;
        }

        private void Hurt(Unit unit, int amount, int sourceId, string cause)
        {
            unit.Hp -= amount;
            Emit(EventType.Damaged, unit.Owner, sourceId, unit.Id, amount, cause);
        }

        // ---------- 5. Atacar ----------

        private struct Hit
        {
            public Unit Source, Target;
            public int Amount, Push, Pull, Drain, Corrode, Slow;
            public string Cause;
            public bool Basic;
        }

        private void Attack()
        {
            var hits = new List<Hit>();
            for (int p = 0; p < 2; p++)
            {
                var main = _state.MainOf(p);
                if (_plans[p].BasicAttack.HasValue)
                    Fire(hits, main, Stats.BasicAttack(_state, main), _plans[p].BasicAttack.Value, main.Sum(SupportEffect.Overdrive) - main.Sum(SupportEffect.Sabotage) + Stats.PieceDamage(_state, main) + main.Sum(SupportEffect.Torpedo),
                        _state.Players[p].Equipped[(int)Slot.Weapon] ?? "arma_serie", true);
                bool echo = Stats.Echoes(_state, main);
                for (int i = 0; i < _cards[p].Length; i++)
                {
                    if (_cards[p][i].Kind != CardKind.Attack) continue;
                    for (int shot = echo ? 2 : 1; shot > 0; shot--) Fire(hits, main, _cards[p][i].Attack, _plans[p].Cards[i].Target, 0, _cards[p][i].Id);
                    echo = false;
                }
            }
            foreach (var troop in _state.Units)
            {
                if (troop.IsMain || troop.DeployedTurn >= _state.Turn || !(TroopBrain.AttackTarget(_state, troop) is Unit prey)) continue;
                int bonus = troop.BonusDamage + _state.MainOf(troop.Owner).Sum(SupportEffect.Rally);
                if (troop.Troop.Explodes)
                {
                    Fire(hits, troop, troop.Troop.Attack, Target.At(troop.Cell), bonus, troop.DefId);
                    _exploded.Add(troop.Id);
                }
                else if (troop.Troop.HitsAll)
                {
                    foreach (var enemy in _state.Units)
                        if (enemy.Owner != troop.Owner && Stats.CanHit(_state, troop, troop.Troop.Attack, enemy.Cell))
                            Fire(hits, troop, troop.Troop.Attack, Target.Unit(enemy.Id), bonus, troop.DefId);
                }
                else Fire(hits, troop, troop.Troop.Attack, Target.Unit(prey.Id), bonus, troop.DefId);
            }

            ApplyTrail(hits);
            foreach (var hit in hits) Hurt(hit.Target, hit.Amount, hit.Source.Id, hit.Cause);
            // Lo que vuelve al atacante sale del mismo instante: no depende de quién sobrevivió.
            foreach (var hit in hits)
            {
                foreach (var effect in hit.Target.Effects)
                    if (effect.Kind == SupportEffect.Thorns) Hurt(hit.Source, effect.Amount, hit.Target.Id, "espinas");
                for (int slot = 0; slot < 3; slot++)
                    if (Stats.Piece(_state, hit.Target, (Slot)slot) is PieceDef piece && piece.Thorns > 0) Hurt(hit.Source, piece.Thorns, hit.Target.Id, piece.Id);
            }
            foreach (int id in _exploded) _state.UnitById(id).Hp = 0;
            foreach (var hit in hits) if (hit.Drain > 0 && hit.Source.Alive) Repair(hit.Source, hit.Source, hit.Drain, hit.Cause);
            foreach (var hit in hits)
            {
                Weaken(hit, SupportEffect.Corrosion, hit.Corrode);
                Weaken(hit, SupportEffect.Emp, hit.Slow);
            }
            Reap(hits);
            ApplyPushes(hits);
            Pounce(hits);
        }

        /// <summary>Cosecha: lo que golpeó y quedó casi sin vida, cae.</summary>
        private void Reap(List<Hit> hits)
        {
            foreach (var hit in hits)
                if (Stats.HasPassive(hit.Source, Passive.Reap) && hit.Target.Alive && hit.Target.Hp <= Rules.ReapLimit)
                    Hurt(hit.Target, hit.Target.Hp, hit.Source.Id, "cosecha");
        }

        /// <summary>Zarpazo: salta al lado de lo que golpeó con el ataque básico y lo frena.</summary>
        private void Pounce(List<Hit> hits)
        {
            var jumps = new List<(Unit cat, Unit prey, Cell? to)>();
            foreach (var hit in hits)
            {
                var cat = hit.Source;
                if (!hit.Basic || !Stats.HasPassive(cat, Passive.Pounce) || !hit.Target.Alive || jumps.Exists(jump => jump.cat == cat)) continue;
                int distance = cat.Cell.DistanceTo(hit.Target.Cell);
                if (distance > Rules.PounceRange) continue;
                Cell? best = null;
                if (distance > 1)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        // El segundo jugador mira girado 180 grados, para que la arena sea simétrica.
                        var cell = hit.Target.Cell.Step(Board.Directions[(i + cat.Owner * 2) % 4]);
                        if (_state.IsFree(cell) && (best == null || cell.DistanceTo(cat.Cell) < best.Value.DistanceTo(cat.Cell))) best = cell;
                    }
                    if (best == null) continue;
                }
                jumps.Add((cat, hit.Target, best));
            }
            foreach (var (cat, prey, to) in jumps)
            {
                // Si los dos saltan uno sobre el otro, chocan a mitad de camino y ninguno avanza.
                bool clash = to != null && jumps.Exists(other => other.cat == prey && other.prey == cat && other.to != null);
                if (to != null && !clash)
                {
                    var e = Emit(EventType.Moved, cat.Owner, cat.Id, cause: "zarpazo");
                    e.From = cat.Cell; e.To = to.Value;
                    cat.Cell = to.Value;
                    TriggerMine(cat);
                }
                Weaken(new Hit { Source = cat, Target = prey, Cause = "zarpazo" }, SupportEffect.Emp, Rules.PounceSlow);
            }
        }

        /// <summary>Un arma que debilita: su efecto vale el turno siguiente.</summary>
        private void Weaken(Hit hit, SupportEffect kind, int amount)
        {
            if (amount <= 0 || !hit.Target.Alive) return;
            if (kind == SupportEffect.Emp && Stats.IsSteady(_state, hit.Target))
            {
                Emit(EventType.EffectResisted, hit.Source.Owner, hit.Source.Id, hit.Target.Id, 0, hit.Cause);
                return;
            }
            hit.Target.Effects.Add(new ActiveEffect { Kind = kind, Amount = amount, LastTurn = _state.Turn + 1 });
            Emit(EventType.EffectApplied, hit.Source.Owner, hit.Source.Id, hit.Target.Id, amount, hit.Cause);
        }

        private void Fire(List<Hit> hits, Unit source, AttackDef attack, Target target, int bonus, string cause, bool basic = false)
        {
            int damage = attack.Damage + bonus + Stats.AuraDamage(_state, source) + Stats.WeaponBonus(_state, source, attack);
            int penetration = attack.Penetration + source.Sum(SupportEffect.Penetration);
            var fired = Emit(EventType.AttackFired, source.Owner, source.Id, cause: cause);
            fired.From = source.Cell;

            int before = hits.Count;
            bool cleared = false;
            if (attack.Aim == Aim.Guided && target.UnitId == 0)
            {
                fired.To = target.Cell;
                if (Stats.CanHit(_state, source, attack, target.Cell)) DestroyMine(target.Cell);
            }
            else if (attack.Aim == Aim.Guided)
            {
                var unit = _state.UnitById(target.UnitId);
                fired.TargetId = unit.Id;
                fired.To = unit.Cell;
                if (unit.Sum(SupportEffect.Decoy) == 0 && unit.Sum(SupportEffect.Submerged) == 0 && Stats.CanHit(_state, source, attack, unit.Cell)) Strike(unit);
            }
            else if (attack.Aim == Aim.Line)
            {
                var cell = source.Cell;
                fired.To = cell;
                for (int i = 0; i < Stats.Range(_state, source, attack); i++)
                {
                    cell = cell.Step(target.Direction);
                    if (!_state.Board.Contains(cell) || (_state.Board.IsObstacle(cell) && !attack.IgnoresObstacles)) break;
                    fired.To = cell;
                    StrikeCell(cell);
                }
            }
            else
            {
                fired.To = target.Cell;
                if (Stats.CanHit(_state, source, attack, target.Cell))
                {
                    StrikeCell(target.Cell);
                    if (attack.Aim == Aim.Cross)
                        foreach (var direction in Board.Directions) StrikeCell(target.Cell.Step(direction));
                }
            }
            if (hits.Count == before && !cleared)
            {
                var missed = Emit(EventType.AttackMissed, source.Owner, source.Id, fired.TargetId, source.Cell.DistanceTo(fired.To), cause);
                missed.To = fired.To;
                missed.Reach = Stats.FullRange(_state, source, attack);
                missed.Reason = WhyMissed(source, attack, target, fired.To);
            }

            void StrikeCell(Cell cell)
            {
                var unit = _state.UnitAt(cell);
                if (unit != null && unit.Owner != source.Owner) Strike(unit);
                DestroyMine(cell);
            }

            // Una mina rival alcanzada por un disparo explota sin dañar a nadie.
            void DestroyMine(Cell cell)
            {
                if (_state.Mines.RemoveAll(mine => mine.Cell == cell && mine.Owner != source.Owner) == 0) return;
                cleared = true;
                Emit(EventType.MineDestroyed, source.Owner, source.Id, cause: cause).To = cell;
            }

            void Strike(Unit unit) => hits.Add(new Hit
            {
                Source = source, Target = unit, Push = attack.Push, Pull = attack.Pull, Drain = attack.Drain, Corrode = attack.Corrode, Slow = attack.Slow, Cause = cause, Basic = basic,
                Amount = Stats.FinalDamage(damage + Stats.PassiveDamage(_state, source, unit.Cell) + (unit.Hp * 2 <= unit.MaxHp ? attack.Finisher : 0), Stats.Defense(_state, unit, attack.Type), penetration)
            });
        }

        private MissReason WhyMissed(Unit source, AttackDef attack, Target target, Cell aimed)
        {
            if (attack.Aim == Aim.Line) return MissReason.Empty;
            bool atUnit = attack.Aim == Aim.Guided && target.UnitId != 0;
            if (atUnit && _state.UnitById(target.UnitId).Sum(SupportEffect.Decoy) > 0) return MissReason.Decoy;
            if (atUnit && _state.UnitById(target.UnitId).Sum(SupportEffect.Submerged) > 0) return MissReason.Submerged;
            int distance = source.Cell.DistanceTo(aimed);
            if (distance > Stats.FullRange(_state, source, attack)) return MissReason.OutOfRange;
            if (distance > Stats.Range(_state, source, attack)) return MissReason.Interference;
            if (!Stats.CanHit(_state, source, attack, aimed)) return MissReason.Obstacle;
            return attack.Aim == Aim.Guided ? MissReason.MineGone : MissReason.Empty;
        }

        /// <summary>Estela y las piezas que absorben reducen el golpe más fuerte.</summary>
        private void ApplyTrail(List<Hit> hits)
        {
            for (int p = 0; p < 2; p++)
            {
                var main = _state.MainOf(p);
                int reduction = (Stats.IsTrailing(_state, main) ? Rules.TrailReduction : 0) + Stats.Total(_state, main, piece => piece.Soak);
                if (reduction == 0) continue;
                int strongest = -1;
                for (int i = 0; i < hits.Count; i++)
                    if (hits[i].Target == main && (strongest < 0 || hits[i].Amount > hits[strongest].Amount)) strongest = i;
                if (strongest < 0) continue;
                var hit = hits[strongest];
                hit.Amount = Math.Max(1, hit.Amount - reduction);
                hits[strongest] = hit;
            }
        }

        private void ApplyPushes(List<Hit> hits)
        {
            // La dirección se fija antes de empujar; los empujes de ambos jugadores van a la par, de a una casilla.
            var pushes = new List<(Unit unit, Direction direction)>[]
                { new List<(Unit, Direction)>(), new List<(Unit, Direction)>() };
            foreach (var hit in hits)
            {
                for (int i = 0; i < hit.Push; i++) pushes[hit.Source.Owner].Add((hit.Target, Toward(hit.Source.Cell, hit.Target.Cell)));
                for (int i = 0; i < hit.Pull; i++) pushes[hit.Source.Owner].Add((hit.Target, Toward(hit.Target.Cell, hit.Source.Cell)));
            }

            for (int i = 0; i < Math.Max(pushes[0].Count, pushes[1].Count); i++)
            {
                var moves = new List<(Unit unit, Cell to)>();
                foreach (var list in pushes)
                {
                    if (i >= list.Count || Stats.IsSteady(_state, list[i].unit)) continue;
                    var to = list[i].unit.Cell.Step(list[i].direction);
                    if (_state.IsFree(to)) moves.Add((list[i].unit, to));
                }
                if (moves.Count == 2 && moves[0].to == moves[1].to) continue;
                foreach (var (unit, to) in moves)
                {
                    Shift(unit, to);
                }
            }
        }

        private static Direction Toward(Cell from, Cell to)
        {
            if (to.X != from.X) return to.X > from.X ? Direction.East : Direction.West;
            return to.Y > from.Y ? Direction.North : Direction.South;
        }

        // ---------- 6. Cierre ----------

        /// <summary>Renacer: la primera vez que cae vuelve con poca vida y quema a los rivales pegados.</summary>
        private void Rebirth()
        {
            while (true)
            {
                // Primero vuelven todos y después queman: no depende de quién va primero.
                var risen = _state.Units.FindAll(unit => !unit.Alive && !unit.Reborn && Stats.HasPassive(unit, Passive.Rebirth));
                if (risen.Count == 0) return;
                foreach (var unit in risen)
                {
                    unit.Hp = Rules.RebirthHp;
                    unit.Reborn = true;
                    Emit(EventType.Reborn, unit.Owner, unit.Id, unit.Id, Rules.RebirthHp, "renacer");
                }
                foreach (var unit in risen)
                    foreach (var enemy in _state.Units)
                        if (enemy.Owner != unit.Owner && enemy.Cell.DistanceTo(unit.Cell) == 1)
                            Hurt(enemy, Stats.FinalDamage(Rules.RebirthDamage, Stats.Defense(_state, enemy, DamageType.Energy), 0), unit.Id, "renacer");
            }
        }

        private void Close()
        {
            Unit first = _state.MainOf(0), second = _state.MainOf(1);
            if (_state.Turn >= Rules.OverloadTurn)
            {
                int amount = Rules.OverloadStep * (_state.Turn - Rules.OverloadTurn + 1);
                foreach (var main in new[] { first, second })
                {
                    main.Hp -= amount;
                    Emit(EventType.Overload, main.Owner, 0, main.Id, amount);
                }
            }

            Rebirth();
            var income = new[] { Rules.ScrapPerTurn, Rules.ScrapPerTurn };
            int fallen = 0;
            foreach (var unit in _state.Units)
            {
                if (unit.Alive) continue;
                fallen++;
                Emit(EventType.Destroyed, unit.Owner, unit.Id, cause: unit.DefId, amount: _exploded.Contains(unit.Id) ? 1 : 0).To = unit.Cell;
                if (!unit.IsMain && !_exploded.Contains(unit.Id)) income[1 - unit.Owner] += Rules.ScrapPerKill;
            }

            foreach (var main in new[] { first, second })
                if (main.Alive && Stats.HasPassive(main, Passive.Reap)) Repair(main, main, fallen * Rules.ReapRepair, "cosecha");

            if (!first.Alive || !second.Alive)
            {
                // Los principales quedan en el estado para que la vista muestre el final.
                _state.Units.RemoveAll(unit => !unit.IsMain && !unit.Alive);
                if (first.Alive) _state.Outcome = Outcome.Player0Wins;
                else if (second.Alive) _state.Outcome = Outcome.Player1Wins;
                else if (first.Hp == second.Hp) _state.Outcome = Outcome.Draw;
                else _state.Outcome = first.Hp > second.Hp ? Outcome.Player0Wins : Outcome.Player1Wins;
                Emit(EventType.MatchEnded, cause: _state.Outcome.ToString());
                return;
            }
            _state.Units.RemoveAll(unit => !unit.Alive);

            foreach (var depot in _state.Board.Depots)
                if (_state.UnitAt(depot) is Unit holder)
                {
                    income[holder.Owner] += Rules.ScrapPerDepot;
                    Emit(EventType.DepotControlled, holder.Owner, holder.Id).To = depot;
                }

            foreach (var unit in _state.Units) unit.Effects.RemoveAll(effect => effect.LastTurn <= _state.Turn);
            _state.Turn++;
            for (int p = 0; p < 2; p++)
            {
                var player = _state.Players[p];
                int extra = 0;
                foreach (var unit in _state.Units) if (!unit.IsMain && unit.Owner == p) extra += unit.Troop.Energy;
                extra += Stats.Total(_state, _state.MainOf(p), piece => piece.Energy);
                income[p] += Stats.Total(_state, _state.MainOf(p), piece => piece.Income);
                player.Scrap += income[p];
                Emit(EventType.ScrapGained, p, amount: income[p]);
                player.Energy = Math.Min(Rules.MaxEnergy, Rules.StartEnergy + _state.Turn - 1 + extra);
                DrawCard(p);
            }
        }
    }
}
