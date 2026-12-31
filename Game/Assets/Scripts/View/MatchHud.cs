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
        public event Action AttackClicked, ClearClicked, ConfirmClicked, MulliganClicked, ThreatsClicked, SpeedClicked, HelpClicked, OptionsClicked, MenuClicked, DiveClicked;

        public readonly VisualElement Root = Ui.Layer();
        private readonly VisualElement _overlay = Ui.Layer(), _mine, _rival, _hand, _actions, _phases;
        private readonly Label _turn, _prompt;
        private readonly ScrollView _log = Ui.Scroll();
        private readonly Button _speed;
        private readonly VisualElement _tip;
        private readonly Dictionary<int, Tag> _tags = new Dictionary<int, Tag>();
        private readonly LifeBar[] _lifeBars = new LifeBar[2];
        private readonly Label[] _lifeTexts = new Label[2];
        private readonly Portraits _portraits;
        private readonly Shortcuts _keys;
        private bool _deal;
        private int _phase = int.MinValue;

        /// <summary>Vida que flota sobre una unidad.</summary>
        private sealed class Tag
        {
            public VisualElement Root;
            public Label Number;
            public LifeBar Bar;
            public int Hp = int.MinValue;
        }

        public MatchHud(Portraits portraits, Shortcuts keys)
        {
            _portraits = portraits;
            _keys = keys;
            Root.Add(_overlay);

            var top = Ui.Box(new Color(Palette.Panel.r, Palette.Panel.g, Palette.Panel.b, 0.94f), row: true).At(0, 0, 0).Size(height: TopBar);
            top.style.paddingLeft = top.style.paddingRight = 16;
            top.style.alignItems = Align.Center;
            top.style.justifyContent = Justify.SpaceBetween;
            top.style.borderBottomColor = Palette.Line;
            top.style.borderBottomWidth = 1;
            _turn = Ui.Text("", 26, bold: true).Size(334);
            _phases = Ui.Row();
            _speed = Ui.Button("x1", () => SpeedClicked?.Invoke(), icon: Icon.Speed, size: Ui.Body);
            var menu = Ui.Row(_speed, Ui.Button("Cómo se juega", () => HelpClicked?.Invoke(), size: Ui.Body), Ui.Button("Opciones", () => OptionsClicked?.Invoke(), size: Ui.Body), Ui.Button("Salir", () => MenuClicked?.Invoke(), size: Ui.Body));
            foreach (var button in menu.Children()) button.focusable = false;
            top.With(_turn, _phases, menu);

            _mine = Side(true);
            _rival = Side(false);
            _log.style.flexBasis = 0;
            _log.style.marginTop = 6;
            _log.Add(Ui.Text("Acá vas a ver qué pasó en cada turno.", Ui.Small, Palette.Muted));

            var bottom = Ui.Box().At(370, right: 370, bottom: 10);
            bottom.pickingMode = PickingMode.Ignore;
            bottom.style.alignItems = Align.Center;
            _prompt = Ui.Text("", 20, bold: true);
            _prompt.style.unityTextAlign = TextAnchor.MiddleCenter;
            _prompt.style.paddingLeft = _prompt.style.paddingRight = 20;
            _prompt.style.paddingTop = _prompt.style.paddingBottom = 7;
            _prompt.Skin(new Color(0.04f, 0.06f, 0.09f, 0.9f), Palette.Line);
            _actions = Ui.Row();
            _hand = Ui.Row();
            _hand.style.justifyContent = Justify.Center;
            bottom.With(_prompt, _actions, _hand);

            _tip = Ui.Box(padding: 14).At().Size(300).Skin(Palette.Panel, Palette.Mine);
            _tip.pickingMode = PickingMode.Ignore;
            _tip.style.display = DisplayStyle.None;
            Root.With(top, _mine, _rival, bottom, _tip);
        }

        private static VisualElement Side(bool left)
        {
            var side = Ui.Box(padding: 14).At(left ? 8 : (float?)null, TopBar + 8, left ? (float?)null : 8, 8).Size(350);
            return side.Skin(new Color(Palette.Panel.r, Palette.Panel.g, Palette.Panel.b, 0.94f), cut: 16, accent: Palette.Of(left ? 0 : 1));
        }

        /// <summary>Hay un cartel abierto encima: el teclado no debe mover la partida.</summary>
        public bool Blocked => Root.parent?.Q("dialogo") != null;

        // ---------- Actualización ----------

        public void Refresh(MatchState state, Planner planner, int viewer, int? selectedCard, bool aimingBasic, bool canMulligan, bool threats)
        {
            bool planning = planner != null;
            _turn.text = $"Turno {state.Turn} · {state.Board.Name}";
            _mine.Clear();
            _rival.Clear();
            Robot(_mine, state, viewer, planner);
            Robot(_rival, state, 1 - viewer, null);
            Hangar(state, viewer, planner);
            _rival.With(Ui.Text("Registro", Ui.Strong, Palette.Muted, true).Gap(12), _log);

            _hand.Clear();
            var hand = state.Players[viewer].Hand;
            for (int i = 0; i < hand.Count; i++)
            {
                var face = HandCard(state, planner, i, selectedCard == i, hand.Count);
                if (_deal) face.Appear(i * 45, face.style.opacity.value);
                _hand.Add(face);
            }
            _deal = false;

            _actions.Clear();
            if (!planning) return;
            int left = planner.EnergyLeft, total = planner.Own.Energy;
            var pips = Ui.Row().Gap(2);
            for (int i = 0; i < total; i++) pips.Add(Pip(i < left));
            var energy = Ui.Box().With(Ui.Text($"Energía {left}/{total}", 20, Palette.Mine, true), pips);
            energy.pickingMode = PickingMode.Ignore;
            energy.style.marginRight = 12;
            energy.style.minWidth = 136;
            // Con los dos botones que no están siempre, la fila entra solo sin íconos.
            bool dives = Stats.CanSubmerge(planner.Main), tight = dives && canMulligan;
            Icon Look(Icon icon) => tight ? Icon.None : icon;
            VisualElement Named(VisualElement button, string name) { button.name = name; return button; }
            _actions.With(energy, Named(Ui.Button(aimingBasic ? "Elegí el objetivo…" : "Ataque: " + TargetName(state, planner.Weapon, planner.Plan.BasicAttack),
                () => AttackClicked?.Invoke(), aimingBasic ? Palette.Area : (Color?)null, Ui.Body, Look(Icon.Target), Shortcuts.Label(_keys.Attack)), "atacar"));
            if (dives) _actions.Add(Ui.Button(planner.Diving ? "Salir a flote" : "Sumergirse", () => DiveClicked?.Invoke(), planner.Diving ? Palette.Good : (Color?)null, Ui.Body, Look(Icon.Shield)));
            if (canMulligan) _actions.Add(Ui.Button(tight ? "Otra mano" : "Cambiar mano", () => MulliganClicked?.Invoke(), size: Ui.Body, icon: Look(Icon.Cards)));
            _actions.With(Named(Ui.Button(threats ? "Ocultar" : "Amenazas", () => ThreatsClicked?.Invoke(), threats ? Palette.Rival : (Color?)null, Ui.Body, Look(Icon.Threat), Shortcuts.Label(_keys.Threats)), "amenazas"),
                Ui.Button("Limpiar", () => ClearClicked?.Invoke(), size: Ui.Body, icon: Look(Icon.Clear), key: Shortcuts.Label(_keys.Clear)),
                Named(Ui.Button("Resolver turno", () => ConfirmClicked?.Invoke(), Palette.Good, 20, Icon.Check, Shortcuts.Label(_keys.Resolve)), "resolver"));
            // El teclado se maneja con atajos: con foco, la barra espaciadora apretaría dos cosas a la vez.
            foreach (var button in _actions.Children()) button.focusable = false;
        }

        /// <summary>Punto de energía: lleno si queda, vacío si ya se gastó.</summary>
        private static VisualElement Pip(bool full)
        {
            var pip = new VisualElement { pickingMode = PickingMode.Ignore }.Size(12, 12).Border(Palette.Mine, 2);
            pip.style.backgroundColor = full ? Palette.Mine : Color.clear;
            pip.style.marginRight = 5;
            pip.style.rotate = new Rotate(45);
            pip.style.marginTop = 4;
            pip.style.marginLeft = 2;
            return pip;
        }

        private void Robot(VisualElement panel, MatchState state, int p, Planner planner)
        {
            var unit = state.MainOf(p);
            var player = state.Players[p];
            var color = Palette.Of(p);

            _lifeTexts[p] = Ui.Text("", Ui.Key, bold: true);
            _lifeBars[p] = new LifeBar(color, 14);
            _lifeBars[p].Gap(8);
            var names = Ui.Box().Gap(0, 12).With(Ui.Row(new IconView(p == 0 ? Icon.You : Icon.Enemy, Ui.Small, color), Ui.Text(p == 0 ? "Tu robot" : "Rival", Ui.Small, color, true).Gap(0, 6)),
                Ui.Text(unit.Main.Name, 26, bold: true), Ui.Row(new IconView(Icon.Life, Ui.Strong, color), _lifeTexts[p].Gap(0, 8)));
            panel.With(Ui.Row(_portraits.View(unit.Main.Id, p, 92, 92).Border(color, 1), names), _lifeBars[p]);
            SetLife(p, unit.Hp, unit.MaxHp);

            var stats = Ui.Row(Ui.Stat(Icon.Armor, Stats.Defense(state, unit, DamageType.Ballistic).ToString(), Palette.Ballistic, 20, "Armadura"),
                Ui.Stat(Icon.Shield, Stats.Defense(state, unit, DamageType.Energy).ToString(), Palette.Energy, 20, "Escudo"),
                Ui.Stat(Icon.Move, Stats.Move(state, unit).ToString(), Palette.Good, 20, "Mov")).Gap(10);
            stats.style.justifyContent = Justify.SpaceBetween;
            panel.With(stats, Ui.Text(Texts.Passive(unit.Main, state.Catalog.Rules), Ui.Small, Palette.Muted).Gap(6));
            var status = Texts.Status(state, unit);
            if (status != null) panel.Add(Ui.Text(status, 15, color, true).Gap(4));

            var effects = new List<string>();
            foreach (var e in unit.Effects) effects.Add(EffectName(e));
            if (effects.Count > 0) panel.Add(Ui.Row(new IconView(Icon.Pulse, Ui.Body, Palette.Text), Ui.Text(string.Join(", ", effects), 15, Palette.Text, true).Gap(0, 6)).Gap(4));

            int scrap = planner?.ScrapLeft ?? player.Scrap;
            var resources = Ui.Row(Ui.Stat(Icon.Scrap, scrap.ToString(), Palette.Scrap, Ui.Title, "Chatarra")).Gap(10);
            if (p != 0) resources.With(Ui.Stat(Icon.Energy, player.Energy.ToString(), Palette.Rival, Ui.Title, "Energía"), Ui.Stat(Icon.Cards, player.Hand.Count.ToString(), Palette.Text, Ui.Title, "Mano"));
            resources.style.justifyContent = Justify.SpaceBetween;
            panel.Add(resources);

            for (int i = 0; i < 3; i++)
            {
                var id = player.Equipped[i];
                bool changing = false;
                if (planner != null)
                    foreach (var bought in planner.Plan.Purchases())
                        if (state.Catalog.Pieces[bought].Slot == (Slot)i) { changing = true; id = bought; }
                var piece = id == null ? null : state.Catalog.Pieces[id];
                string detail = piece != null ? Texts.Piece(piece) : i == 0 ? Texts.Attack(state.Catalog.StockWeapon).Replace("\n", " · ") : "Sin bonos";
                int level = player.LevelOf(id);
                string title = $"{Texts.Slot((Slot)i)}: {piece?.Name ?? (i == 1 ? "ninguna" : "de serie")}{(level > 0 ? " +" + level : "")}";
                if (level > 0) detail = $"Nivel {level}: {Texts.Upgrade(piece.Upgrade, level)} · {detail}";
                bool upgrading = changing && id == player.Equipped[i], upgradable = p == 0 && piece != null && PlanValidator.CanUpgrade(state, p, piece);
                int cost = upgradable ? PlanValidator.NetCost(state, p, piece) : 0;
                // Tu pieza puesta muestra lo que cuesta mejorarla: se toca igual que las del hangar.
                var end = upgrading ? Ui.Row(new IconView(Icon.Check, 20, Palette.Good)) : upgradable && !changing ? Ui.Row(new IconView(Icon.Up, Ui.Body, Palette.Good), Ui.Stat(Icon.Scrap, cost.ToString(), Palette.Scrap, Ui.Strong).Gap(0, 4)) : null;
                if (end != null && !upgrading) end.style.opacity = cost <= (planner?.ScrapFor(piece) ?? player.Scrap) ? 1 : 0.45f;
                var row = PieceRow(id, p, title, upgrading ? $"Mejora: {Texts.Upgrade(piece.Upgrade)}" : changing ? "Se equipa este turno" : detail, end).Skin(piece != null ? Palette.PanelLight : Palette.Art, changing ? Palette.Good : Palette.Line, changing ? 2 : 1, 8, interactive: planner != null && upgradable);
                row.name = $"puesta-{p}-{i}";
                if (planner != null && upgradable) row.OnPress(() => PieceClicked?.Invoke(id), false);
                if (piece != null) row.Help(piece.Name, Details.Piece(piece, state.Catalog.Rules));
                else if (i == 0) row.Help("Arma de serie", Details.StockWeapon(state.Catalog.StockWeapon, state.Catalog.Rules));
                panel.Add(row);
            }
        }

        /// <summary>Pieza en un renglón: retrato, nombre, resumen y algo a la derecha.</summary>
        private VisualElement PieceRow(string id, int owner, string title, string detail, VisualElement end)
        {
            var text = Ui.Box().Gap(0, 10).With(Ui.Line(title, Ui.Body, bold: true), Ui.Line(detail, Ui.Small, Palette.Muted));
            text.pickingMode = PickingMode.Ignore;
            text.style.flexGrow = text.style.flexShrink = 1;
            text.style.flexBasis = 0;
            text.style.minWidth = 0;
            var row = Ui.Row(id == null ? Ui.Box().Size(0, 46) : _portraits.View(id, owner, 56, 46), text, end).Gap(5).Pad(4);
            row.style.paddingLeft = row.style.paddingRight = 8;
            row.pickingMode = PickingMode.Position;
            return row;
        }

        /// <summary>Actualiza la vida del panel en el momento del golpe, sin esperar al final del turno.</summary>
        public void SetLife(int p, int hp, int max)
        {
            hp = Mathf.Max(0, hp);
            bool critical = hp * 4 <= max;
            _lifeTexts[p].text = $"{hp}/{max}" + (critical ? "  ¡Crítico!" : "");
            _lifeTexts[p].style.color = critical ? Palette.Bad : Palette.Text;
            _lifeBars[p].Set(hp, max);
        }

        private static string EffectName(ActiveEffect e)
        {
            switch (e.Kind)
            {
                case SupportEffect.Overdrive: return $"Sobremarcha +{e.Amount}";
                case SupportEffect.Corrosion: return $"Corrosión -{e.Amount}";
                case SupportEffect.Move: return $"Movimiento +{e.Amount}";
                case SupportEffect.Armor: return $"{Words.ArmorTitle} +{e.Amount}";
                case SupportEffect.Shield: return $"{Words.ShieldTitle} +{e.Amount}";
                case SupportEffect.Penetration: return $"Penetración +{e.Amount}";
                case SupportEffect.Emp: return $"Movimiento -{e.Amount}";
                case SupportEffect.Interference: return "Interferencia";
                case SupportEffect.Decoy: return "Señuelo";
                case SupportEffect.TroopModule: return "Módulo de Combate";
                case SupportEffect.Fortify: return $"Fortificar +{e.Amount}";
                case SupportEffect.Stabilize: return "Estabilizadores";
                case SupportEffect.Rally: return $"Orden de Ataque +{e.Amount}";
                case SupportEffect.Thorns: return $"Espinas {e.Amount}";
                case SupportEffect.Sabotage: return $"Sabotaje -{e.Amount}";
                case SupportEffect.Regen: return $"Regeneración +{e.Amount}";
                case SupportEffect.Submerged: return "Sumergido";
                case SupportEffect.Torpedo: return $"Torpedo listo +{e.Amount}";
                default: return "Reparación";
            }
        }

        private void Hangar(MatchState state, int viewer, Planner planner)
        {
            int limit = PlanValidator.BuyLimit(state, viewer);
            _mine.Add(Ui.Text(limit > 1 ? $"Hangar: hasta {limit} compras por turno" : "Hangar: tocá para comprar", Ui.Strong, Palette.Muted, true).Gap(12));
            foreach (var id in state.Players[viewer].Hangar)
            {
                var piece = state.Catalog.Pieces[id];
                int cost = PlanValidator.NetCost(state, viewer, piece), missing = cost - (planner?.ScrapFor(piece) ?? state.Players[viewer].Scrap);
                bool chosen = planner != null && planner.Plan.Buys(id);
                string detail = chosen ? "Elegida: tocá para cancelar" : missing > 0 ? $"Faltan {missing} de chatarra" : Texts.Piece(piece);
                var row = PieceRow(id, viewer, piece.Name + (state.Players[viewer].LevelOf(id) > 0 ? " +" + state.Players[viewer].LevelOf(id) : ""), detail, chosen ? new IconView(Icon.Check, 20, Palette.Good) : Ui.Stat(Icon.Scrap, cost.ToString(), Palette.Scrap, 20))
                    .Skin(chosen ? Palette.Reach : Palette.PanelLight, chosen ? Palette.Good : Palette.Line, chosen ? 2 : 1, 8, interactive: planner != null);
                row.name = "hangar-" + id;
                row.Help(piece.Name, Details.Piece(piece, state.Catalog.Rules));
                row.style.opacity = missing <= 0 || chosen ? 1 : 0.55f;
                if (planner != null) row.OnPress(() => PieceClicked?.Invoke(id), false);
                _mine.Add(row);
            }
        }

        private VisualElement HandCard(MatchState state, Planner planner, int index, bool selected, int count)
        {
            var card = state.Catalog.Cards[state.Players[0].Hand[index]];
            bool planned = planner != null && planner.IsPlanned(index);
            bool affordable = planned || (planner != null && card.Energy <= planner.EnergyLeft);
            float width = count > 6 ? 138 : 162;
            var face = Ui.Box().Size(width, 208).Skin(planned ? Palette.Reach : Palette.Panel, selected ? Palette.Area : planned ? Palette.Good : Palette.Line, selected || planned ? 4 : 1, 0, interactive: planner != null).Grow();
            face.style.marginLeft = face.style.marginRight = 4;
            face.style.opacity = affordable ? 1 : 0.55f;
            CardFace.Fill(face, card, _portraits, width);
            if (index < _keys.Cards.Length) face.Add(Ui.KeyTag(Shortcuts.Label(_keys.Cards[index]), Palette.Text).At(right: 7, bottom: 6));
            face.name = "mano-" + index;
            face.Help(card.Name, Details.Card(card, state.Catalog.Rules), true);
            if (planned && Planner.NeedsTarget(card))
            {
                var play = planner.Plan.Cards.Find(x => x.HandIndex == index);
                var goal = Ui.Row(new IconView(Icon.Target, Ui.Small, Palette.Good), Ui.Line(CardTargetName(state, card, play.Target), Ui.Small, Palette.Good, true).Gap(0, 5)).At(9, right: 30, bottom: 7);
                face.Add(goal);
            }
            if (planner != null) face.OnPress(() => CardClicked?.Invoke(index), false);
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

        /// <summary>La próxima vez que se dibuje, la mano se reparte carta por carta.</summary>
        public void Deal() => _deal = true;

        /// <summary>Cartel breve sobre el tablero, que no intercepta el mouse.</summary>
        public void Announce(string text)
        {
            var label = Ui.Text(text.ToUpper(), 64, bold: true).Outlined();
            label.style.letterSpacing = 8;
            var layer = Ui.Layer();
            layer.style.alignItems = Align.Center;
            layer.style.top = 300;
            _overlay.Add(layer.With(label.Appear()));
            layer.schedule.Execute(() => label.style.opacity = 0).StartingIn(750);
            layer.schedule.Execute(layer.RemoveFromHierarchy).StartingIn(1000);
        }

        /// <summary>Marca la fase en curso; -1 es el momento de planear.</summary>
        public void SetPhase(int active)
        {
            _phases.Clear();
            for (int i = -1; i < Texts.Phases.Length; i++)
            {
                var ink = i == active ? Palette.Background : i < active ? Palette.Text : Palette.Muted;
                var chip = Ui.Row(i < active ? new IconView(Icon.Check, Ui.Body, Palette.Good) : new IconView(IconView.Of(i), Ui.Body, ink),
                    Ui.Text(i < 0 ? "Planear" : Texts.Phases[i], Ui.Body, ink, i == active).Gap(0, 7)).Pad(8).Gap(0, 4);
                if (i == active)
                {
                    chip.Skin(Palette.Scrap, Palette.Scrap, cut: 8);
                    if (active != _phase) chip.Appear();
                }
                _phases.Add(chip);
            }
            _phase = active;
        }

        public void SetSpeed(int speed) => _speed.text = "x" + speed;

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
            _tip.With(Ui.Text(title, Ui.Strong, Palette.Mine, true), Ui.Text(body, Ui.Body).Gap(4));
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
                    var color = Palette.Of(unit.Owner);
                    tag = new Tag { Root = Ui.Box().At().Size(unit.IsMain ? 116 : 74), Number = Ui.Text("", unit.IsMain ? 26 : 20, bold: true).Outlined(), Bar = new LifeBar(color, unit.IsMain ? 11 : 9) };
                    tag.Root.name = "vida-" + unit.Id;
                    tag.Root.pickingMode = PickingMode.Ignore;
                    tag.Root.style.alignItems = Align.Center;
                    // El bando también se distingue por la forma, no solo por el color.
                    tag.Root.With(Ui.Row(new IconView(unit.Owner == 0 ? Icon.You : Icon.Enemy, unit.IsMain ? 16 : 13, color), tag.Number.Gap(0, 5)), tag.Bar);
                    _tags[unit.Id] = tag;
                    _overlay.Add(tag.Root);
                }
                if (tag.Hp != unit.Hp)
                {
                    tag.Hp = unit.Hp;
                    tag.Number.text = Mathf.Max(0, unit.Hp).ToString();
                    tag.Bar.Set(unit.Hp, unit.MaxHp);
                }
                var point = Project(unit.Root.position + Vector3.up * unit.Height, camera);
                tag.Root.style.left = point.x - (unit.IsMain ? 58 : 37);
                // En la última fila la cabeza queda bajo la franja superior: la barra baja hasta verse.
                tag.Root.style.top = Mathf.Max(point.y - 40, TopBar + 4);
            }
            foreach (int id in new List<int>(_tags.Keys))
                if (!seen.Contains(id))
                {
                    _tags[id].Root.RemoveFromHierarchy();
                    _tags.Remove(id);
                }
        }

        /// <summary>Número que sube y se borra.</summary>
        public void Float(string text, Color color, Vector3 world, Camera camera, float seconds)
        {
            if (Root.panel == null) return;
            var label = Ui.Text(text, 34, color, true).Outlined();
            label.style.position = Position.Absolute;
            var point = Project(world, camera);
            var origin = camera.transform.position;
            float aside = UnityEngine.Random.Range(-30, 20);
            label.style.left = point.x + aside;
            _overlay.Add(label);
            float start = Time.time;
            label.schedule.Execute(() =>
            {
                float t = (Time.time - start) / seconds;
                // Sigue al tablero si la cámara se acerca o se aleja; el temblor no llega a moverlo.
                if (camera != null && Root.panel != null && (camera.transform.position - origin).sqrMagnitude > 0.1f) point = Project(world, camera);
                label.style.left = point.x + aside;
                label.style.top = Mathf.Max(point.y - 60, TopBar + 54) - (Preferences.LessMotion ? 0 : 50 * t);
                label.style.opacity = 1 - t * t;
                // Entra grande y se asienta, para llamar la atención sobre el golpe.
                if (!Preferences.LessMotion) label.style.scale = new Scale(Vector2.one * Mathf.Lerp(1.5f, 1, Mathf.Clamp01(t * 6)));
                if (t >= 1) label.RemoveFromHierarchy();
            }).Every(16).Until(() => label.parent == null);
        }

        /// <summary>Lugar que ocupa una casilla en la interfaz.</summary>
        public Rect CellRect(BoardView board, Cell cell, Camera camera)
        {
            Vector3 center = board.World(cell), half = (board.World(new Cell(cell.X + 1, cell.Y + 1)) - center) / 2;
            Vector2 a = Project(center - half, camera), b = Project(center + half, camera), c = Project(center + new Vector3(-half.x, 0, half.z), camera), d = Project(center + new Vector3(half.x, 0, -half.z), camera);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x, c.x, d.x), Mathf.Min(a.y, b.y, c.y, d.y), Mathf.Max(a.x, b.x, c.x, d.x), Mathf.Max(a.y, b.y, c.y, d.y));
        }

        private Vector2 Project(Vector3 world, Camera camera) => RuntimePanelUtils.CameraTransformWorldToPanel(Root.panel, world, camera);
    }
}
