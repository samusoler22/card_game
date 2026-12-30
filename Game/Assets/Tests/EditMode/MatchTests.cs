using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace CardGame.Core.Tests
{
    public class MatchTests
    {
        private static string DocPath(string file) =>
            Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, "../../docs", file));

        /// <summary>Filas de todas las tablas de un documento, sin negritas.</summary>
        private static List<string[]> Rows(string file) => File.ReadAllLines(DocPath(file))
            .Where(line => line.StartsWith("|")).Select(line => line.Replace("**", "").Trim('|').Split('|').Select(x => x.Trim()).ToArray()).ToList();

        /// <summary>Mazo de la columna que lleva ese nombre, en cualquiera de las tablas de mazos.</summary>
        private static Loadout DocDeck(string deck, string main)
        {
            var catalog = Catalog.Default();
            var loadout = new Loadout { MainId = main };
            int column = -1;
            foreach (var row in Rows("cartas.md"))
            {
                if (row[0] == "Carta") column = Array.FindIndex(row, cell => cell.EndsWith(": " + deck));
                else if (column > 0 && row.Length > column && catalog.Cards.Values.FirstOrDefault(c => c.Name == row[0]) is CardDef card && int.TryParse(row[column], out int copies))
                    loadout.Deck.AddRange(Enumerable.Repeat(card.Id, copies));
            }
            loadout.Hangar.AddRange(new[] { "canon_riel", "enjambre_plasma", "blindaje_compuesto", "escudo_fase", "propulsores", "orugas", "ejecutor", "erizo" });
            return loadout;
        }

        private static MatchState NewMatch(uint seed) =>
            MatchFactory.Create(Catalog.Default(), Board.Default(), DocDeck("Asalto veloz", "vanta"), DocDeck("Línea firme", "bastion"), seed);

        // ---------- Documentos ----------

        [Test]
        public void Documentos_CoincidenConElCodigo()
        {
            var catalog = Catalog.Default();
            var cards = Rows("cartas.md");
            foreach (var card in catalog.Cards.Values)
                Assert.IsTrue(cards.Any(r => r[0] == card.Name && r[1] == card.Energy.ToString()), "costo de " + card.Name);
            foreach (var piece in catalog.Pieces.Values)
                Assert.IsTrue(cards.Any(r => r[0] == piece.Name && r[1] == piece.Cost.ToString()), "costo de " + piece.Name);
            for (int i = 0; i < catalog.StarterLoadouts.Count; i++)
                CollectionAssert.AreEquivalent(catalog.StarterLoadouts[i].Deck, DocDeck(catalog.StarterLoadouts[i].Name, "vanta").Deck, "mazo " + catalog.StarterLoadouts[i].Name);
            var units = Rows("personajes.md");
            foreach (var main in catalog.Mains.Values)
                Assert.IsTrue(units.Any(r => r[0] == main.Name && r[2] == main.Hp.ToString() && r[3] == main.Move.ToString()), main.Name);
            foreach (var troop in catalog.Cards.Values.Where(c => c.Troop != null).Select(c => c.Troop))
                Assert.IsTrue(units.Any(r => r[0] == troop.Name && r[2].Split(' ')[0] == troop.Hp.ToString() && r[3] == troop.Move.ToString()), troop.Name);
        }

        // ---------- Preparación ----------

        [Test]
        public void Inicio_ManoEnergiaYPosiciones()
        {
            var state = NewMatch(1);
            foreach (var player in state.Players)
            {
                Assert.AreEqual(4, player.Hand.Count);
                Assert.AreEqual(16, player.Deck.Count);
                Assert.AreEqual(2, player.Energy);
                Assert.AreEqual(0, player.Scrap);
            }
            Assert.AreEqual(Cell.Parse("D1"), state.MainOf(0).Cell);
            Assert.AreEqual(Cell.Parse("D7"), state.MainOf(1).Cell);
        }

        [Test]
        public void CambioDeMano_UnaSolaVezYSinPerderCartas()
        {
            var state = NewMatch(3);
            var rival = string.Join(",", state.Players[1].Hand);
            MatchFactory.Mulligan(state, 0);
            Assert.AreEqual(4, state.Players[0].Hand.Count);
            Assert.AreEqual(16, state.Players[0].Deck.Count);
            Assert.AreEqual(rival, string.Join(",", state.Players[1].Hand));
            Assert.Throws<InvalidOperationException>(() => MatchFactory.Mulligan(state, 0));
        }

        [Test]
        public void Armado_RechazaMazosYHangaresInvalidos()
        {
            var catalog = Catalog.Default();
            Assert.IsNull(MatchFactory.Validate(catalog, DocDeck("Asalto veloz", "vanta")));
            Assert.IsNull(MatchFactory.Validate(catalog, DocDeck("Línea firme", "bastion")));
            var shortDeck = DocDeck("Asalto veloz", "vanta");
            shortDeck.Deck.RemoveAt(0);
            Assert.IsNotNull(MatchFactory.Validate(catalog, shortDeck));
            var copies = DocDeck("Asalto veloz", "vanta");
            copies.Deck[copies.Deck.FindIndex(id => id == "granada")] = "rafaga";
            Assert.IsNotNull(MatchFactory.Validate(catalog, copies));
            var hangar = DocDeck("Asalto veloz", "vanta");
            hangar.Hangar[0] = hangar.Hangar[1];
            Assert.IsNotNull(MatchFactory.Validate(catalog, hangar));
        }

        // ---------- Partidas completas al azar ----------

        [Test]
        public void Partidas_AlAzarTerminanYRespetanLasReglas()
        {
            for (uint seed = 1; seed <= 200; seed++)
            {
                var state = NewMatch(seed);
                var random = new Random((int)seed);
                while (state.Outcome == Outcome.Ongoing)
                {
                    Assert.Less(state.Turn, 25, "semilla " + seed);
                    state = TurnResolver.Resolve(state, RandomPlan(state, 0, random), RandomPlan(state, 1, random)).State;
                    CheckInvariants(state, seed);
                }
            }
        }

        [Test]
        public void MismaSemillaYPlanes_MismoResultado()
        {
            for (uint seed = 1; seed <= 20; seed++) Assert.AreEqual(Replay(seed), Replay(seed));
            Assert.AreNotEqual(Replay(1), Replay(2));
        }

        private static string Replay(uint seed)
        {
            var state = NewMatch(seed);
            var random = new Random((int)seed);
            var log = new List<string>();
            while (state.Outcome == Outcome.Ongoing)
            {
                var result = TurnResolver.Resolve(state, RandomPlan(state, 0, random), RandomPlan(state, 1, random));
                state = result.State;
                log.AddRange(result.Events.Select(e => e.ToString()));
                log.Add(state.Fingerprint());
            }
            return string.Join("\n", log);
        }

        private static void CheckInvariants(MatchState state, uint seed)
        {
            string where = $"semilla {seed}, turno {state.Turn}";
            Assert.AreEqual(state.Units.Count, state.Units.Select(u => u.Cell).Distinct().Count(), "una unidad por casilla, " + where);
            foreach (var unit in state.Units)
            {
                Assert.IsTrue(state.Board.IsOpen(unit.Cell), where);
                Assert.LessOrEqual(unit.Hp, unit.MaxHp, where);
            }
            for (int p = 0; p < 2; p++)
            {
                var player = state.Players[p];
                Assert.GreaterOrEqual(player.Energy, 0, where);
                Assert.GreaterOrEqual(player.Scrap, 0, where);
                Assert.LessOrEqual(player.Hand.Count, 8, where);
                Assert.LessOrEqual(state.TroopCount(p), 4, where);
                Assert.AreEqual(8, player.Hangar.Count + player.Equipped.Count(id => id != null), "piezas, " + where);
            }
        }

        /// <summary>Agrega decisiones al azar y conserva solo las que dejan el plan válido.</summary>
        private static PlayerPlan RandomPlan(MatchState state, int p, Random random)
        {
            var plan = new PlayerPlan();
            var player = state.Players[p];
            bool Valid() => PlanValidator.Validate(state, p, plan) == null;

            if (player.Hangar.Count > 0 && random.Next(2) == 0)
            {
                plan.BuyPiece = player.Hangar[random.Next(player.Hangar.Count)];
                if (!Valid()) plan.BuyPiece = null;
                plan.ExtraPiece = player.Hangar[random.Next(player.Hangar.Count)];
                if (!Valid()) plan.ExtraPiece = null;
            }
            for (int i = 0; i < player.Hand.Count; i++)
            {
                plan.Cards.Add(new CardPlay(i, RandomTarget(state, random)));
                if (!Valid()) plan.Cards.RemoveAt(plan.Cards.Count - 1);
            }
            var cell = state.MainOf(p).Cell;
            for (int i = 0; i < 6; i++)
            {
                var next = cell.Step(Board.Directions[random.Next(4)]);
                plan.Path.Add(next);
                if (Valid()) cell = next;
                else plan.Path.RemoveAt(plan.Path.Count - 1);
            }
            for (int i = 0; i < 5 && plan.BasicAttack == null; i++)
            {
                plan.BasicAttack = RandomTarget(state, random);
                if (!Valid()) plan.BasicAttack = null;
            }
            return plan;
        }

        private static Target RandomTarget(MatchState state, Random random) => new Target
        {
            UnitId = state.Units[random.Next(state.Units.Count)].Id,
            Cell = new Cell(random.Next(7), random.Next(7)),
            Direction = (Direction)random.Next(4)
        };
    }
}
