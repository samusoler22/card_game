using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CardGame.Core.Tests
{
    public class BoardTests
    {
        private readonly Board _board = Board.Default();

        [TestCase("D1", "D7", true, TestName = "Linea_ColumnaCentralLibre")]
        [TestCase("A3", "C3", false, TestName = "Linea_ObstaculoEnMedio")]
        [TestCase("E5", "D4", true, TestName = "Linea_RozarEsquinaNoCorta")]
        [TestCase("A2", "C4", false, TestName = "Linea_DiagonalAtraviesaObstaculo")]
        [TestCase("B2", "B3", true, TestName = "Linea_ElDestinoNoCuentaComoObstaculo")]
        public void LineOfSight(string from, string to, bool expected)
        {
            Assert.AreEqual(expected, _board.HasLineOfSight(Cell.Parse(from), Cell.Parse(to)));
            Assert.AreEqual(expected, _board.HasLineOfSight(Cell.Parse(to), Cell.Parse(from)), "debe ser simétrica");
        }

        [Test]
        public void Arenas_SonParejasYSinLugaresCerrados()
        {
            Assert.AreEqual(4, Board.All.Count);
            CollectionAssert.AllItemsAreUnique(Board.All.Select(b => b.Id));
            foreach (var board in Board.All)
            {
                Assert.AreSame(board, Board.Find(board.Id));
                Assert.AreEqual(board.Starts[1], new Cell(6 - board.Starts[0].X, 6 - board.Starts[0].Y), board.Id);
                var seen = new HashSet<Cell> { board.Starts[0] };
                var queue = new Queue<Cell>(seen);
                while (queue.Count > 0)
                {
                    var cell = queue.Dequeue();
                    foreach (var direction in Board.Directions)
                        if (board.IsOpen(cell.Step(direction)) && seen.Add(cell.Step(direction))) queue.Enqueue(cell.Step(direction));
                }
                Assert.AreEqual(49 - board.Obstacles.Count, seen.Count, board.Id + ": hay casillas a las que no se llega");
                foreach (var cell in board.Depots.Concat(board.Starts)) Assert.IsTrue(board.IsOpen(cell), board.Id + " " + cell);
                for (int x = 0; x < 7; x++)
                    for (int y = 0; y < 7; y++)
                    {
                        Cell cell = new Cell(x, y), mirror = new Cell(6 - x, 6 - y);
                        Assert.AreEqual(board.IsObstacle(cell), board.IsObstacle(mirror), $"{board.Id} {cell}");
                        Assert.AreEqual(board.IsDepot(cell), board.IsDepot(mirror), $"{board.Id} {cell}");
                    }
            }
        }

        [Test]
        public void Rivales_TienenArenaQueExiste()
        {
            foreach (var rival in Catalog.Default().Rivals) Assert.AreEqual(rival.Arena, Board.Find(rival.Arena).Id, rival.Name);
        }

        [Test]
        public void Distancia_EsOrtogonal() => Assert.AreEqual(5, Cell.Parse("A1").DistanceTo(Cell.Parse("C4")));
    }
}
