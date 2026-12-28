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
        public void Arena_EsSimetricaAlGirarla()
        {
            for (int x = 0; x < 7; x++)
                for (int y = 0; y < 7; y++)
                {
                    Cell cell = new Cell(x, y), mirror = new Cell(6 - x, 6 - y);
                    Assert.AreEqual(_board.IsObstacle(cell), _board.IsObstacle(mirror));
                    Assert.AreEqual(_board.IsDepot(cell), _board.IsDepot(mirror));
                }
        }

        [Test]
        public void Distancia_EsOrtogonal() => Assert.AreEqual(5, Cell.Parse("A1").DistanceTo(Cell.Parse("C4")));
    }
}
