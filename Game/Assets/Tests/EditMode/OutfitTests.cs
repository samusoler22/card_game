using System.Linq;
using NUnit.Framework;

namespace CardGame.Core.Tests
{
    /// <summary>Segunda tanda de armaduras y piernas.</summary>
    public class OutfitTests
    {
        private static Scenario Near(string mine = "vanta") => new Scenario(mine, "D3", "bastion", "D5");
        private static int Ballistic(Scenario s) => Stats.Defense(s.State, s.Me, DamageType.Ballistic);
        private static int Energy(Scenario s) => Stats.Defense(s.State, s.Me, DamageType.Energy);

        [Test]
        public void ArmadurasPesadas_ProtegenMuchoPeroFrenan()
        {
            var s = new Scenario().Equip(0, "coraza_titan");
            Assert.AreEqual(4, Ballistic(s));
            Assert.AreEqual(0, Energy(s));
            Assert.AreEqual(2, PathFinder.PlannedMove(s.State, 0, s.Plans[0]));
            Assert.IsNotNull(s.Walk(0, "D2", "D3", "D4").Error());
            Assert.IsNull(s.Walk(0, "D2", "D3").Error());
            s.Equip(0, "piernas_carrera");
            Assert.AreEqual(4, PathFinder.PlannedMove(s.State, 0, s.Plans[0]));
        }

        [Test]
        public void AlComprar_ElMovimientoYElDespliegueYaCuentan()
        {
            var s = new Scenario().Buy(0, "coraza_titan").Walk(0, "D2", "D3", "D4");
            Assert.IsNotNull(s.Error());
            s = new Scenario().Buy(0, "patas_reina").Play(0, "muralla", "E3");
            Assert.IsNull(s.Error());
            Assert.IsNotNull(new Scenario().Play(0, "muralla", "E3").Error());
        }

        [Test]
        public void PlacasReactivas_AbsorbenSoloElGolpeMasFuerte()
        {
            // 3 del arma de serie y 5 del misil.
            var s = Near().Equip(0, "placas_reactivas").Shoot(1);
            Assert.AreEqual(34 - 3 - 3, s.Play(1, "misil_cazador", Target.Unit(s.Me.Id)).Resolve().Me.Hp);
            s = Near().Equip(0, "placas_reactivas").Equip(0, "amortiguadores").Shoot(1);
            Assert.AreEqual(34 - 1, s.Resolve().Me.Hp, "siempre hace al menos 1");
        }

        [Test]
        public void Puas_DevuelvenDanoPorCadaAtaque()
        {
            var s = Near().Equip(0, "erizo").Shoot(1);
            s.Play(1, "rafaga", Target.Unit(s.Me.Id)).Resolve();
            Assert.AreEqual(44 - 4, s.Rival.Hp);
            Assert.AreEqual(34 - 2, s.Me.Hp);
        }

        [Test]
        public void VeloYMuro_PremianCorrerOQuedarse()
        {
            // El Rifle Vigía hace 4 con penetración 1: el punto fijo de armadura del Velo no alcanza a frenarlo.
            foreach (var (piece, walk, damage) in new[] { ("muro_andante", false, 2), ("muro_andante", true, 4), ("velo_estela", false, 4), ("velo_estela", true, 1) })
            {
                var s = new Scenario("aguja", "D1", "bastion", "D5").Equip(0, piece).Equip(0, "piernas_carrera").Equip(1, "rifle_vigia");
                if (walk) s.Walk(0, "D2", "D3", "D4");
                int hp = s.Me.Hp;
                s.Shoot(1).Resolve();
                Assert.AreEqual(damage, hp - s.Me.Hp, piece + walk);
            }
        }

        [Test]
        public void Fenix_SeActivaAMediaVida()
        {
            var s = new Scenario().Equip(0, "armadura_fenix");
            Assert.AreEqual(1, Ballistic(s));
            s.Me.Hp = 17;
            Assert.AreEqual(3, Ballistic(s));
            Assert.AreEqual(3, Energy(s));
        }

        [Test]
        public void MantoYChapa_CuentanTropasYChatarraHastaElTope()
        {
            var s = new Scenario().Equip(0, "manto_colonia");
            Assert.AreEqual(0, Energy(s));
            foreach (var cell in new[] { "A1", "B1", "E1", "F1" }) s.Troop(0, "muralla", cell);
            s.Troop(1, "muralla", "G7");
            Assert.AreEqual(3, Energy(s));
            s = new Scenario().Equip(0, "chapa_soldada");
            foreach (var (scrap, guard) in new[] { (2, 1), (3, 2), (8, 3), (30, 4) })
            {
                s.State.Players[0].Scrap = scrap;
                Assert.AreEqual(guard, Ballistic(s), "con " + scrap);
            }
        }

        [Test]
        public void VisorTripodeYCometa_SumanSoloAlAtaqueBasico()
        {
            // Bastión no se mueve: su anclaje descuenta 1 a cada golpe.
            Assert.AreEqual(44 - 3, Near().Equip(0, "visor_tactico").Shoot(0).Resolve().Rival.Hp);
            Assert.AreEqual(44 - 4, Near().Equip(0, "tripode").Shoot(0).Resolve().Rival.Hp);
            Assert.AreEqual(44 - 2, new Scenario(at: "D2", rivalAt: "D5").Equip(0, "tripode").Walk(0, "D3").Shoot(0).Resolve().Rival.Hp);
            Assert.AreEqual(44 - 4, new Scenario(at: "D1", rivalAt: "D6").Equip(0, "botas_cometa").Walk(0, "D2", "D3", "D4").Shoot(0).Resolve().Rival.Hp);
            var s = Near().Equip(0, "visor_tactico").Equip(0, "tripode");
            Assert.AreEqual(44 - 2, s.Play(0, "rafaga", Target.Unit(s.Rival.Id)).Resolve().Rival.Hp);
        }

        [Test]
        public void Ingresos_ChatarraEnergiaYReparacion()
        {
            var plain = new Scenario().Resolve();
            var s = new Scenario().Equip(0, "coraza_recolectora").Equip(0, "piernas_recolectoras").Resolve();
            Assert.AreEqual(plain.State.Players[0].Scrap + 2, s.State.Players[0].Scrap);
            s = new Scenario();
            s.State.Turn = 2;
            int energy = s.Resolve().State.Players[0].Energy;
            s = new Scenario().Equip(0, "reactor_portatil");
            s.State.Turn = 2;
            Assert.AreEqual(energy + 1, s.Resolve().State.Players[0].Energy);
            s = new Scenario().Equip(0, "nucleo_vital").Equip(0, "piernas_reparadoras");
            s.Me.Hp = 20;
            Assert.AreEqual(23, s.Resolve().Me.Hp);
        }

        [Test]
        public void Barreminas_RompenLaMinaSinDanoNiFreno()
        {
            var s = new Scenario().Equip(0, "barreminas").Walk(0, "D2", "D3", "D4");
            s.State.Mines.Add(new Mine { Owner = 1, Cell = Cell.Parse("D3"), CardId = "cepo" });
            s.Resolve();
            Assert.AreEqual(34, s.Me.Hp);
            Assert.AreEqual(Cell.Parse("D4"), s.Me.Cell);
            Assert.IsTrue(s.Has(EventType.MineDestroyed));
            Assert.AreEqual(0, s.State.Mines.Count);
        }

        [Test]
        public void CadaPieza_HaceAlgoYTieneMejora()
        {
            var plain = new PieceDef();
            foreach (var piece in Catalog.Default().Pieces.Values.Where(p => p.Attack == null))
            {
                bool useful = typeof(PieceDef).GetFields().Any(f => f.Name != "Cost" && (f.FieldType == typeof(int) || f.FieldType == typeof(bool)) && !Equals(f.GetValue(piece), f.GetValue(plain)));
                Assert.IsTrue(useful, piece.Id);
                Assert.Greater(piece.Upgrade.Armor + piece.Upgrade.Shield + piece.Upgrade.Move, 0, piece.Id);
            }
        }
    }
}
