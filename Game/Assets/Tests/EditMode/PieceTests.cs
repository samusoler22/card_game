using NUnit.Framework;

namespace CardGame.Core.Tests
{
    public class PieceTests
    {
        private static Scenario Duel(string at = "D3") => new Scenario(at: at).Walk(1, "D6");

        [Test]
        public void ArmaDeSerie_Hace3() => Assert.AreEqual(41, Duel().Shoot(0).Resolve().Rival.Hp);

        [Test]
        public void CanonRiel_LineaConPenetracion()
        {
            var s = Duel("D1").Equip(0, "canon_riel").Equip(1, "blindaje_compuesto").Basic(0, Target.Toward(Direction.North)).Resolve();
            Assert.AreEqual(39, s.Rival.Hp);
        }

        [Test]
        public void CanonRiel_SuPenetracionNoValeParaCartas()
        {
            var s = Duel().Equip(0, "canon_riel").Equip(1, "blindaje_compuesto");
            s.Play(0, "misil_cazador", Target.Unit(s.Rival.Id)).Resolve();
            Assert.AreEqual(41, s.Rival.Hp);
        }

        [Test]
        public void EnjambreDePlasma_EnergiaAAlcance4() =>
            Assert.AreEqual(40, Duel("D2").Equip(0, "enjambre_plasma").Equip(1, "blindaje_compuesto").Shoot(0).Resolve().Rival.Hp);

        [Test]
        public void MorteroNova_IgnoraObstaculosYPegaEnCruz()
        {
            var s = new Scenario(at: "C3", rivalAt: "C6").Walk(1, "C5").Equip(0, "mortero_nova");
            Assert.AreEqual(40, s.Basic(0, Target.At(Cell.Parse("C5"))).Resolve().Rival.Hp);
            var near = new Scenario(at: "C3", rivalAt: "C6").Walk(1, "D6").Equip(0, "mortero_nova");
            Assert.AreEqual(40, near.Basic(0, Target.At(Cell.Parse("D5"))).Resolve().Rival.Hp);
        }

        [Test]
        public void Blindaje_Reduce2Balistico() =>
            Assert.AreEqual(43, Duel().Equip(1, "blindaje_compuesto").Shoot(0).Resolve().Rival.Hp);

        [Test]
        public void EscudoDeFase_Reduce2Energia() =>
            Assert.AreEqual(42, Duel().Equip(1, "escudo_fase").Equip(0, "enjambre_plasma").Shoot(0).Resolve().Rival.Hp);

        [Test]
        public void PlacaMixta_DefiendeAmbosYRepara1()
        {
            var ballistic = Duel().Equip(1, "placa_mixta");
            ballistic.Rival.Hp = 40;
            Assert.AreEqual(40 + 1 - 2, ballistic.Shoot(0).Resolve().Rival.Hp);
            var energy = Duel().Equip(1, "placa_mixta").Equip(0, "enjambre_plasma");
            Assert.AreEqual(41, energy.Shoot(0).Resolve().Rival.Hp);
        }

        [Test]
        public void Propulsores_PermitenUnaCasillaMasElMismoTurno()
        {
            var s = new Scenario().Buy(0, "propulsores").Walk(0, "D2", "D3", "D4", "D5").Resolve();
            Assert.AreEqual(Cell.Parse("D5"), s.Me.Cell);
        }

        [Test]
        public void Orugas_ArmaduraEInmunidadAEmpujeYEmp()
        {
            var s = new Scenario(at: "D4", rivalAt: "D6").Equip(1, "orugas").Walk(1, "D5");
            s.Play(0, "golpe_piston", Target.Unit(s.Rival.Id)).Play(0, "pulso_emp", Target.Unit(s.Rival.Id)).Resolve();
            Assert.AreEqual(40, s.Rival.Hp);
            Assert.AreEqual(Cell.Parse("D5"), s.Rival.Cell);
            Assert.IsTrue(s.Has(EventType.EffectResisted));
            Assert.IsFalse(s.Has(EventType.Pushed));
        }

        [Test]
        public void Saltadoras_AtraviesanObstaculosYUnidades()
        {
            var s = new Scenario(at: "C2").Equip(0, "saltadoras");
            s.Troop(1, "muralla", "C3");
            s.Walk(0, "C3", "C4", "C5").Resolve();
            Assert.AreEqual(Cell.Parse("C5"), s.Me.Cell);
        }

        [Test]
        public void Saltadoras_NoPuedenTerminarEnObstaculo() =>
            Assert.IsNotNull(new Scenario(at: "C2").Equip(0, "saltadoras").Walk(0, "C3", "C4").Error());

        [Test]
        public void Saltadoras_SiLasFrenanVuelvenALaUltimaCasillaLibre()
        {
            var s = new Scenario(at: "C2", rivalAt: "D4").Equip(0, "saltadoras").Walk(0, "C3", "C4", "C5");
            s.Play(1, "pulso_emp", Target.Unit(s.Me.Id)).Resolve();
            Assert.AreEqual(Cell.Parse("C3"), s.Me.Cell);
            var blocked = new Scenario(at: "C2", rivalAt: "D6").Equip(0, "saltadoras").Walk(0, "C3", "C4", "C5").Play(1, "muralla", "C5").Resolve();
            Assert.AreEqual(Cell.Parse("C3"), blocked.Me.Cell);
        }

        [Test]
        public void Saltadoras_NoPisanMinasEnElAire()
        {
            var s = new Scenario(at: "C2", rivalAt: "D4").Equip(0, "saltadoras").Walk(0, "C3", "D3").Play(1, "mina", "C3").Resolve();
            Assert.AreEqual(34, s.Me.Hp);
        }

        [Test]
        public void Cambio_DevuelveLaMitadYLaPiezaVuelveAlHangar()
        {
            var s = new Scenario().Equip(0, "blindaje_compuesto").Buy(0, "escudo_fase");
            s.State.Players[0].Scrap = 3;
            s.Resolve();
            var me = s.State.Players[0];
            Assert.AreEqual(2, me.Scrap, "3 - (5 - 2) + 2 de ingreso");
            Assert.AreEqual("escudo_fase", me.Equipped[(int)Slot.Armor]);
            Assert.AreEqual(new[] { "blindaje_compuesto" }, me.Hangar.ToArray());
        }

        [Test]
        public void Compra_SinChatarraSuficienteNoVale()
        {
            var s = new Scenario().Buy(0, "canon_riel");
            s.State.Players[0].Scrap = 5;
            Assert.IsNotNull(s.Error());
        }

        [Test]
        public void Catalogo_Tiene9Piezas() => Assert.AreEqual(9, Catalog.Default().Pieces.Count);
    }
}
