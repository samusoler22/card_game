using System;
using System.Linq;
using NUnit.Framework;

namespace CardGame.Core.Tests
{
    public class RulesTests
    {
        private static Cell C(string name) => Cell.Parse(name);

        // ---------- Turno de ejemplo de docs/mecanicas.md ----------

        [Test]
        public void EjemploDelDocumento_DaLosMismosNumeros()
        {
            var s = new Scenario(at: "C2", rivalAt: "D6", energy: 6).Equip(1, "blindaje_compuesto");
            s.Me.Hp = 30;
            s.Rival.Hp = 34;
            s.State.Players[0].Scrap = 5;
            s.State.Players[1].Scrap = 3;
            var bird = s.Troop(1, "colibri", "E5");
            s.Buy(0, "enjambre_plasma").Play(0, "sobremarcha").Play(0, "colibri", "B2").Play(0, "rafaga", Target.Unit(s.Rival.Id))
                .Walk(0, "D2", "D3", "D4").Shoot(0);
            s.Play(1, "muralla", "D5").Play(1, "granada", "D3").Shoot(1);
            s.Resolve();

            Assert.AreEqual(28, s.Rival.Hp);
            Assert.AreEqual(23, s.Me.Hp);
            Assert.AreEqual(C("D4"), s.Me.Cell);
            Assert.AreEqual(C("E5"), s.Find(bird).Cell);
            Assert.AreEqual(3, s.State.Players[0].Scrap);
            Assert.AreEqual(5, s.State.Players[1].Scrap);
            Assert.AreEqual(7, s.State.Players[0].Energy);
        }

        // ---------- Pasivas ----------

        [Test]
        public void Estela_ReduceSoloElGolpeMasFuerte()
        {
            var s = new Scenario(at: "D1", rivalAt: "D6").Walk(0, "D2", "D3", "D4").Shoot(1);
            s.Play(1, "misil_cazador", Target.Unit(s.Me.Id)).Resolve();
            Assert.AreEqual(34 - 3 - 3, s.Me.Hp);
        }

        [Test]
        public void Estela_NoValeConDosCasillas()
        {
            var s = new Scenario(at: "D2", rivalAt: "D6").Walk(0, "D3", "D4").Shoot(1).Resolve();
            Assert.AreEqual(31, s.Me.Hp);
        }

        [Test]
        public void Anclaje_SumaDefensasSoloSiNoSeMovio()
        {
            Assert.AreEqual(42, new Scenario(at: "D4").Shoot(0).Resolve().Rival.Hp);
            Assert.AreEqual(41, new Scenario(at: "D4").Walk(1, "D6").Shoot(0).Resolve().Rival.Hp);
        }

        // ---------- Choques ----------

        [Test]
        public void Principales_ALaMismaCasillaFrenanAntes()
        {
            var s = new Scenario(at: "D3", rivalAt: "D5").Walk(0, "D4").Walk(1, "D4").Resolve();
            Assert.AreEqual(C("D3"), s.Me.Cell);
            Assert.AreEqual(C("D5"), s.Rival.Cell);
        }

        [Test]
        public void Principales_QueSeCruzanFrenan()
        {
            var s = new Scenario(at: "D4", rivalAt: "D5").Walk(0, "D5").Walk(1, "D4").Resolve();
            Assert.AreEqual(C("D4"), s.Me.Cell);
            Assert.AreEqual(C("D5"), s.Rival.Cell);
        }

        [Test]
        public void Principal_PuedeSeguirAlQueSeVaPeroNoAlQuieto()
        {
            var follow = new Scenario(at: "D4", rivalAt: "D5").Walk(0, "D5").Walk(1, "D6").Resolve();
            Assert.AreEqual(C("D5"), follow.Me.Cell);
            var still = new Scenario(at: "D4", rivalAt: "D5").Walk(0, "D5").Resolve();
            Assert.AreEqual(C("D4"), still.Me.Cell);
        }

        [Test]
        public void TropaRecienDesplegada_CierraElPaso()
        {
            var s = new Scenario(at: "D2", rivalAt: "D6").Walk(0, "D3", "D4", "D5").Play(1, "muralla", "D5").Resolve();
            Assert.AreEqual(C("D4"), s.Me.Cell);
            Assert.IsTrue(s.Has(EventType.MoveBlocked));
        }

        [Test]
        public void Despliegues_EnLaMismaCasillaSeAnulanYVuelvenALaMano()
        {
            var s = new Scenario(at: "D3", rivalAt: "D6").Play(0, "colibri", "D5").Play(1, "muralla", "D5").Resolve();
            Assert.IsNull(s.At("D5"));
            Assert.AreEqual("colibri", s.State.Players[0].Hand.Single());
            Assert.AreEqual("muralla", s.State.Players[1].Hand.Single());
        }

        [Test]
        public void TropasRivales_ALaMismaCasillaFrenan()
        {
            var s = new Scenario(at: "A1", rivalAt: "G7");
            var mine = s.Troop(0, "chatarrero", "D3");
            var theirs = s.Troop(1, "chatarrero", "D5");
            s.Resolve();
            Assert.AreEqual(C("D3"), s.Find(mine).Cell);
            Assert.AreEqual(C("D5"), s.Find(theirs).Cell);
        }

        [Test]
        public void TropasPropias_ALaMismaCasillaPasaLaMasAntigua()
        {
            var s = new Scenario(at: "A1", rivalAt: "G7");
            var first = s.Troop(0, "chatarrero", "D3");
            var second = s.Troop(0, "chatarrero", "D5");
            s.Resolve();
            Assert.AreEqual(C("D4"), s.Find(first).Cell);
            Assert.AreNotEqual(C("D4"), s.Find(second).Cell);
        }

        // ---------- Tropas ----------

        [Test]
        public void Colibri_AvanzaHastaTenerAlcanceYDispara()
        {
            var s = new Scenario(rival: "vanta");
            var bird = s.Troop(0, "colibri", "D3");
            s.Resolve();
            Assert.AreEqual(C("D5"), s.Find(bird).Cell);
            Assert.AreEqual(32, s.Rival.Hp);
        }

        [Test]
        public void Lince_PriorizaAlPrincipal()
        {
            var s = new Scenario(rival: "vanta");
            s.Troop(0, "lince", "D4");
            var bait = s.Troop(1, "muralla", "D5");
            s.Resolve();
            Assert.AreEqual(31, s.Rival.Hp);
            Assert.AreEqual(12, s.Find(bait).Hp);
        }

        [Test]
        public void Muralla_NoSeMueveNiAtaca()
        {
            var s = new Scenario(rival: "vanta");
            var wall = s.Troop(0, "muralla", "D6");
            s.Resolve();
            Assert.AreEqual(C("D6"), s.Find(wall).Cell);
            Assert.AreEqual(34, s.Rival.Hp);
        }

        [Test]
        public void Chatarrero_OcupaElDepositoYDaChatarra()
        {
            var s = new Scenario();
            s.Troop(0, "chatarrero", "D2");
            s.State.Players[0].Scrap = 0;
            s.Resolve();
            Assert.IsNotNull(s.At("D4"));
            Assert.AreEqual(3, s.State.Players[0].Scrap);
        }

        [Test]
        public void Nodriza_ReparaAlMasDanadoYSigueAlPrincipal()
        {
            var s = new Scenario(at: "D2");
            s.Me.Hp = 30;
            var nurse = s.Troop(0, "nodriza", "D1");
            var wall = s.Troop(0, "muralla", "C1", hp: 10);
            s.Walk(0, "D3", "D4", "D5").Resolve();
            Assert.AreEqual(32, s.Me.Hp);
            Assert.AreEqual(10, s.Find(wall).Hp);
            Assert.AreEqual(C("D3"), s.Find(nurse).Cell);
        }

        [Test]
        public void Faro_SumaDanoAAliadosCercanosDesdeElTurnoSiguiente()
        {
            var s = new Scenario(at: "D4").Walk(1, "D6").Play(0, "faro", "D3").Shoot(0).Resolve();
            Assert.AreEqual(41, s.Rival.Hp);
            s.Walk(1, "D7").Shoot(0).Resolve();
            Assert.AreEqual(37, s.Rival.Hp);
        }

        // ---------- Daño, cierre y victoria ----------

        [TestCase(3, 2, 0, 1), TestCase(5, 2, 2, 5), TestCase(5, 1, 2, 5), TestCase(3, 9, 0, 1)]
        public void Formula_DeDano(int damage, int defense, int penetration, int expected) =>
            Assert.AreEqual(expected, Stats.FinalDamage(damage, defense, penetration));

        [Test]
        public void UnidadSinVida_TodaviaAtacaYSuBajaDaChatarra()
        {
            var s = new Scenario(at: "D4", rivalAt: "A7");
            s.State.Players[0].Scrap = 0;
            var bird = s.Troop(1, "colibri", "D5", hp: 1);
            s.Basic(0, Target.Unit(bird.Id)).Resolve();
            Assert.IsNull(s.Find(bird));
            Assert.AreEqual(32, s.Me.Hp);
            Assert.AreEqual(bird.Id, s.Events.Single(e => e.Type == EventType.Destroyed).UnitId);
            Assert.AreEqual(4, s.State.Players[0].Scrap, "2 + depósito + baja");
        }

        [Test]
        public void Victoria_AlDestruirAlPrincipal()
        {
            var s = new Scenario(at: "D4").Walk(1, "D6");
            s.Rival.Hp = 3;
            Assert.AreEqual(Outcome.Player0Wins, s.Shoot(0).Resolve().State.Outcome);
            Assert.IsNotNull(s.Error());
        }

        [TestCase(1, 2, Outcome.Player1Wins), TestCase(2, 1, Outcome.Player0Wins), TestCase(2, 2, Outcome.Draw)]
        public void SiCaenAmbos_GanaElDeMenosDanoSobrante(int mine, int theirs, Outcome expected)
        {
            var s = new Scenario(at: "D3", rival: "vanta", rivalAt: "D6");
            s.Me.Hp = mine;
            s.Rival.Hp = theirs;
            Assert.AreEqual(expected, s.Shoot(0).Shoot(1).Resolve().State.Outcome);
        }

        [TestCase(-1, 0), TestCase(0, 2), TestCase(1, 4), TestCase(2, 6)]
        public void Cierre_QuitaVidaCrecienteAPartirDelTurnoLimite(int offset, int loss)
        {
            var s = new Scenario();
            s.State.Turn = s.State.Catalog.Rules.OverloadTurn + offset;
            s.Resolve();
            Assert.AreEqual(34 - loss, s.Me.Hp);
            Assert.AreEqual(44 - loss, s.Rival.Hp);
        }

        [Test]
        public void Robo_RespetaManoLlenaYMazoVacio()
        {
            var s = new Scenario();
            s.State.Players[0].Hand.AddRange(Enumerable.Repeat("rafaga", 8));
            s.State.Players[0].Deck.Add("mina");
            s.Resolve();
            Assert.AreEqual(8, s.State.Players[0].Hand.Count);
            Assert.AreEqual(1, s.State.Players[0].Deck.Count);
            Assert.AreEqual(0, s.State.Players[1].Hand.Count);
        }

        [Test]
        public void Energia_SubeHasta8()
        {
            var s = new Scenario();
            s.State.Turn = 1;
            for (int turn = 2; turn <= 9; turn++) Assert.AreEqual(Math.Min(8, turn + 1), s.Resolve().State.Players[0].Energy);
        }

        // ---------- Planes inválidos ----------

        [Test]
        public void Plan_RechazaLoQueNoSePuede()
        {
            Assert.IsNotNull(new Scenario(energy: 1).Play(0, "barrera").Error(), "energía");
            Assert.IsNotNull(new Scenario().Walk(0, "D2", "D3", "D4", "D5").Error(), "movimiento");
            Assert.IsNotNull(new Scenario().Walk(0, "E2").Error(), "diagonal");
            Assert.IsNotNull(new Scenario(at: "B2").Walk(0, "B3").Error(), "obstáculo");
            Assert.IsNotNull(new Scenario().Play(0, "muralla", "D4").Error(), "despliegue lejos");
            Assert.IsNotNull(new Scenario(at: "D3").Play(0, "muralla", "D4").Error(), "despliegue en depósito");
            Assert.IsNotNull(new Scenario(at: "B2").Play(0, "muralla", "B3").Error(), "despliegue en obstáculo");
            Assert.IsNotNull(new Scenario().Play(0, "mina", "D2").Play(0, "mina", "D2").Error(), "misma casilla");
            var far = new Scenario();
            Assert.IsNotNull(far.Play(0, "corrosion", Target.Unit(far.Rival.Id)).Error(), "debuff lejos");
            var self = new Scenario();
            Assert.IsNotNull(self.Play(0, "rafaga", Target.Unit(self.Me.Id)).Error(), "atacarse a sí mismo");
        }

        [Test]
        public void Plan_RechazaLaQuintaTropa()
        {
            var s = new Scenario();
            foreach (var cell in new[] { "A1", "B1", "F1", "G1" }) s.Troop(0, "muralla", cell);
            Assert.IsNotNull(s.Play(0, "colibri", "D2").Error());
        }

        [Test]
        public void Resolver_NoAceptaPlanesInvalidosNiModificaElEstado()
        {
            var bad = new Scenario().Walk(0, "E2");
            Assert.Throws<ArgumentException>(() => bad.Resolve());
            var s = new Scenario(at: "D4").Play(0, "granada", "D6").Shoot(0);
            var state = s.State;
            var before = state.Fingerprint();
            s.Resolve();
            Assert.AreEqual(before, state.Fingerprint());
        }
    }
}
