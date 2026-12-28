using System;
using System.Collections.Generic;
using CardGame.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Interfaz de la partida. Avisa lo que toca el jugador mediante eventos; no guarda reglas.</summary>
    public sealed class MatchHud
    {
        /// <summary>Alto de la franja superior, en píxeles de interfaz.</summary>
        private const int TopBar = 60;

        public event Action<int> CardClicked;
        public event Action<string> PieceClicked;
        public event Action AttackClicked, ClearClicked, ConfirmClicked, MulliganClicked, ThreatsClicked, SpeedClicked, HelpClicked, MenuClicked;

        public readonly VisualElement Root = Ui.Layer();
        private readonly VisualElement _overlay = Ui.Layer(), _mine, _rival, _hand, _actions, _phases;
        private readonly Label _turn, _prompt;
        private readonly ScrollView _log = new ScrollView();
        private readonly Button _speed;
        private readonly VisualElement _tip;
        private readonly Dictionary<int, VisualElement> _tags = new Dictionary<int, VisualElement>();

        public MatchHud()
        {
            Root.Add(_overlay);

            var top = Ui.Box(Palette.Panel, 10, true).Size(height: TopBar);
            top.style.position = Position.Absolute;
            top.style.left = top.style.right = top.style.top = 0;
            top.style.alignItems = Align.Center;
            top.style.justifyContent = Justify.SpaceBetween;
            _turn = Ui.Text("", 24, bold: true).Size(180);
            _phases = Ui.Box(row: true);
            _speed = Ui.Button("x1", () => SpeedClicked?.Invoke());
            top.With(_turn, _phases, Ui.Box(row: true).With(_speed, Ui.Button("Cómo se juega", () => HelpClicked?.Invoke()), Ui.Button("Salir", () => MenuClicked?.Invoke())));

            _mine = Side(true);
            _rival = Side(false);
            _log.style.flexGrow = 1;
            _log.style.flexShrink = 1;
            _log.style.flexBasis = 0;
            _log.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            _log.style.marginTop = 10;

            var bottom = Ui.Box();
            bottom.pickingMode = PickingMode.Ignore;
            bottom.style.position = Position.Absolute;
            bottom.style.left = 370;
            bottom.style.right = 370;
            bottom.style.bottom = 10;
            bottom.style.alignItems = Align.Center;
            _prompt = Ui.Text("", 20, bold: true);
            _prompt.style.backgroundColor = new Color(0.04f, 0.06f, 0.09f, 0.85f);
            _prompt.style.unityTextAlign = TextAnchor.MiddleCenter;
            _prompt.Pad(8).Round(6);
            _actions = Ui.Box(row: true);
            _hand = Ui.Box(row: true);
            _hand.pickingMode = _actions.pickingMode = PickingMode.Ignore;
            _hand.style.justifyContent = Justify.Center;
            bottom.With(_prompt, _actions, _hand);

            _tip = Ui.Box(Palette.Panel, 10).Round(6).Border(Palette.Line, 1).Size(280);
            _tip.pickingMode = PickingMode.Ignore;
            _tip.style.position = Position.Absolute;
            _tip.style.display = DisplayStyle.None;
            Root.With(top, _mine, _rival, bottom, _tip);
        }

        private static VisualElement Side(bool left)
        {
            var side = Ui.Box(Palette.Panel, 14).Size(350);
            side.style.position = Position.Absolute;
            side.style.top = 68;
            side.style.bottom = 8;
            if (left) side.style.left = 8; else side.style.right = 8;
            return side.Round(8);
        }

        // ---------- Actualización ----------

        public void Refresh(MatchState state, Planner planner, int viewer, int? selectedCard, bool aimingBasic, bool canMulligan, bool threats)
        {
            bool planning = planner != null;
            _turn.text = "Turno " + state.Turn;
            _mine.Clear();
            _rival.Clear();
            Robot(_mine, state, viewer, planner);
            Robot(_rival, state, 1 - viewer, null);
            Hangar(state, viewer, planner);
            _rival.With(Ui.Text("Registro", 18, Palette.Muted, true).Gap(14), _log);

            _hand.Clear();
            var hand = state.Players[viewer].Hand;
            for (int i = 0; i < hand.Count; i++) _hand.Add(CardFace(state, planner, i, selectedCard == i, hand.Count));

            _actions.Clear();
            if (!planning) return;
            var energy = Ui.Text($"Energía {planner.EnergyLeft}/{planner.Own.Energy}", 22, Palette.Mine, true);
            energy.style.alignSelf = Align.Center;
            energy.style.marginRight = 12;
            _actions.With(energy, Ui.Button(aimingBasic ? "Elegí el objetivo…" : "Ataque: " + TargetName(state, planner.Weapon, planner.Plan.BasicAttack),
                () => AttackClicked?.Invoke(), aimingBasic ? Palette.Area : (Color?)null));
            if (canMulligan) _actions.Add(Ui.Button("Cambiar mano", () => MulliganClicked?.Invoke()));
            _actions.With(Ui.Button(threats ? "Ocultar amenazas" : "Ver amenazas", () => ThreatsClicked?.Invoke()),
                Ui.Button("Limpiar", () => ClearClicked?.Invoke()), Ui.Button("Resolver turno", () => ConfirmClicked?.Invoke(), Palette.Good));
        }

        private static void Robot(VisualElement panel, MatchState state, int p, Planner planner)
        {
            var unit = state.MainOf(p);
            var player = state.Players[p];
            var color = Palette.Of(p);
            string stats = $"Armadura {Stats.Defense(state, unit, DamageType.Ballistic)} · Escudo {Stats.Defense(state, unit, DamageType.Energy)} · Mov {Stats.Move(state, unit)}";
            panel.With(Ui.Text(unit.Main.Name + (planner == null && p != 0 ? " (rival)" : ""), 24, color, true),
                Ui.Text($"Vida {Mathf.Max(0, unit.Hp)}/{unit.MaxHp}", 18).Gap(4), Ui.Bar(unit.Hp / (float)unit.MaxHp, color, 12).Gap(4),
                Ui.Text(stats, 16, Palette.Muted).Gap(6), Ui.Text(Texts.Passive(unit.Main, state.Catalog.Rules), 15, Palette.Muted).Gap(4));

            var effects = new List<string>();
            foreach (var e in unit.Effects) effects.Add(EffectName(e));
            if (effects.Count > 0) panel.Add(Ui.Text("Activo: " + string.Join(", ", effects), 15, Palette.Energy).Gap(4));

            int scrap = planner?.ScrapLeft ?? player.Scrap;
            panel.Add(Ui.Text($"Chatarra {scrap}" + (p == 0 ? "" : $" · Energía {player.Energy} · Mano {player.Hand.Count}"), 18, Palette.Scrap, true).Gap(8));

            for (int i = 0; i < 3; i++)
            {
                var id = player.Equipped[i];
                bool changing = planner?.Plan.BuyPiece != null && state.Catalog.Pieces[planner.Plan.BuyPiece].Slot == (Slot)i;
                if (changing) id = planner.Plan.BuyPiece;
                var piece = id == null ? null : state.Catalog.Pieces[id];
                string detail = piece != null ? Texts.Piece(piece) : i == 0 ? Texts.Attack(state.Catalog.StockWeapon).Replace("\n", " · ") : "Sin bonos";
                var row = Ui.Box(Palette.PanelLight, 6).Round(5).Gap(5).Border(changing ? Palette.Good : Palette.Line, 1);
                if (piece != null) row.Help(piece.Name, Details.Piece(piece));
                else if (i == 0) row.Help("Arma de serie", Details.StockWeapon(state.Catalog.StockWeapon));
                panel.Add(row.With(Ui.Text($"{Texts.Slot((Slot)i)}: {piece?.Name ?? (i == 1 ? "ninguna" : "de serie")}", 16, bold: true), Ui.Text(detail, 14, Palette.Muted)));
            }
        }

        private static string EffectName(ActiveEffect e)
        {
            switch (e.Kind)
            {
                case SupportEffect.Overdrive: return $"Sobremarcha +{e.Amount}";
                case SupportEffect.Corrosion: return $"Corrosión -{e.Amount}";
                default: return e.Kind.ToString();
            }
        }

        private void Hangar(MatchState state, int viewer, Planner planner)
        {
            _mine.Add(Ui.Text("Hangar: tocá para comprar", 18, Palette.Muted, true).Gap(12));
            foreach (var id in state.Players[viewer].Hangar)
            {
                var piece = state.Catalog.Pieces[id];
                int cost = PlanValidator.NetCost(state, viewer, piece);
                bool chosen = planner?.Plan.BuyPiece == id, affordable = cost <= state.Players[viewer].Scrap;
                var row = Ui.Box(chosen ? Palette.Reach : Palette.PanelLight, 6).Round(5).Gap(5).Border(chosen ? Palette.Good : Palette.Line, 1);
                var head = Ui.Box(row: true).With(Ui.Text(piece.Name, 16, bold: true), Ui.Text(cost.ToString(), 18, Palette.Scrap, true));
                head.style.justifyContent = Justify.SpaceBetween;
                head.pickingMode = PickingMode.Ignore;
                row.With(head, Ui.Text($"{Texts.Slot(piece.Slot)} · {Texts.Piece(piece)}", 14, Palette.Muted));
                row.Help(piece.Name, Details.Piece(piece));
                row.style.opacity = affordable || chosen ? 1 : 0.45f;
                if (planner != null) row.RegisterCallback<ClickEvent>(_ => PieceClicked?.Invoke(id));
                _mine.Add(row);
            }
        }

        /// <summary>Costo, tipo, nombre y efecto de una carta.</summary>
        public static void FillCard(VisualElement face, CardDef card)
        {
            var band = card.Kind == CardKind.Troop ? Palette.Good : card.Attack != null ? Palette.Of(card.Attack.Type) : Palette.Mine;
            var head = Ui.Box(row: true).With(Ui.Text(card.Energy.ToString(), 24, Palette.Mine, true), Ui.Text(Texts.Kind(card), 14, band));
            head.style.justifyContent = Justify.SpaceBetween;
            head.pickingMode = PickingMode.Ignore;
            face.With(head, Ui.Text(card.Name, 17, bold: true), Ui.Text(Texts.Card(card), 14, Palette.Muted).Gap(6));
        }

        private VisualElement CardFace(MatchState state, Planner planner, int index, bool selected, int count)
        {
            var card = state.Catalog.Cards[state.Players[0].Hand[index]];
            bool planned = planner != null && planner.IsPlanned(index);
            bool affordable = planned || (planner != null && card.Energy <= planner.EnergyLeft);
            var face = Ui.Box(planned ? Palette.Reach : Palette.Panel, 8).Round(8).Border(selected ? Palette.Area : planned ? Palette.Good : Palette.Line, selected || planned ? 3 : 1);
            face.Size(count > 6 ? 140 : 160, 196);
            face.style.marginLeft = face.style.marginRight = 4;
            face.style.opacity = affordable ? 1 : 0.5f;
            FillCard(face, card);
            face.name = "mano-" + index;
            face.Help(card.Name, Details.Card(card, state.Catalog.Rules), true);
            if (planned && Planner.NeedsTarget(card))
            {
                var play = planner.Plan.Cards.Find(x => x.HandIndex == index);
                var goal = Ui.Text("→ " + CardTargetName(state, card, play.Target), 15, Palette.Good, true);
                goal.style.marginTop = StyleKeyword.Auto;
                face.Add(goal);
            }
            if (planner != null) face.RegisterCallback<ClickEvent>(_ => CardClicked?.Invoke(index));
            return face;
        }

        private static string CardTargetName(MatchState state, CardDef card, Target target)
        {
            if (card.Kind == CardKind.Attack) return TargetName(state, card.Attack, target);
            return card.Kind == CardKind.Support ? UnitName(state, target.UnitId) : target.Cell.ToString();
        }

        private static string TargetName(MatchState state, AttackDef attack, Target? target)
        {
            if (target == null) return "ninguno";
            if (attack.Aim == Aim.Guided) return target.Value.UnitId == 0 ? "mina " + target.Value.Cell : UnitName(state, target.Value.UnitId);
            if (attack.Aim != Aim.Line) return target.Value.Cell.ToString();
            return new[] { "arriba", "derecha", "abajo", "izquierda" }[(int)target.Value.Direction];
        }

        private static string UnitName(MatchState state, int id)
        {
            var unit = state.UnitById(id);
            return unit == null ? "?" : unit.IsMain ? unit.Main.Name : unit.Troop.Name;
        }

        public void Prompt(string text, bool error = false)
        {
            _prompt.text = text;
            _prompt.style.color = error ? Palette.Bad : Palette.Text;
            _prompt.style.display = string.IsNullOrEmpty(text) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void SetPhase(int active)
        {
            _phases.Clear();
            for (int i = 0; i < Texts.Phases.Length; i++)
            {
                var chip = Ui.Text($"{i + 1}. {Texts.Phases[i]}", 17, i == active ? Palette.Background : Palette.Muted, i == active).Pad(6).Round(5).Gap(0, 6);
                if (i == active) chip.style.backgroundColor = Palette.Scrap;
                _phases.Add(chip);
            }
        }

        public void SetSpeed(int speed) => _speed.text = "Velocidad x" + speed;

        public void Log(string line, Color? color = null)
        {
            var label = Ui.Text(line, 15, color ?? Palette.Muted).Gap(3);
            _log.Add(label);
            _log.schedule.Execute(() => { if (label.panel != null) _log.ScrollTo(label); });
        }

        public void Tip(Vector2? at, string title = null, string body = null)
        {
            _tip.style.display = at.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!at.HasValue) return;
            _tip.Clear();
            _tip.With(Ui.Text(title, 18, bold: true), Ui.Text(body, 15, Palette.Muted).Gap(4));
            _tip.style.left = at.Value.x + 24;
            _tip.style.top = at.Value.y + 12;
        }

        // ---------- Sobre el tablero ----------

        /// <summary>Barras de vida que siguen a las unidades.</summary>
        public void TrackUnits(IEnumerable<UnitView> units, Camera camera)
        {
            if (Root.panel == null) return;
            var seen = new HashSet<int>();
            foreach (var unit in units)
            {
                seen.Add(unit.Id);
                if (!_tags.TryGetValue(unit.Id, out var tag))
                {
                    tag = Ui.Box().Size(unit.IsMain ? 110 : 70);
                    tag.name = "vida-" + unit.Id;
                    tag.pickingMode = PickingMode.Ignore;
                    tag.style.position = Position.Absolute;
                    tag.style.alignItems = Align.Center;
                    _tags[unit.Id] = tag;
                    _overlay.Add(tag);
                }
                tag.Clear();
                var bar = Ui.Bar(unit.Hp / (float)unit.MaxHp, Palette.Of(unit.Owner), 8);
                bar.style.width = Length.Percent(100);
                tag.With(Ui.Text(Mathf.Max(0, unit.Hp).ToString(), unit.IsMain ? 22 : 16, bold: true), bar);
                var point = Project(unit.Root.position + Vector3.up * unit.Height, camera);
                tag.style.left = point.x - (unit.IsMain ? 55 : 35);
                // En la última fila la cabeza queda bajo la franja superior: la barra baja hasta verse.
                tag.style.top = Mathf.Max(point.y - 40, TopBar + 4);
            }
            foreach (int id in new List<int>(_tags.Keys))
                if (!seen.Contains(id))
                {
                    _tags[id].RemoveFromHierarchy();
                    _tags.Remove(id);
                }
        }

        /// <summary>Número que sube y se borra.</summary>
        public void Float(string text, Color color, Vector3 world, Camera camera, float seconds)
        {
            if (Root.panel == null) return;
            var label = Ui.Text(text, 34, color, true);
            label.style.position = Position.Absolute;
            var point = Project(world, camera);
            label.style.left = point.x + UnityEngine.Random.Range(-30, 20);
            _overlay.Add(label);
            float start = Time.time;
            label.schedule.Execute(() =>
            {
                float t = (Time.time - start) / seconds;
                label.style.top = Mathf.Max(point.y - 60, TopBar + 54) - 50 * t;
                label.style.opacity = 1 - t * t;
                if (t >= 1) label.RemoveFromHierarchy();
            }).Every(16).Until(() => label.parent == null);
        }

        private Vector2 Project(Vector3 world, Camera camera) => RuntimePanelUtils.CameraTransformWorldToPanel(Root.panel, world, camera);
    }
}
