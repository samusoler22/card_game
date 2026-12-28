using System.Collections;
using System.Collections.Generic;
using CardGame.Core;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Lo que se ve de una unidad. Las que no tienen modelo usan un cuerpo de bloques.</summary>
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
        private readonly Dictionary<(Color, float), Material> _materials = new Dictionary<(Color, float), Material>();
        private readonly Dictionary<Cell, GameObject> _mines = new Dictionary<Cell, GameObject>();
        private readonly List<GameObject> _marks = new List<GameObject>();
        public readonly Dictionary<int, UnitView> Units = new Dictionary<int, UnitView>();

        private ArtSet _art;
        private Board _board;

        public void Build(Board board, ArtSet art)
        {
            _board = board;
            _art = art;
            Model("mesa", transform, 0);
            for (int x = 0; x < board.Width; x++)
                for (int y = 0; y < board.Height; y++)
                {
                    var cell = new Cell(x, y);
                    _tiles[cell] = Put("casilla", cell).GetComponentInChildren<Renderer>();
                    if (board.IsObstacle(cell)) Put(y == board.Height / 2 ? "obstaculo_b" : "obstaculo_a", cell);
                    if (board.IsDepot(cell)) Put("deposito", cell);
                }
        }

        private GameObject Put(string id, Cell cell)
        {
            var model = Model(id, transform, 0);
            model.transform.localPosition = World(cell);
            return model;
        }

        /// <summary>Crea un modelo con los colores de su bando, o devuelve nulo si todavía no existe.</summary>
        private GameObject Model(string id, Transform parent, int owner)
        {
            var source = _art.Find(id);
            if (source == null) return null;
            var model = Instantiate(source, parent, false);
            model.name = id;
            foreach (var renderer in model.GetComponentsInChildren<Renderer>())
            {
                var materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    string name = materials[i].name;
                    var paint = _art.PaintOf(name);
                    var color = name == "Equipo" || name == "Luz" ? Palette.Of(owner) : name == "LuzRival" ? Palette.Rival : paint?.Color ?? Color.magenta;
                    materials[i] = Paint(color, paint?.Glow ?? 0);
                }
                renderer.sharedMaterials = materials;
            }
            return model;
        }

        public Vector3 World(Cell cell) => new Vector3(cell.X - (_board.Width - 1) / 2f, 0, cell.Y - (_board.Height - 1) / 2f);

        public Cell? CellAt(Ray ray)
        {
            if (!new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance)) return null;
            var point = ray.GetPoint(distance);
            var cell = new Cell(Mathf.RoundToInt(point.x + (_board.Width - 1) / 2f), Mathf.RoundToInt(point.z + (_board.Height - 1) / 2f));
            return _board.Contains(cell) ? cell : (Cell?)null;
        }

        private Color BaseColor(Cell cell) => _board.IsDepot(cell) ? Palette.Depot : (cell.X + cell.Y) % 2 == 0 ? Palette.Tile : Palette.TileAlt;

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
                if (!unit.IsMain) continue;
                for (int slot = 0; slot < 3; slot++) Wear(view, (Slot)slot, state.Players[unit.Owner].Equipped[slot]);
                view.Animator.Face(World(state.MainOf(1 - unit.Owner).Cell) - view.Root.position);
            }
            foreach (var cell in new List<Cell>(_mines.Keys)) RemoveMine(cell);
            foreach (var mine in state.Mines) AddMine(mine.Cell, mine.Owner);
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
            var body = Model(unit.DefId, root, unit.Owner)?.transform;
            if (body != null)
            {
                view.Height = unit.IsMain ? 1.8f : 0.85f;
                if (unit.IsMain) body.localScale = Vector3.one * 1.2f;
            }
            else
            {
                body = new GameObject("Cuerpo").transform;
                body.SetParent(root, false);
                view.Height = BuildBody(view, body);
            }
            view.Animator = root.gameObject.AddComponent<UnitAnimator>();
            view.Animator.Setup(body, unit.Owner == 0 ? 0 : 180, view.Height, unit.DefId == "colibri");
            Units[unit.Id] = view;
            return view;
        }

        /// <summary>Muestra una pieza puesta en su anclaje. Las que no tienen modelo todavía no se ven.</summary>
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
            var anchors = slot == Slot.Weapon ? new[] { "Ancla_Arma" } : slot == Slot.Armor ? new[] { "Ancla_Armadura" } : new[] { "Ancla_Pierna_D", "Ancla_Pierna_I" };
            if (pieceId != null)
                foreach (var name in anchors)
                    if (view.Animator.Part(name) is Transform anchor && Model(pieceId, anchor, view.Owner) is GameObject piece) view.WornModels[index].Add(piece);
            if (slot == Slot.Weapon && view.Animator.Part("Arma_serie") is Transform stock) stock.gameObject.SetActive(view.WornModels[index].Count == 0);
            view.Animator.Refresh();
        }

        public void Remove(int id)
        {
            if (!Units.TryGetValue(id, out var view)) return;
            view.Animator.Vanish();
            Units.Remove(id);
        }

        public void AddMine(Cell cell, int owner)
        {
            RemoveMine(cell);
            _mines[cell] = Shape(PrimitiveType.Sphere, transform, World(cell) + Vector3.up * 0.08f, new Vector3(0.4f, 0.2f, 0.4f), Palette.Of(owner), 0.8f).gameObject;
        }

        public void RemoveMine(Cell cell)
        {
            if (!_mines.TryGetValue(cell, out var mine)) return;
            Destroy(mine);
            _mines.Remove(cell);
        }

        // Siluetas provisorias, distintas entre sí, hasta tener los modelos de Blender.
        private float BuildBody(UnitView view, Transform body)
        {
            var color = Palette.Of(view.Owner);
            var dark = Color.Lerp(color, Color.black, 0.45f);
            void Part(PrimitiveType type, float x, float y, float z, float sx, float sy, float sz, Color c) =>
                Shape(type, body, new Vector3(x, y, z), new Vector3(sx, sy, sz), c);

            switch (view.DefId)
            {
                case "vanta":
                    Part(PrimitiveType.Cube, -0.13f, 0.3f, 0, 0.1f, 0.6f, 0.14f, dark);
                    Part(PrimitiveType.Cube, 0.13f, 0.3f, 0, 0.1f, 0.6f, 0.14f, dark);
                    Part(PrimitiveType.Cube, 0, 0.78f, 0, 0.46f, 0.38f, 0.28f, color);
                    Part(PrimitiveType.Cube, 0, 1.08f, 0, 0.2f, 0.16f, 0.22f, Palette.Text);
                    Part(PrimitiveType.Cube, 0, 0.95f, -0.25f, 0.05f, 0.5f, 0.22f, color);
                    return 1.35f;
                case "bastion":
                    Part(PrimitiveType.Cube, -0.22f, 0.18f, 0, 0.24f, 0.36f, 0.34f, dark);
                    Part(PrimitiveType.Cube, 0.22f, 0.18f, 0, 0.24f, 0.36f, 0.34f, dark);
                    Part(PrimitiveType.Cube, 0, 0.62f, 0, 0.62f, 0.55f, 0.46f, color);
                    Part(PrimitiveType.Cube, -0.4f, 0.75f, 0, 0.22f, 0.36f, 0.44f, dark);
                    Part(PrimitiveType.Cube, 0.4f, 0.75f, 0, 0.22f, 0.36f, 0.44f, dark);
                    Part(PrimitiveType.Cube, 0, 0.95f, 0.06f, 0.2f, 0.14f, 0.2f, Palette.Text);
                    return 1.2f;
                case "colibri":
                    Part(PrimitiveType.Sphere, 0, 0.55f, 0, 0.26f, 0.2f, 0.34f, color);
                    Part(PrimitiveType.Cylinder, -0.24f, 0.62f, 0, 0.26f, 0.01f, 0.26f, dark);
                    Part(PrimitiveType.Cylinder, 0.24f, 0.62f, 0, 0.26f, 0.01f, 0.26f, dark);
                    return 0.8f;
                case "lince":
                    Part(PrimitiveType.Cube, 0, 0.25f, 0, 0.3f, 0.2f, 0.6f, color);
                    Part(PrimitiveType.Cube, 0, 0.44f, 0.12f, 0.1f, 0.1f, 0.6f, dark);
                    return 0.7f;
                case "muralla":
                    Part(PrimitiveType.Cube, 0, 0.38f, 0, 0.86f, 0.76f, 0.24f, color);
                    return 0.95f;
                case "torreta":
                    Part(PrimitiveType.Cylinder, 0, 0.12f, 0, 0.5f, 0.12f, 0.5f, dark);
                    Part(PrimitiveType.Sphere, 0, 0.4f, 0, 0.36f, 0.36f, 0.36f, color);
                    Part(PrimitiveType.Cube, 0, 0.62f, 0.14f * (view.Owner == 0 ? 1 : -1), 0.12f, 0.42f, 0.12f, color);
                    return 1f;
                case "chatarrero":
                    Part(PrimitiveType.Cube, 0, 0.24f, 0, 0.42f, 0.3f, 0.42f, color);
                    Part(PrimitiveType.Cube, 0.1f, 0.52f, 0, 0.07f, 0.36f, 0.07f, Palette.Scrap);
                    return 0.85f;
                case "nodriza":
                    Part(PrimitiveType.Sphere, 0, 0.42f, 0, 0.46f, 0.46f, 0.46f, color);
                    Part(PrimitiveType.Cube, 0, 0.42f, 0.2f, 0.26f, 0.08f, 0.12f, Palette.Good);
                    return 0.85f;
                default:
                    Part(PrimitiveType.Cylinder, 0, 0.45f, 0, 0.1f, 0.45f, 0.1f, dark);
                    Part(PrimitiveType.Cylinder, 0, 0.85f, 0, 0.42f, 0.03f, 0.42f, color);
                    return 1.1f;
            }
        }

        // ---------- Animaciones ----------

        public IEnumerator Slide(Transform target, Cell to, float seconds)
        {
            Vector3 start = target.position, end = World(to);
            for (float t = 0; t < 1; t += Time.deltaTime / Mathf.Max(0.001f, seconds))
            {
                if (target == null) yield break;
                target.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0, 1, t));
                yield return null;
            }
            if (target != null) target.position = end;
        }

        public void ShowBeam(Vector3 from, Cell to, Color color, float seconds) =>
            Destroy(Beam(from, World(to) + Vector3.up * 0.4f, color, 0.07f, 4), seconds);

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

        private Material Paint(Color color, float glow = 0)
        {
            if (_materials.TryGetValue((color, glow), out var material)) return material;
            material = new Material(_art.Shader) { color = color };
            material.SetColor("_Emission", color.linear * glow);
            _materials[(color, glow)] = material;
            return material;
        }

        private void OnDestroy()
        {
            foreach (var material in _materials.Values) Destroy(material);
        }
    }
}
