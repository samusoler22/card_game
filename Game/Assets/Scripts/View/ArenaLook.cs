using System;
using System.Collections.Generic;
using CardGame.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    /// <summary>Aspecto de una arena: colores, obstáculos y lo que la rodea. Las reglas están en Board.</summary>
    public sealed class ArenaLook
    {
        /// <summary>Fondo de la cámara, suelo alrededor de la mesa (nulo: no hay) y las dos caras de las casillas.</summary>
        public Color Back = Palette.Background, Tile = Palette.Tile, TileAlt = Palette.TileAlt;
        public Color? Ground;
        /// <summary>Colores que reemplazan a los del catálogo de arte, solo en el escenario.</summary>
        public readonly Dictionary<string, Color> Paints = new Dictionary<string, Color>();
        public string WallA = "obstaculo_a", WallB = "obstaculo_b";
        /// <summary>Qué casillas llevan el segundo modelo de obstáculo.</summary>
        public Func<Cell, bool> UsesB = cell => cell.Y == 3;

        public string Wall(Cell cell) => UsesB(cell) ? WallB : WallA;

        private static readonly Dictionary<string, ArenaLook> Looks = new Dictionary<string, ArenaLook>
        {
            ["central"] = new ArenaLook(),
            ["desguace"] = new ArenaLook
            {
                Back = Hex("0D0B0A"), Ground = Hex("2A231E"), Tile = Hex("37302B"), TileAlt = Hex("2E2824"), WallA = "desguace_a", WallB = "desguace_b", UsesB = cell => cell.X % 2 == 1,
                Paints = { ["Obstaculo"] = Hex("5F7469"), ["Metal"] = Hex("80705F"), ["Oscuro"] = Hex("332D2A"), ["Linea"] = Hex("8F9A86"), ["Piso"] = Hex("37302B") }
            },
            ["reactor"] = new ArenaLook
            {
                Back = Hex("0C0916"), Ground = Hex("1B1530"), Tile = Hex("2A2444"), TileAlt = Hex("231E3A"), WallA = "reactor_a", WallB = "reactor_b", UsesB = cell => cell.X != 3,
                Paints = { ["Obstaculo"] = Hex("56507A"), ["Metal"] = Hex("8C88AC"), ["Oscuro"] = Hex("28233F"), ["Linea"] = Hex("8B5CF0"), ["Piso"] = Hex("2A2444") }
            },
            ["glaciar"] = new ArenaLook
            {
                Back = Hex("121C28"), Ground = Hex("3F566B"), Tile = Hex("3A4C5E"), TileAlt = Hex("324354"), WallA = "glaciar_a", WallB = "glaciar_b", UsesB = cell => cell.X % 2 == 1,
                Paints = { ["Obstaculo"] = Hex("86BEDB"), ["Metal"] = Hex("6F8AA3"), ["Oscuro"] = Hex("3A4C60"), ["Linea"] = Hex("B5DDF2"), ["Cuerpo"] = Hex("E6F0F7"), ["Piso"] = Hex("3A4C5E") }
            }
        };

        public static ArenaLook Of(string id) => Looks.TryGetValue(id, out var look) ? look : Looks["central"];

        /// <summary>Plano chico de la arena: obstáculos, depósitos y dónde arranca cada uno.</summary>
        public static VisualElement Map(Board board, float size)
        {
            var look = Of(board.Id);
            var map = Ui.Box(Palette.Art).Size(size, size);
            map.pickingMode = PickingMode.Ignore;
            map.generateVisualContent += context =>
            {
                var p = context.painter2D;
                float step = size / board.Width;
                void Square(Cell cell, float inset, Color color)
                {
                    float x = cell.X * step, y = (board.Height - 1 - cell.Y) * step, a = inset, b = step - inset;
                    p.fillColor = color;
                    p.BeginPath();
                    p.MoveTo(new Vector2(x + a, y + a)); p.LineTo(new Vector2(x + b, y + a)); p.LineTo(new Vector2(x + b, y + b)); p.LineTo(new Vector2(x + a, y + b));
                    p.ClosePath();
                    p.Fill();
                }
                void Dot(Cell cell, float radius, Color color)
                {
                    p.fillColor = color;
                    p.BeginPath();
                    p.Arc(new Vector2((cell.X + 0.5f) * step, (board.Height - 0.5f - cell.Y) * step), radius, 0, 360);
                    p.Fill();
                }
                for (int x = 0; x < board.Width; x++)
                    for (int y = 0; y < board.Height; y++)
                    {
                        var cell = new Cell(x, y);
                        Square(cell, 0.5f, look.Tile);
                        if (board.IsObstacle(cell)) Square(cell, 1, look.Paints.TryGetValue("Obstaculo", out var wall) ? wall : Palette.Obstacle);
                    }
                foreach (var cell in board.Depots) Dot(cell, step * 0.34f, Palette.Scrap);
                for (int i = 0; i < 2; i++) Dot(board.Starts[i], step * 0.38f, Palette.Of(i));
            };
            return map;
        }

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var color);
            return color;
        }
    }
}
