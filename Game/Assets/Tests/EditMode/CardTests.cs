using NUnit.Framework;

namespace CardGame.Core.Tests
{
    /// <summary>Una prueba o más por cada carta. El rival es Bastión, que se mueve para no sumar Anclaje.</summary>
    public class CardTests
    {
        // Yo en D3, rival de D7 a D6: distancia 3, vista libre y sin defensas.
        private static Scenario Duel(string at = "D3") => new Scenario(at: at).Walk(1, "D6");
        private static Target RivalMain(Scenario s) => Target.Unit(s.Rival.Id);

        [Test]
        public void Rafaga_Hace3AAlcance3()
        {
            var s = Duel();
            s.Play(0, "rafaga", RivalMain(s)).Resolve();
            Assert.AreEqual(41, s.Rival.Hp);
        }

        [Test]
        public void Rafaga_FallaFueraDeAlcance()
        {
            var s = Duel("D2");
            s.Play(0, "rafaga", RivalMain(s)).Resolve();
            Assert.AreEqual(44, s.Rival.Hp);
            Assert.IsTrue(s.Has(EventType.AttackMissed));
        }

        [Test]
        public void MisilCazador_Hace5AAlcance5()
        {
            var s = Duel("D1");
            s.Play(0, "misil_cazador", RivalMain(s)).Resolve();
            Assert.AreEqual(39, s.Rival.Hp);
        }

        [Test]
        public void Guiado_NoAtraviesaObstaculos()
        {
            var s = new Scenario(at: "C3", rivalAt: "C6").Walk(1, "C5");
            s.Play(0, "misil_cazador", RivalMain(s)).Resolve();
            Assert.AreEqual(44, s.Rival.Hp);
        }

        [Test]
        public void Granada_PegaEnCruzYNoALosPropios()
        {
            var s = Duel();
            var beside = s.Troop(1, "muralla", "E5");
            var ally = s.Troop(0, "muralla", "D5");
            s.Play(0, "granada", "D5").Resolve();
            Assert.AreEqual(40, s.Rival.Hp, "D6 está en la cruz");
            Assert.AreEqual(9, s.Find(beside).Hp, "4 - 1 de armadura");
            Assert.AreEqual(12, s.Find(ally).Hp, "sin fuego amigo");
        }

        [Test]
        public void GolpeDePiston_Hace5YEmpuja()
        {
            var s = new Scenario(at: "D4", rivalAt: "D6").Walk(1, "D5");
            s.Play(0, "golpe_piston", RivalMain(s)).Resolve();
            Assert.AreEqual(39, s.Rival.Hp);
            Assert.AreEqual(Cell.Parse("D6"), s.Rival.Cell);
        }

        [Test]
        public void GolpeDePiston_NoEmpujaContraUnaUnidad()
        {
            var s = new Scenario(at: "D4", rivalAt: "C5").Walk(1, "D5");
            s.Troop(1, "muralla", "D6");
            s.Play(0, "golpe_piston", RivalMain(s)).Resolve();
            Assert.AreEqual(Cell.Parse("D5"), s.Rival.Cell);
        }

        [Test]
        public void LanzaTermica_DanaATodaLaLinea()
        {
            var s = Duel();
            var wall = s.Troop(1, "muralla", "D5");
            s.Play(0, "lanza_termica", Target.Toward(Direction.North)).Resolve();
            Assert.AreEqual(6, s.Find(wall).Hp);
            Assert.AreEqual(38, s.Rival.Hp);
        }

        [Test]
        public void LanzaTermica_SeCortaEnObstaculo()
        {
            var s = new Scenario(at: "C2", rivalAt: "D5").Walk(1, "C5");
            s.Play(0, "lanza_termica", Target.Toward(Direction.North)).Resolve();
            Assert.AreEqual(44, s.Rival.Hp);
        }

        [Test]
        public void Linea_SaleDesdeLaPosicionFinal()
        {
            var s = new Scenario(at: "C2").Walk(1, "D6").Walk(0, "D2");
            s.Play(0, "lanza_termica", Target.Toward(Direction.North)).Resolve();
            Assert.AreEqual(38, s.Rival.Hp);
        }

        [Test]
        public void Sobrecarga_Hace9SoloEnLaCasillaElegida()
        {
            var hit = Duel().Play(0, "sobrecarga", "D6").Resolve();
            Assert.AreEqual(35, hit.Rival.Hp);
            var miss = Duel().Play(0, "sobrecarga", "D5").Resolve();
            Assert.AreEqual(44, miss.Rival.Hp);
        }

        [Test]
        public void Mina_DanaAlRivalQueLaPisaSinFrenarlo()
        {
            var s = new Scenario(at: "D3", rivalAt: "D6").Walk(1, "D5", "E5").Play(0, "mina", "D5").Resolve();
            Assert.AreEqual(40, s.Rival.Hp);
            Assert.AreEqual(Cell.Parse("E5"), s.Rival.Cell);
            Assert.AreEqual(0, s.State.Mines.Count);
        }

        [Test]
        public void Mina_NoAfectaASuDueno()
        {
            var s = new Scenario(at: "D1").Play(0, "mina", "D2").Walk(0, "D2").Resolve();
            Assert.AreEqual(34, s.Me.Hp);
            Assert.AreEqual(1, s.State.Mines.Count);
        }

        private static Scenario Mined(string at, string mine, int owner = 1)
        {
            var s = new Scenario(at: at);
            s.State.Mines.Add(new Mine { Owner = owner, Cell = Cell.Parse(mine), CardId = "mina" });
            return s;
        }

        [Test]
        public void Mina_ElArmaDeSerieLaDestruyeSinDanoYDejaPasar()
        {
            var s = Mined("D2", "D4").Basic(0, Target.At(Cell.Parse("D4")));
            Assert.IsNull(s.Error());
            s.Resolve();
            Assert.AreEqual(0, s.State.Mines.Count);
            Assert.IsTrue(s.Has(EventType.MineDestroyed));
            Assert.IsFalse(s.Has(EventType.AttackMissed));
            s.Walk(0, "D3", "D4").Resolve();
            Assert.AreEqual(34, s.Me.Hp);
        }

        [Test]
        public void Mina_LosAtaquesFijosTambienLaDestruyen()
        {
            Assert.AreEqual(0, Mined("D2", "D4").Play(0, "granada", "D3").Resolve().State.Mines.Count, "cruz");
            Assert.AreEqual(0, Mined("D2", "D4").Play(0, "lanza_termica", Target.Toward(Direction.North)).Resolve().State.Mines.Count, "línea");
        }

        [Test]
        public void Mina_NoSeDestruyeFueraDeAlcanceNiConUnObstaculoEnMedio()
        {
            Assert.AreEqual(1, Mined("D1", "D5").Basic(0, Target.At(Cell.Parse("D5"))).Resolve().State.Mines.Count, "lejos");
            Assert.AreEqual(1, Mined("C3", "C5").Basic(0, Target.At(Cell.Parse("C5"))).Resolve().State.Mines.Count, "tapada");
        }

        [Test]
        public void Mina_SiLaPisaElMismoTurnoExplotaIgual()
        {
            var s = Mined("D2", "D3").Walk(0, "D3").Basic(0, Target.At(Cell.Parse("D3"))).Resolve();
            Assert.AreEqual(30, s.Me.Hp);
        }

        [Test]
        public void Mina_LaPropiaNoSePuedeApuntarNiSeRompeConTusAtaques()
        {
            Assert.IsNotNull(Mined("D2", "D4", 0).Basic(0, Target.At(Cell.Parse("D4"))).Error());
            Assert.AreEqual(1, Mined("D2", "D4", 0).Play(0, "granada", "D3").Resolve().State.Mines.Count);
        }

        [Test]
        public void Torreta_DisparaPorEncimaDeObstaculosHasta4()
        {
            var s = new Scenario(at: "A1", rival: "vanta", rivalAt: "C6");
            s.Troop(0, "torreta", "C2");
            Assert.AreEqual(31, s.Resolve().Rival.Hp, "C4 es un obstáculo");
            var far = new Scenario(at: "A1", rivalAt: "D6");
            far.Troop(0, "torreta", "D1");
            Assert.AreEqual(44, far.Resolve().Rival.Hp, "a 5 casillas");
        }

        [Test]
        public void Torreta_PrefiereAlRobotAunqueHayaTropasMasCerca()
        {
            var s = new Scenario(at: "A1", rival: "vanta", rivalAt: "D6");
            s.Troop(0, "torreta", "D2");
            var drone = s.Troop(1, "nodriza", "D3");
            s.Resolve();
            Assert.AreEqual(31, s.Rival.Hp);
            Assert.AreEqual(5, s.Find(drone).Hp);
        }

        [Test]
        public void Torreta_NoSeMueveYCaeDeUnDisparoDeSerie()
        {
            var s = new Scenario(at: "A1", rivalAt: "D7");
            var turret = s.Troop(0, "torreta", "D4");
            s.Basic(1, Target.Unit(turret.Id)).Resolve();
            Assert.IsNull(s.Find(turret));
        }

        [Test]
        public void Impulso_Suma2DeMovimiento()
        {
            var s = new Scenario().Play(0, "impulso").Walk(0, "D2", "D3", "D4", "D5", "D6").Resolve();
            Assert.AreEqual(Cell.Parse("D6"), s.Me.Cell);
        }

        [Test]
        public void PlacasDeEmergencia_Reducen3DeBalisticoPeroNoEnergia()
        {
            var s = Duel();
            s.Play(1, "placas_emergencia").Play(0, "misil_cazador", RivalMain(s)).Play(0, "lanza_termica", Target.Toward(Direction.North)).Resolve();
            Assert.AreEqual(44 - 2 - 6, s.Rival.Hp);
        }

        [Test]
        public void Barrera_Reduce3DeEnergiaPeroNoBalistico()
        {
            var s = Duel();
            s.Play(1, "barrera").Play(0, "misil_cazador", RivalMain(s)).Play(0, "lanza_termica", Target.Toward(Direction.North)).Resolve();
            Assert.AreEqual(44 - 5 - 3, s.Rival.Hp);
        }

        [Test]
        public void Senuelo_AnulaGuiadosPeroNoFijos()
        {
            var s = Duel();
            s.Play(1, "senuelo").Play(0, "misil_cazador", RivalMain(s)).Play(0, "lanza_termica", Target.Toward(Direction.North)).Resolve();
            Assert.AreEqual(38, s.Rival.Hp);
        }

        [Test]
        public void Reparacion_Repara6SinPasarElMaximo()
        {
            var s = new Scenario();
            s.Me.Hp = 20;
            Assert.AreEqual(26, s.Play(0, "reparacion").Resolve().Me.Hp);
            var full = new Scenario();
            full.Me.Hp = 32;
            Assert.AreEqual(34, full.Play(0, "reparacion").Resolve().Me.Hp);
        }

        [Test]
        public void MunicionPerforante_Ignora2DeDefensa()
        {
            var s = Duel().Equip(1, "blindaje_compuesto");
            s.Play(0, "municion_perforante").Play(0, "misil_cazador", RivalMain(s)).Resolve();
            Assert.AreEqual(39, s.Rival.Hp);
        }

        [Test]
        public void Sobremarcha_Suma2AlBasicoDuranteDosTurnos()
        {
            var s = Duel();
            s.Play(0, "sobremarcha").Shoot(0).Resolve();
            Assert.AreEqual(39, s.Rival.Hp);
            s.Walk(1, "E6").Walk(0, "D4").Shoot(0).Resolve();
            Assert.AreEqual(34, s.Rival.Hp);
            s.Walk(1, "D6").Shoot(0).Resolve();
            Assert.AreEqual(31, s.Rival.Hp);
        }

        [Test]
        public void ModuloDeCombate_MejoraUnaTropaParaSiempre()
        {
            var s = new Scenario(rivalAt: "D7");
            var bird = s.Troop(0, "colibri", "D5");
            s.Walk(1, "C7").Play(0, "modulo_combate", Target.Unit(bird.Id)).Resolve();
            Assert.AreEqual(7, s.Find(bird).Hp);
            Assert.AreEqual(7, s.Find(bird).MaxHp);
            Assert.AreEqual(41, s.Rival.Hp, "2 + 1");
        }

        [Test]
        public void Corrosion_Quita2DeAmbasDefensasPorDosTurnos()
        {
            var s = new Scenario(at: "D4").Equip(1, "blindaje_compuesto").Walk(1, "D6");
            s.Play(0, "corrosion", RivalMain(s)).Shoot(0).Resolve();
            Assert.AreEqual(41, s.Rival.Hp);
            s.Walk(1, "E6").Shoot(0).Resolve();
            Assert.AreEqual(38, s.Rival.Hp);
            s.Walk(1, "D6").Shoot(0).Resolve();
            Assert.AreEqual(37, s.Rival.Hp, "vuelve la armadura");
        }

        [Test]
        public void Interferencia_AcortaGuiadosRivalesPeroNoFijosNiPropios()
        {
            var s = Duel();
            s.Play(1, "interferencia").Shoot(0).Shoot(1).Play(0, "granada", "D6").Resolve();
            Assert.AreEqual(40, s.Rival.Hp, "solo pega la granada");
            Assert.AreEqual(31, s.Me.Hp);
        }

        [Test]
        public void PulsoEmp_Quita2DeMovimiento()
        {
            var s = new Scenario(at: "D4", rival: "vanta").Walk(1, "C7", "B7", "A7");
            s.Play(0, "pulso_emp", RivalMain(s)).Resolve();
            Assert.AreEqual(Cell.Parse("C7"), s.Rival.Cell);
        }

        [TestCase("colibri", 4), TestCase("lince", 7), TestCase("muralla", 12)]
        [TestCase("chatarrero", 5), TestCase("nodriza", 5), TestCase("faro", 4), TestCase("torreta", 3)]
        public void Tropa_ApareceYNoActuaEseTurno(string id, int hp)
        {
            var s = new Scenario(at: "D4", rivalAt: "D6").Play(0, id, "D5").Resolve();
            var troop = s.At("D5");
            Assert.AreEqual(id, troop.DefId);
            Assert.AreEqual(hp, troop.Hp);
            Assert.AreEqual(44, s.Rival.Hp);
        }

        [Test]
        public void Catalogo_Tiene25Cartas() => Assert.AreEqual(25, Catalog.Default().Cards.Count);

        [Test]
        public void CartasJugadas_SalenDeLaManoYLaEnergiaNoSeAcumula()
        {
            var s = new Scenario(energy: 6);
            s.State.Players[0].Hand.AddRange(new[] { "granada", "barrera", "impulso" });
            s.Plans[0].Cards.Add(new CardPlay(2));
            s.Plans[0].Cards.Add(new CardPlay(1));
            s.Resolve();
            Assert.AreEqual(new[] { "granada" }, s.State.Players[0].Hand.ToArray());
            Assert.AreEqual(7, s.State.Players[0].Energy);
        }
    }
}
