using System.Collections;
using System.Collections.Generic;
using CardGame.Core;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Unidad en gris: un cuerpo simple con forma propia por tipo y color por bando.</summary>
    public sealed class UnitView
    {
        public int Id, Owner, Hp, MaxHp;
        public string DefId, Name;
        public bool IsMain;
        public Transform Root;
        public float Height;
    }

    /// <summary>Tablero y piezas hechos con primitivas. Solo muestra; no decide reglas.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        private readonly Dictionary<Cell, Renderer> _tiles = new Dictionary<Cell, Renderer>();
        private readonly Dictionary<Color, Material> _materials = new Dictionary<Color, Material>();
        private readonly Dictionary<Cell, GameObject> _mines = new Dictionary<Cell, GameObject>();
        private readonly List<GameObject> _marks = new List<GameObject>();
        public readonly Dictionary<int, UnitView> Units = new Dictionary<int, UnitView>();

        private Material _base;
        private Board _board;

        public void Build(Board board, Material baseMaterial)
        {
            _board = board;
            _base = baseMaterial;
            Shape(PrimitiveType.Cube, transform, new Vector3(0, -0.2f, 0), new Vector3(board.Width + 0.6f, 0.2f, board.Height + 0.6f), Palette.Panel);
            for (int x = 0; x < board.Width; x++)
                for (int y = 0; y < board.Height; y++)
                {
                    var cell = new Cell(x, y);
                    _tiles[cell] = Shape(PrimitiveType.Cube, transform, World(cell) + Vector3.down * 0.05f, new Vector3(0.94f, 0.1f, 0.94f), BaseColor(cell));
                    if (board.IsObstacle(cell))
                        Shape(PrimitiveType.Cube, transform, World(cell) + Vector3.up * 0.22f, new Vector3(0.84f, 0.44f, 0.84f), Palette.Obstacle);
                    if (board.IsDepot(cell))
                        Shape(PrimitiveType.Cylinder, transform, World(cell) + Vector3.up * 0.01f, new Vector3(0.7f, 0.02f, 0.7f), Palette.Scrap);
                }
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
            foreach (var tile in _tiles) tile.Value.sharedMaterial = Paint(BaseColor(tile.Key));
            foreach (var mark in _marks) Destroy(mark);
            _marks.Clear();
        }

        public void Highlight(Cell cell, Color color)
        {
            if (_tiles.TryGetValue(cell, out var tile)) tile.sharedMaterial = Paint(color);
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
            view.Height = BuildBody(view);
            root.rotation = Quaternion.Euler(0, unit.Owner == 0 ? 0 : 180, 0);
            Units[unit.Id] = view;
            return view;
        }

        public void Remove(int id)
        {
            if (!Units.TryGetValue(id, out var view)) return;
            Destroy(view.Root.gameObject);
            Units.Remove(id);
        }

        public void AddMine(Cell cell, int owner)
        {
            RemoveMine(cell);
            _mines[cell] = Shape(PrimitiveType.Sphere, transform, World(cell) + Vector3.up * 0.08f, new Vector3(0.4f, 0.2f, 0.4f), Palette.Of(owner)).gameObject;
        }

        public void RemoveMine(Cell cell)
        {
            if (!_mines.TryGetValue(cell, out var mine)) return;
            Destroy(mine);
            _mines.Remove(cell);
        }

        // Siluetas provisorias, distintas entre sí, hasta tener los modelos de Blender.
        private float BuildBody(UnitView view)
        {
            var color = Palette.Of(view.Owner);
            var dark = Color.Lerp(color, Color.black, 0.45f);
            void Part(PrimitiveType type, float x, float y, float z, float sx, float sy, float sz, Color c) =>
                Shape(type, view.Root, new Vector3(x, y, z), new Vector3(sx, sy, sz), c);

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

        public void ShowBeam(Cell from, Cell to, Color color, float seconds) =>
            Destroy(Beam(World(from) + Vector3.up * 0.6f, World(to) + Vector3.up * 0.4f, color, 0.09f), seconds);

        private GameObject Beam(Vector3 from, Vector3 to, Color color, float width)
        {
            var beam = Shape(PrimitiveType.Cube, transform, Vector3.zero, Vector3.one, color).transform;
            beam.position = (from + to) / 2;
            if (to != from) beam.rotation = Quaternion.LookRotation(to - from);
            beam.localScale = new Vector3(width, width, Mathf.Max(width, Vector3.Distance(from, to)));
            return beam.gameObject;
        }

        private Renderer Shape(PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            var shape = GameObject.CreatePrimitive(type);
            Destroy(shape.GetComponent<Collider>());
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = position;
            shape.transform.localScale = scale;
            var renderer = shape.GetComponent<Renderer>();
            renderer.sharedMaterial = Paint(color);
            return renderer;
        }

        private Material Paint(Color color)
        {
            if (_materials.TryGetValue(color, out var material)) return material;
            material = new Material(_base) { color = color };
            _materials[color] = material;
            return material;
        }

        private void OnDestroy()
        {
            foreach (var material in _materials.Values) Destroy(material);
        }
    }
}
