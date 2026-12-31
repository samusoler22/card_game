using System.Collections;
using System.Collections.Generic;
using CardGame.Core;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Lo que se ve de una unidad.</summary>
    public sealed class UnitView
    {
        public int Id, Owner, Hp, MaxHp;
        public string DefId, Name;
        public bool IsMain;
        public Transform Root;
        public float Height;
        public UnitAnimator Animator;
        public readonly string[] Worn = new string[3];
        public readonly List<GameObject>[] WornModels = { new List<GameObject>(), new List<GameObject>(), new List<GameObject>() };
    }

    /// <summary>Tablero, unidades y efectos. Solo muestra; no decide reglas.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        private readonly Dictionary<Cell, Renderer> _tiles = new Dictionary<Cell, Renderer>();
        private readonly Dictionary<Cell, GameObject> _mines = new Dictionary<Cell, GameObject>();
        private readonly List<GameObject> _marks = new List<GameObject>();
        public readonly Dictionary<int, UnitView> Units = new Dictionary<int, UnitView>();

        private ModelPainter _painter;
        public Effects Effects { get; private set; }
        private Board _board;
        private ArenaLook _look;

        public void Build(Board board, ArtSet art, Liveries colors = null)
        {
            _board = board;
            _look = ArenaLook.Of(board.Id);
            _painter = new ModelPainter(art, colors);
            Effects = new GameObject("Efectos").AddComponent<Effects>();
            Effects.transform.SetParent(transform, false);
            Effects.Setup(_painter);
            Scenery("mesa");
            Surroundings();
            for (int x = 0; x < board.Width; x++)
                for (int y = 0; y < board.Height; y++)
                {
                    var cell = new Cell(x, y);
                    _tiles[cell] = Put("casilla", cell).GetComponentInChildren<Renderer>();
                    if (board.IsObstacle(cell)) Put(_look.Wall(cell), cell);
                    if (board.IsDepot(cell)) Put("deposito", cell);
                }
        }

        private GameObject Put(string id, Cell cell)
        {
            var model = Scenery(id);
            model.transform.localPosition = World(cell);
            return model;
        }

        private GameObject Scenery(string id) => _painter.Create(id, transform, 0, null, _look.Paints);

        /// <summary>Suelo y restos grandes alrededor de la mesa, para que el lugar no termine en el borde.</summary>
        private void Surroundings()
        {
            if (!_look.Ground.HasValue) return;
            Prop(new Vector3(0, -2, 4), new Vector3(60, 0.2f, 40), _look.Ground.Value);
            var random = new System.Random(5);
            float Next(float min, float max) => min + (float)random.NextDouble() * (max - min);
            for (int i = 0; i < 46; i++)
            {
                var at = new Vector3(Next(-14, 14), -1.92f, Next(-6, 13));
                float size = Next(1.3f, 3);
                // Nada bajo la mesa ni pegado a ella, ni detrás de la mano o de la vida del rival.
                if (at.z < -3 && Mathf.Abs(at.x) < 6 || at.z > 0 && Mathf.Abs(at.x) < 2.5f) continue;
                if (Mathf.Abs(at.x) < 4 + size * 0.5f && Mathf.Abs(at.z) < 4 + size * 0.5f) continue;
                var prop = Scenery(i % 2 == 0 ? _look.WallA : _look.WallB).transform;
                prop.localPosition = at;
                prop.localRotation = Quaternion.Euler(0, Next(0, 360), 0);
                prop.localScale = Vector3.one * size;
            }
        }

        private GameObject Model(string id, Transform parent, int owner, Livery livery = null) => _painter.Create(id, parent, owner, livery);

        public Vector3 World(Cell cell) => new Vector3(cell.X - (_board.Width - 1) / 2f, 0, cell.Y - (_board.Height - 1) / 2f);

        public Cell? CellAt(Ray ray)
        {
            if (!new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance)) return null;
            var point = ray.GetPoint(distance);
            var cell = new Cell(Mathf.RoundToInt(point.x + (_board.Width - 1) / 2f), Mathf.RoundToInt(point.z + (_board.Height - 1) / 2f));
            return _board.Contains(cell) ? cell : (Cell?)null;
        }

        private Color BaseColor(Cell cell) => _board.IsDepot(cell) ? Palette.Depot : (cell.X + cell.Y) % 2 == 0 ? _look.Tile : _look.TileAlt;

        public void ClearHighlights()
        {
            foreach (var tile in _tiles) PaintTile(tile.Value, BaseColor(tile.Key), 0);
            foreach (var mark in _marks) Destroy(mark);
            _marks.Clear();
        }

        public void Highlight(Cell cell, Color color)
        {
            if (_tiles.TryGetValue(cell, out var tile)) PaintTile(tile, color, 0.35f);
        }

        /// <summary>Cambia solo la cara de la casilla; el borde de luz queda igual.</summary>
        private void PaintTile(Renderer tile, Color color, float glow)
        {
            var materials = tile.sharedMaterials;
            materials[materials.Length - 1] = Paint(color, glow);
            tile.sharedMaterials = materials;
        }

        /// <summary>Anillo que marca dónde va a terminar algo.</summary>
        public void MarkGhost(Cell cell, Color color) =>
            _marks.Add(Shape(PrimitiveType.Cylinder, transform, World(cell) + Vector3.up * 0.04f, new Vector3(0.8f, 0.03f, 0.8f), color).gameObject);

        public void MarkLine(Cell from, Cell to, Color color, float height = 0.12f)
        {
            if (from != to) _marks.Add(Beam(World(from) + Vector3.up * height, World(to) + Vector3.up * height, color, 0.06f));
        }

        /// <summary>Bloque decorativo.</summary>
        public void Prop(Vector3 position, Vector3 scale, Color color, float glow = 0) => Shape(PrimitiveType.Cube, transform, position, scale, color, glow);

        // ---------- Unidades ----------

        /// <summary>Iguala lo que se ve con el estado real.</summary>
        public void Sync(MatchState state)
        {
            foreach (int id in new List<int>(Units.Keys)) if (state.UnitById(id) == null) Remove(id);
            foreach (var unit in state.Units)
            {
                if (!Units.TryGetValue(unit.Id, out var view)) view = Add(unit);
                view.Hp = unit.Hp;
                view.MaxHp = unit.MaxHp;
                view.Root.position = World(unit.Cell);
                view.Animator.Submerged = unit.Sum(SupportEffect.Submerged) > 0;
                view.Animator.Second = Stats.SecondForm(state, unit) || Stats.Echoes(state, unit);
                if (!unit.IsMain) continue;
                for (int slot = 0; slot < 3; slot++) Wear(view, (Slot)slot, state.Players[unit.Owner].Equipped[slot]);
                view.Animator.Face(World(state.MainOf(1 - unit.Owner).Cell) - view.Root.position);
            }
            foreach (var cell in new List<Cell>(_mines.Keys)) RemoveMine(cell);
            foreach (var mine in state.Mines) AddMine(mine.Cell, mine.Owner, mine.CardId);
        }

        public UnitView Add(Unit unit)
        {
            var root = new GameObject(unit.DefId).transform;
            root.SetParent(transform);
            root.position = World(unit.Cell);
            var view = new UnitView
            {
                Id = unit.Id, Owner = unit.Owner, Hp = unit.Hp, MaxHp = unit.MaxHp, DefId = unit.DefId, IsMain = unit.IsMain,
                Name = unit.IsMain ? unit.Main.Name : unit.Troop.Name, Root = root
            };
            var body = Model(unit.DefId, root, unit.Owner).transform;
            if (unit.IsMain) body.localScale = Vector3.one * (unit.DefId == "bastion" ? 1.15f : 1.2f);
            float top = 0;
            // Cuenta también la forma guardada, para que la barra de vida libre a las dos.
            top = Portraits.BoundsOf(body.gameObject, true).max.y;
            view.Height = top + 0.1f;
            view.Animator = root.gameObject.AddComponent<UnitAnimator>();
            view.Animator.Setup(body, unit.Owner == 0 ? 0 : 180, view.Height, UnitAnimator.Hovers(unit.DefId));
            view.Animator.Gait(UnitAnimator.IsHeavy(unit.DefId), UnitAnimator.Trails(unit.DefId) ? Effects : null, Effects, Palette.Of(unit.Owner));
            Units[unit.Id] = view;
            return view;
        }

        /// <summary>Muestra una pieza puesta en su anclaje.</summary>
        public void Wear(UnitView view, Slot slot, string pieceId)
        {
            int index = (int)slot;
            if (view.Worn[index] == pieceId) return;
            view.Worn[index] = pieceId;
            foreach (var old in view.WornModels[index])
            {
                // Se separa ya mismo: Destroy recién actúa al final del cuadro.
                old.transform.SetParent(null);
                Destroy(old);
            }
            view.WornModels[index].Clear();
            // Las piernas van en todas las patas que tenga el robot.
            string prefix = slot == Slot.Weapon ? "Ancla_Arma" : slot == Slot.Armor ? "Ancla_Armadura" : "Ancla_Pierna";
            // El arma puede ir repetida, una por ala, y los de dos cuerpos llevan todo en los dos.
            var anchors = slot == Slot.Armor ? new List<string> { prefix } : view.Animator.PartsNamed(prefix);
            if (slot == Slot.Weapon) anchors.RemoveAll(name => name.StartsWith("Ancla_Armadura"));
            if (slot == Slot.Armor && view.Animator.Part(prefix + UnitAnimator.SecondBody) != null) anchors.Add(prefix + UnitAnimator.SecondBody);
            if (view.Animator.Part(UnitAnimator.OwnSpot + pieceId) != null) anchors = new List<string> { UnitAnimator.OwnSpot + pieceId };
            if (pieceId != null)
                foreach (var name in anchors)
                    if (view.Animator.Part(name) is Transform anchor && Model(pieceId, anchor, view.Owner, _painter.LiveryOf(view.DefId, view.Owner)) is GameObject piece)
                    {
                        view.WornModels[index].Add(piece);
                        if (slot == Slot.Armor) Fit(view, piece.transform, name.EndsWith(UnitAnimator.SecondBody) ? UnitAnimator.SecondBody : "");
                        view.Animator.Pop(piece.transform);
                    }
            // Lo que traía de serie se guarda mientras haya una pieza en su lugar.
            foreach (var name in view.Animator.PartsNamed(slot == Slot.Weapon ? "Arma_serie" : slot == Slot.Legs ? "Pierna_serie" : "Armadura_serie"))
                view.Animator.Part(name).gameObject.SetActive(view.WornModels[index].Count == 0);
            view.Animator.Refresh();
        }

        /// <summary>Lleva pecho, hombros y espalda de una armadura al lugar que el robot tenga para cada uno.
        /// Los de torso humano no los definen y la usan tal como viene.</summary>
        private static void Fit(UnitView view, Transform armor, string body)
        {
            for (int i = armor.childCount - 1; i >= 0; i--)
            {
                var part = armor.GetChild(i);
                if (!(view.Animator.Part("Ancla_" + part.name + body) is Transform place)) continue;
                var turn = armor.localRotation * part.localRotation;
                part.SetParent(place, false);
                part.localPosition = Vector3.zero;
                part.localRotation = turn;
                view.WornModels[(int)Slot.Armor].Add(part.gameObject);
                view.Animator.Pop(part);
            }
        }

        public void Remove(int id)
        {
            if (!Units.TryGetValue(id, out var view)) return;
            view.Animator.Vanish();
            Units.Remove(id);
        }

        public void AddMine(Cell cell, int owner, string cardId)
        {
            RemoveMine(cell);
            _mines[cell] = Model(cardId, transform, owner);
            _mines[cell].transform.localPosition = World(cell);
        }

        public void RemoveMine(Cell cell)
        {
            if (!_mines.TryGetValue(cell, out var mine)) return;
            Destroy(mine);
            _mines.Remove(cell);
        }

        // ---------- Animaciones ----------

        /// <summary>Con arco, salta en vez de deslizarse.</summary>
        public IEnumerator Slide(Transform target, Cell to, float seconds, float arc = 0)
        {
            Vector3 start = target.position, end = World(to);
            for (float t = 0; t < 1; t += Time.deltaTime / Mathf.Max(0.001f, seconds))
            {
                if (target == null) yield break;
                target.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0, 1, t)) + Vector3.up * (arc * 4 * t * (1 - t));
                yield return null;
            }
            if (target != null) target.position = end;
        }

        private GameObject Beam(Vector3 from, Vector3 to, Color color, float width, float glow = 1.2f)
        {
            var beam = Shape(PrimitiveType.Cube, transform, Vector3.zero, Vector3.one, color, glow).transform;
            beam.position = (from + to) / 2;
            if (to != from) beam.rotation = Quaternion.LookRotation(to - from);
            beam.localScale = new Vector3(width, width, Mathf.Max(width, Vector3.Distance(from, to)));
            return beam.gameObject;
        }

        private Renderer Shape(PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Color color, float glow = 0)
        {
            var shape = GameObject.CreatePrimitive(type);
            Destroy(shape.GetComponent<Collider>());
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = position;
            shape.transform.localScale = scale;
            var renderer = shape.GetComponent<Renderer>();
            renderer.sharedMaterial = Paint(color, glow);
            return renderer;
        }

        private Material Paint(Color color, float glow = 0) => _painter.Paint(color, glow);

        private void OnDestroy() => _painter?.Dispose();
    }
}
