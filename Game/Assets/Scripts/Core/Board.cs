using System;
using System.Collections.Generic;

namespace CardGame.Core
{
    /// <summary>Casilla de la arena. X va de A a G y Y de 1 a 7, ambos desde 0.</summary>
    public readonly struct Cell : IEquatable<Cell>
    {
        public readonly int X;
        public readonly int Y;

        public Cell(int x, int y) { X = x; Y = y; }

        /// <summary>Convierte una notación como "D4".</summary>
        public static Cell Parse(string text)
        {
            if (text == null || text.Length != 2) throw new ArgumentException("Casilla inválida: " + text);
            return new Cell(char.ToUpperInvariant(text[0]) - 'A', text[1] - '1');
        }

        public int DistanceTo(Cell other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
        public Cell Step(Direction direction)
        {
            switch (direction)
            {
                case Direction.North: return new Cell(X, Y + 1);
                case Direction.East: return new Cell(X + 1, Y);
                case Direction.South: return new Cell(X, Y - 1);
                default: return new Cell(X - 1, Y);
            }
        }

        public bool Equals(Cell other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is Cell other && Equals(other);
        public override int GetHashCode() => X * 31 + Y;
        public static bool operator ==(Cell a, Cell b) => a.Equals(b);
        public static bool operator !=(Cell a, Cell b) => !a.Equals(b);
        public override string ToString() => (char)('A' + X) + (Y + 1).ToString();
    }

    public enum Direction { North, East, South, West }

    /// <summary>Forma fija de la arena. No cambia durante la partida.</summary>
    public sealed class Board
    {
        public static readonly Direction[] Directions =
            { Direction.North, Direction.East, Direction.South, Direction.West };

        public readonly int Width;
        public readonly int Height;
        public readonly IReadOnlyList<Cell> Obstacles;
        public readonly IReadOnlyList<Cell> Depots;
        public readonly IReadOnlyList<Cell> Starts;
        private readonly bool[] _obstacle;

        public Board(int width, int height, Cell[] obstacles, Cell[] depots, Cell[] starts)
        {
            Width = width;
            Height = height;
            Obstacles = obstacles;
            Depots = depots;
            Starts = starts;
            _obstacle = new bool[width * height];
            foreach (var cell in obstacles) _obstacle[cell.Y * width + cell.X] = true;
        }

        public static Board Default() => new Board(7, 7,
            Cells("B3", "F3", "C4", "E4", "B5", "F5"),
            Cells("A4", "D4", "G4"),
            Cells("D1", "D7"));

        private static Cell[] Cells(params string[] names) => Array.ConvertAll(names, Cell.Parse);

        public bool Contains(Cell cell) => cell.X >= 0 && cell.Y >= 0 && cell.X < Width && cell.Y < Height;
        public bool IsObstacle(Cell cell) => Contains(cell) && _obstacle[cell.Y * Width + cell.X];
        public bool IsOpen(Cell cell) => Contains(cell) && !_obstacle[cell.Y * Width + cell.X];

        public bool IsDepot(Cell cell)
        {
            foreach (var depot in Depots) if (depot == cell) return true;
            return false;
        }

        /// <summary>
        /// Hay línea de tiro si la recta entre centros no atraviesa el interior de un obstáculo.
        /// Rozar un borde o una esquina no la corta. Los extremos no cuentan.
        /// </summary>
        public bool HasLineOfSight(Cell from, Cell to)
        {
            foreach (var obstacle in Obstacles)
                if (obstacle != from && obstacle != to && Crosses(from, to, obstacle)) return false;
            return true;
        }

        // Ejes separadores con coordenadas al doble, para trabajar solo con enteros.
        private static bool Crosses(Cell from, Cell to, Cell box)
        {
            int ax = from.X * 2, ay = from.Y * 2, bx = to.X * 2, by = to.Y * 2, cx = box.X * 2, cy = box.Y * 2;
            if (Math.Max(ax, bx) <= cx - 1 || Math.Min(ax, bx) >= cx + 1) return false;
            if (Math.Max(ay, by) <= cy - 1 || Math.Min(ay, by) >= cy + 1) return false;
            int dx = bx - ax, dy = by - ay;
            return Math.Abs(dx * (cy - ay) - dy * (cx - ax)) < Math.Abs(dx) + Math.Abs(dy);
        }
    }
}
