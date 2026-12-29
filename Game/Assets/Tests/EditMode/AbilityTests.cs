using System.Linq;
using NUnit.Framework;

namespace CardGame.Core.Tests
{
    /// <summary>Habilidades de los robots que cambian cómo se juega el turno.</summary>
    public class AbilityTests
    {
        private static Scenario As(string main, string at = "D3", string rivalAt = "D5", int turn = 5)
        {
            var s = new Scenario(main, at, rivalAt: rivalAt);
            // Los que se mueven solos no deben sumar la pasiva de Bastión.
            s.State.Turn = turn;
            s.Rival.Main = s.State.Catalog.Mains["forja"];
            return s;
        }

        private static int Lost(Scenario s) => 44 - s.Rival.Hp;

        // ---------- Dos formas ----------

        [Test]
        public void Jano_AlternaDefensaYAtaque()
        {
            var s = As("jano");
            Assert.AreEqual(2, Stats.Defense(s.State, s.Me, DamageType.Ballistic));
            Assert.AreEqual(2, Stats.Defense(s.State, s.Me, DamageType.Energy));
            Assert.AreEqual(2, Lost(s.Shoot(0).Resolve()), "en defensa pega 1 menos");
            Assert.AreEqual(0, Stats.Defense(s.State, s.Me, DamageType.Ballistic));
            Assert.AreEqual(2 + 5, Lost(s.Shoot(0).Resolve()), "en ataque suma 2");
            Assert.AreEqual(2, Stats.Defense(s.State, s.Me, DamageType.Energy), "vuelve a defensa");
        }

        [Test]
        public void Azor_VuelaUnTurnoYAlSiguienteTiraDeLejos()
        {
            var s = As("azor", "B2", "B7").Walk(0, "B3", "B4", "C4", "D4");
            Assert.IsNull(s.Error(), "vuela sobre los obstáculos y se mueve una más");
            Assert.AreEqual("D4", s.Resolve().Me.Cell.ToString());

            s = As("azor", "B2", "B7", 6).Walk(0, "B3", "B4");
            Assert.IsNotNull(s.Error(), "en tierra no atraviesa obstáculos");
            s.Walk(0, "A2", "A3", "A4");
            Assert.IsNotNull(s.Error(), "y se mueve una menos");
            s = As("azor", "D1", "D6", 6).Shoot(0).Resolve();
            Assert.AreEqual(4, Lost(s), "llega a 5 y suma 1");
            Assert.AreEqual(0, Lost(As("azor", "D1", "D6").Shoot(0).Resolve()), "en vuelo alcanza lo normal");
        }

        [Test]
        public void Azor_LaInterferenciaTambienLoAcorta()
        {
            var s = As("azor", "D1", "D6", 6).Shoot(0).Play(1, "interferencia").Resolve();
            Assert.AreEqual(MissReason.Interference, s.Events.Single(e => e.Type == EventType.AttackMissed).Reason);
        }

        // ---------- Submarino ----------

        [Test]
        public void Nautilo_SumergidoEsquivaGuiadosYDespuesTiraTorpedo()
        {
            var s = As("nautilo").Shoot(1).Resolve();
            Assert.AreEqual(44, s.Me.Hp);
            Assert.AreEqual(MissReason.Submerged, s.Events.Single(e => e.Type == EventType.AttackMissed).Reason);
            Assert.AreEqual(6, Lost(s.Shoot(0).Shoot(1).Resolve()), "3 del arma y 3 del torpedo");
            Assert.AreEqual(41, s.Me.Hp, "en la superficie le pegan");
            Assert.AreEqual(9, Lost(s.Shoot(0).Resolve()), "el torpedo es uno solo");
        }

        [Test]
        public void Nautilo_NoSeSumergeSiAtacaNiDosTurnosSeguidos()
        {
            Assert.AreEqual(41, As("nautilo").Shoot(0).Shoot(1).Resolve().Me.Hp);
            Assert.AreEqual(41, As("nautilo").Play(0, "rafaga", Target.Unit(2)).Shoot(1).Resolve().Me.Hp, "una carta de ataque también lo delata");
            Assert.AreEqual(41, As("nautilo").Resolve().Shoot(1).Resolve().Me.Hp, "tiene que salir a la superficie");
            Assert.AreEqual(44, As("nautilo").Resolve().Resolve().Shoot(1).Resolve().Me.Hp, "y después puede volver a bajar");
        }

        [Test]
        public void Nautilo_LosAtaquesFijosLoAlcanzan() =>
            Assert.AreEqual(40, As("nautilo").Play(1, "granada", "D3").Resolve().Me.Hp);

        // ---------- Parca ----------

        [Test]
        public void Parca_RemataYSeReparaConCadaCaido()
        {
            var s = As("parca");
            s.Rival.Hp = 6;
            s.Me.Hp = 20;
            s.Shoot(0).Resolve();
            Assert.AreEqual(Outcome.Player0Wins, s.State.Outcome);

            s = As("parca");
            s.Rival.Hp = 7;
            Assert.AreEqual(4, s.Shoot(0).Resolve().Rival.Hp, "con 4 sobrevive");

            s = As("parca");
            s.Me.Hp = 20;
            s.Troop(0, "colibri", "A1", 1).Hp = 0;
            s.Troop(1, "colibri", "A7", 1).Hp = 0;
            Assert.AreEqual(24, s.Resolve().Me.Hp, "cuentan los propios y los rivales");
        }

        // ---------- Piraña ----------

        [Test]
        public void Pirana_MuerdeUnaVezACadaRivalQueRoza()
        {
            var s = As("pirana", "C2", "D3");
            var troop = s.Troop(1, "muralla", "B2");
            s.Walk(0, "C3").Resolve();
            Assert.AreEqual(2, Lost(s));
            Assert.AreEqual(12, s.Find(troop).Hp, "solo muerde al moverse, donde llega");
            s = As("pirana", "C1", "D2").Walk(0, "C2", "C3", "D3").Resolve();
            Assert.AreEqual(2, Lost(s), "una sola vez por turno");
            Assert.AreEqual(0, Lost(As("pirana", "C3", "D3").Resolve()), "quieta no muerde");
        }

        // ---------- Brasa ----------

        [Test]
        public void Brasa_RenaceUnaVezYQuemaAlLado()
        {
            var s = As("brasa", "D3", "D4");
            s.Me.Hp = 2;
            s.Shoot(1).Resolve();
            Assert.AreEqual(Outcome.Ongoing, s.State.Outcome);
            Assert.AreEqual(10, s.Me.Hp);
            Assert.AreEqual(4, Lost(s));
            Assert.IsTrue(s.Has(EventType.Reborn));
            Assert.IsFalse(s.Has(EventType.Destroyed));
            s.Me.Hp = 2;
            Assert.AreEqual(Outcome.Player1Wins, s.Shoot(1).Resolve().State.Outcome);
        }

        [Test]
        public void Brasa_DosQueSeQuemanRenacenIgual()
        {
            var s = As("brasa", "D3", "D4");
            s.Rival.Main = s.State.Catalog.Mains["brasa"];
            s.Me.Hp = s.Rival.Hp = 2;
            s.Shoot(0).Shoot(1).Resolve();
            Assert.AreEqual(Outcome.Ongoing, s.State.Outcome);
            Assert.AreEqual(6, s.Me.Hp);
            Assert.AreEqual(6, s.Rival.Hp);
        }

        // ---------- Nemea ----------

        [Test]
        public void Nemea_SaltaSobreLoQueGolpeaYLoFrena()
        {
            var s = As("nemea", "D1", "D3");
            s.State.Players[0].Equipped[0] = null;
            s.Shoot(0).Resolve();
            Assert.AreEqual("D2", s.Me.Cell.ToString());
            Assert.AreEqual(1, PathFinder.PlannedMove(s.State, 1, s.Plans[1]));
            s = As("nemea", "D1", "D3").Equip(1, "orugas").Shoot(0).Resolve();
            Assert.AreEqual("D2", s.Me.Cell.ToString(), "salta igual");
            Assert.AreEqual(2, PathFinder.PlannedMove(s.State, 1, s.Plans[1]), "las Orugas no se frenan");
            Assert.AreEqual("D1", As("nemea", "D1", "D3").Play(1, "senuelo").Shoot(0).Resolve().Me.Cell.ToString(), "si falla no salta");
        }

        [Test]
        public void Nemea_DosSaltosALaVezChocan()
        {
            var s = As("nemea", "D1", "D3");
            s.Rival.Main = s.State.Catalog.Mains["nemea"];
            s.Shoot(0).Shoot(1).Resolve();
            Assert.AreEqual("D1", s.Me.Cell.ToString());
            Assert.AreEqual("D3", s.Rival.Cell.ToString());
        }

        // ---------- Tejedora ----------

        [Test]
        public void Tejedora_DejaTrampasDondeEstaba()
        {
            var s = As("tejedora", "D1", "D6").Play(0, "cepo", "C1").Walk(0, "D2").Resolve();
            Assert.IsTrue(s.State.HasRivalMine(1, Scenario.C("D1")));
            s.Walk(0, "D3").Resolve().Walk(0, "D2").Resolve();
            s.Walk(0, "C2").Resolve().Walk(0, "C3").Resolve();
            CollectionAssert.AreEquivalent(new[] { "C1", "D3", "D2", "C2" }, s.State.Mines.Select(m => m.Cell.ToString()), "se rompe la telaraña más vieja, no la carta");
            Assert.AreEqual(4, s.Resolve().State.Mines.Count, "quieta no teje");
        }

        [Test]
        public void Tejedora_LaTelaranaFrenaAlQueLaPisa()
        {
            var s = As("tejedora", "D2", "D5").Walk(0, "C2").Resolve();
            s.Me.Cell = Scenario.C("A1");
            s.Walk(1, "D4", "D3").Resolve().Walk(1, "D2", "D1").Resolve();
            Assert.AreEqual("D2", s.Rival.Cell.ToString());
            Assert.AreEqual(2, Lost(s));
        }

        // ---------- Órbita ----------

        [Test]
        public void Orbita_AtraeAntesDeAtacar()
        {
            var s = As("orbita", "D1", "D4").Equip(0, "cuchillas_gemelas").Resolve();
            Assert.AreEqual("D3", s.Rival.Cell.ToString());
            Assert.AreEqual(8, Lost(s.Shoot(0).Resolve()), "queda pegado antes del golpe");
            Assert.AreEqual("D2", s.Rival.Cell.ToString());
            Assert.AreEqual("D2", s.Resolve().Rival.Cell.ToString(), "pegado ya no lo mueve");
            Assert.AreEqual("D4", As("orbita", "D1", "D4").Equip(1, "orugas").Resolve().Rival.Cell.ToString());
            Assert.AreEqual("D6", As("orbita", "D1", "D6").Resolve().Rival.Cell.ToString(), "a más de 3 no llega");
        }

        [Test]
        public void Orbita_DosALaVezNoSeDanVentaja()
        {
            var s = As("orbita", "D1", "D3");
            s.Rival.Main = s.State.Catalog.Mains["orbita"];
            s.Resolve();
            Assert.AreEqual("D1 D3", s.Me.Cell + " " + s.Rival.Cell);
        }

        // ---------- Eco ----------

        [Test]
        public void Eco_RepiteLaPrimeraCartaDeAtaqueLosTurnosPares()
        {
            Scenario Two(int turn) => As("eco", turn: turn).Play(0, "rafaga", Target.Unit(2)).Play(0, "rafaga", Target.Unit(2)).Resolve();
            Assert.AreEqual(9, Lost(Two(6)));
            Assert.AreEqual(6, Lost(Two(7)));
            Assert.AreEqual(3, Lost(As("eco", turn: 6).Shoot(0).Resolve()), "el ataque básico no se repite");
        }

        [Test]
        public void Copia_ConservaLaHabilidadGastada()
        {
            var s = As("brasa");
            string before = s.State.Fingerprint();
            s.Me.Reborn = true;
            Assert.AreNotEqual(before, s.State.Fingerprint());
            Assert.IsTrue(s.State.Clone().MainOf(0).Reborn);
        }
    }
}
