using System.Linq;
using NUnit.Framework;

namespace CardGame.Core.Tests
{
    /// <summary>Segunda tanda de cartas y tropas. Sin moverse, Bastión tiene 1 de armadura y 1 de escudo por su pasiva.</summary>
    public class ReinforcementTests
    {
        private static Cell C(string name) => Cell.Parse(name);
        private static Scenario Near() => new Scenario(at: "D3", rivalAt: "D5");

        // ---------- Ataques ----------

        [Test]
        public void Arpon_AcercaAlObjetivoSinSuperponerse()
        {
            var s = new Scenario(at: "D2", rivalAt: "D6");
            Assert.AreEqual(C("D4"), s.Play(0, "arpon", Target.Unit(s.Rival.Id)).Resolve().Rival.Cell);
            s = new Scenario(at: "D2", rivalAt: "D4");
            Assert.AreEqual(C("D3"), s.Play(0, "arpon", Target.Unit(s.Rival.Id)).Resolve().Rival.Cell);
        }

        [Test]
        public void Dardo_IgnoraLaArmadura()
        {
            var s = Near().Equip(1, "blindaje_compuesto");
            Assert.AreEqual(41, s.Play(0, "dardo_tungsteno", Target.Unit(s.Rival.Id)).Resolve().Rival.Hp);
        }

        [Test]
        public void Sifon_ReparaSoloSiAcierta()
        {
            var s = Near();
            s.Me.Hp = 10;
            Assert.AreEqual(12, s.Play(0, "sifon", Target.Unit(s.Rival.Id)).Resolve().Me.Hp);
            s = Near();
            s.Me.Hp = 10;
            Assert.AreEqual(10, s.Play(0, "sifon", Target.Unit(s.Rival.Id)).Play(1, "senuelo").Resolve().Me.Hp);
        }

        [Test]
        public void GolpeDeGracia_PegaMasConMediaVida()
        {
            foreach (var (hp, damage) in new[] { (23, 3), (22, 7) })
            {
                var s = Near();
                s.Rival.Hp = hp;
                Assert.AreEqual(hp - damage, s.Play(0, "golpe_gracia", Target.Unit(s.Rival.Id)).Resolve().Rival.Hp);
            }
        }

        [Test]
        public void RayoPerforadorYBombardeo_PasanPorEncimaDeLosObstaculos()
        {
            var board = Board.Default();
            var wall = Enumerable.Range(0, 49).Select(i => new Cell(i % 7, i / 7)).First(c => board.IsObstacle(c) && c.Y > 0 && c.Y < 6 && board.IsOpen(new Cell(c.X, c.Y - 1)) && board.IsOpen(new Cell(c.X, c.Y + 1)));
            string from = new Cell(wall.X, wall.Y - 1).ToString(), to = new Cell(wall.X, wall.Y + 1).ToString();
            Assert.AreEqual(44, new Scenario(at: from, rivalAt: to).Play(0, "lanza_termica", Target.Toward(Direction.North)).Resolve().Rival.Hp);
            Assert.AreEqual(39, new Scenario(at: from, rivalAt: to).Play(0, "rayo_perforador", Target.Toward(Direction.North)).Resolve().Rival.Hp);
            Assert.AreEqual(39, new Scenario(at: from, rivalAt: to).Play(0, "bombardeo", to).Resolve().Rival.Hp);
        }

        [Test]
        public void Cepo_FrenaYLaMinaPesadaNo()
        {
            foreach (var (mine, end, hp) in new[] { ("cepo", "D3", 32), ("mina_pesada", "D4", 27) })
            {
                var s = new Scenario(at: "D1", rivalAt: "D5").Play(1, mine, "D3").Walk(0, "D2", "D3", "D4");
                // Vanta recorre 3 y su Estela solo cuenta contra ataques, no contra minas.
                s.Resolve();
                Assert.AreEqual(C(end), s.Me.Cell, mine);
                Assert.AreEqual(hp, s.Me.Hp, mine);
            }
        }

        // ---------- Soportes ----------

        [Test]
        public void Fortificar_BajaLosDosTiposDeDano()
        {
            var s = Near().Play(0, "fortificar").Shoot(1);
            Assert.AreEqual(33, s.Play(1, "sifon", Target.Unit(s.Me.Id)).Resolve().Me.Hp + 1);
        }

        [Test]
        public void Estabilizadores_ResistenEmpujesArrastresYFrenos()
        {
            var s = new Scenario(at: "D4", rivalAt: "D3").Play(0, "estabilizadores");
            s.Play(1, "golpe_piston", Target.Unit(s.Me.Id)).Play(1, "pulso_emp", Target.Unit(s.Me.Id)).Resolve();
            Assert.AreEqual(C("D4"), s.Me.Cell);
            Assert.AreEqual(34 - 4, s.Me.Hp);
            Assert.IsTrue(s.Has(EventType.EffectResisted));
        }

        [Test]
        public void Estabilizadores_NoDependenDeQuienJuegaPrimero()
        {
            var s = Near().Play(1, "estabilizadores");
            s.Play(0, "pulso_emp", Target.Unit(s.Rival.Id)).Resolve();
            Assert.IsTrue(s.Has(EventType.EffectResisted));
        }

        [Test]
        public void Espinas_DevuelvenCadaGolpeSinImportarLaDefensa()
        {
            var s = Near().Equip(0, "blindaje_compuesto").Play(1, "espinas").Shoot(0);
            s.Play(0, "rafaga", Target.Unit(s.Rival.Id)).Resolve();
            Assert.AreEqual(30, s.Me.Hp);
            Assert.AreEqual(40, s.Rival.Hp);
        }

        [Test]
        public void ReparoGrupal_CuraATodosLosPropios()
        {
            var s = Near();
            var ally = s.Troop(0, "muralla", "A1", 5);
            var enemy = s.Troop(1, "muralla", "G7", 5);
            s.Me.Hp = 33;
            s.Play(0, "reparacion_campo").Resolve();
            Assert.AreEqual(34, s.Me.Hp);
            Assert.AreEqual(8, s.Find(ally).Hp);
            Assert.AreEqual(5, s.Find(enemy).Hp);
        }

        [Test]
        public void Regeneracion_DuraCuatroTurnos()
        {
            var s = new Scenario();
            s.Me.Hp = 10;
            s.Play(0, "regeneracion");
            foreach (int hp in new[] { 11, 12, 13, 14, 14 }) Assert.AreEqual(hp, s.Resolve().Me.Hp);
        }

        [Test]
        public void ReciclajeYSuministros_DanRecursos()
        {
            int plain = new Scenario().Resolve().State.Players[0].Scrap;
            Assert.AreEqual(plain + 3, new Scenario().Play(0, "reciclaje").Resolve().State.Players[0].Scrap);
            var s = new Scenario();
            s.State.Players[0].Deck.AddRange(new[] { "mina", "mina", "granada", "rafaga" });
            CollectionAssert.AreEqual(new[] { "rafaga", "granada", "mina" }, s.Play(0, "suministros").Resolve().State.Players[0].Hand);
        }

        [Test]
        public void OrdenDeAtaque_SumaSoloALasTropas()
        {
            var s = Near().Play(0, "orden_ataque").Shoot(0);
            s.Troop(0, "torreta", "C4");
            int withOrder = s.Resolve().Rival.Hp;
            s = Near().Shoot(0);
            s.Troop(0, "torreta", "C4");
            Assert.AreEqual(s.Resolve().Rival.Hp - 2, withOrder);
        }

        [Test]
        public void Sabotaje_BajaElBasicoRivalPeroNoSusCartas()
        {
            Assert.AreEqual(33, Near().Play(0, "sabotaje").Shoot(1).Resolve().Me.Hp);
            var s = Near().Play(0, "sabotaje");
            Assert.AreEqual(31, s.Play(1, "rafaga", Target.Unit(s.Me.Id)).Resolve().Me.Hp);
        }

        // ---------- Tropas ----------

        [Test]
        public void EscuderoYDomo_ProtegenACercanosDesdeElTurnoSiguiente()
        {
            var s = Near().Shoot(1);
            s.Troop(0, "escudero", "D2");
            Assert.AreEqual(32, s.Resolve().Me.Hp);
            s = Near();
            s.Troop(0, "domo", "D1");
            Assert.AreEqual(34 - 2, s.Play(1, "sifon", Target.Unit(s.Me.Id)).Resolve().Me.Hp);
            Assert.AreEqual(31, Near().Play(0, "escudero", "D2").Shoot(1).Resolve().Me.Hp);
        }

        [Test]
        public void Detonador_ExplotaDanaAlLadoYNoPagaChatarra()
        {
            var s = Near();
            var bomb = s.Troop(0, "detonador", "D4");
            var wall = s.Troop(1, "muralla", "C4");
            int before = Near().Resolve().State.Players[1].Scrap;
            s.Resolve();
            Assert.IsNull(s.Find(bomb));
            Assert.AreEqual(40, s.Rival.Hp);
            Assert.AreEqual(7, s.Find(wall).Hp);
            Assert.AreEqual(34, s.Me.Hp);
            Assert.AreEqual(before, s.State.Players[1].Scrap);
            Assert.AreEqual(1, s.Events.Single(e => e.Type == EventType.Destroyed).Amount);
        }

        [Test]
        public void Detonador_NoExplotaLejos()
        {
            var s = new Scenario(at: "A1", rivalAt: "G7");
            var bomb = s.Troop(0, "detonador", "A2");
            Assert.IsNotNull(s.Resolve().Find(bomb));
        }

        [Test]
        public void Tesla_LePegaATodosLosQueAlcanza()
        {
            var s = Near();
            s.Troop(0, "tesla", "D4");
            var near = s.Troop(1, "muralla", "C4");
            var far = s.Troop(1, "muralla", "G7");
            s.Resolve();
            Assert.AreEqual(43, s.Rival.Hp);
            Assert.AreEqual(10, s.Find(near).Hp);
            Assert.AreEqual(12, s.Find(far).Hp);
        }

        [Test]
        public void Generador_SumaEnergiaSinPasarElMaximo()
        {
            var s = new Scenario();
            s.State.Turn = 2;
            s.Troop(0, "generador", "A1");
            s.Resolve();
            Assert.AreEqual(s.State.Players[1].Energy + 1, s.State.Players[0].Energy);
            s.State.Turn = 9;
            Assert.AreEqual(s.State.Catalog.Rules.MaxEnergy, s.Resolve().State.Players[0].Energy);
        }

        [Test]
        public void Saqueador_VaAlDepositoYDispara()
        {
            var s = new Scenario(at: "A1", rivalAt: "D6");
            var raider = s.Troop(0, "saqueador", "D3");
            s.Resolve();
            Assert.IsTrue(s.State.Board.IsDepot(s.Find(raider).Cell));
            Assert.AreEqual(43, s.Rival.Hp);
        }

        // ---------- Armas ----------

        [TestCase("cuchillas_gemelas", "D4", 7), TestCase("dispersor", "D3", 4), TestCase("gancho_magnetico", "D3", 4), TestCase("rifle_vigia", "D1", 4), TestCase("sanguijuela", "D3", 3)]
        [TestCase("ejecutor", "D3", 4), TestCase("lanza_estelar", "D1", 2), TestCase("puno_demoledor", "D3", 6), TestCase("criocanon", "D3", 3), TestCase("rociador_acido", "D3", 2)]
        public void ArmasGuiadas_HacenSuDano(string weapon, string from, int damage)
        {
            Assert.AreEqual(44 - damage, new Scenario(at: from, rivalAt: "D5").Equip(0, weapon).Shoot(0).Resolve().Rival.Hp);
        }

        [Test]
        public void ArmasCaras_IgnoranCoberturaOPenetran()
        {
            Assert.AreEqual(37, Near().Equip(0, "canon_solar").Basic(0, Target.At(C("D5"))).Resolve().Rival.Hp);
            Assert.AreEqual(39, Near().Equip(0, "haz_prisma").Basic(0, Target.Toward(Direction.North)).Resolve().Rival.Hp);
            Assert.AreEqual(36, Near().Equip(0, "riel_pesado").Equip(1, "blindaje_compuesto").Basic(0, Target.Toward(Direction.North)).Resolve().Rival.Hp);
        }

        [Test]
        public void FiloCometa_PremiaCorrerYCanonDeAsedio_QuedarseQuieto()
        {
            Assert.AreEqual(44 - 7, new Scenario(at: "D1", rivalAt: "D6").Equip(0, "filo_cometa").Walk(0, "D2", "D3", "D4").Shoot(0).Resolve().Rival.Hp);
            Assert.AreEqual(44 - 3, Near().Equip(0, "filo_cometa").Shoot(0).Resolve().Rival.Hp);
            Assert.AreEqual(44 - 7, Near().Equip(0, "canon_asedio").Shoot(0).Resolve().Rival.Hp);
            Assert.AreEqual(44 - 4, new Scenario(at: "D2", rivalAt: "D5").Equip(0, "canon_asedio").Walk(0, "D3").Shoot(0).Resolve().Rival.Hp);
        }

        [Test]
        public void BalizaReina_SumaPorTropaYMartillo_PorChatarra()
        {
            var s = Near().Equip(0, "baliza_reina").Shoot(0);
            s.Troop(0, "muralla", "A1");
            s.Troop(0, "muralla", "B1");
            s.Troop(1, "muralla", "G7");
            Assert.AreEqual(44 - 4, s.Resolve().Rival.Hp);
            foreach (var (scrap, damage) in new[] { (0, 3), (3, 4), (5, 5), (20, 7) })
            {
                s = Near().Equip(0, "martillo_chatarra").Shoot(0);
                s.State.Players[0].Scrap = scrap;
                Assert.AreEqual(44 - damage, s.Resolve().Rival.Hp, "con " + scrap);
            }
        }

        [Test]
        public void RociadorYCriocanon_DebilitanSoloElTurnoSiguiente()
        {
            var s = Near().Equip(1, "blindaje_compuesto").Equip(0, "rociador_acido").Shoot(0).Resolve();
            Assert.AreEqual(43, s.Rival.Hp);
            Assert.AreEqual(41, s.Shoot(0).Resolve().Rival.Hp);
            s = Near().Equip(0, "criocanon").Shoot(0).Resolve();
            Assert.AreEqual(1, PathFinder.PlannedMove(s.State, 1, s.Plans[1]));
            Assert.AreEqual(2, PathFinder.PlannedMove(s.Resolve().State, 1, s.Plans[1]));
            s = Near().Equip(1, "orugas").Equip(0, "criocanon").Shoot(0).Resolve();
            Assert.IsTrue(s.Has(EventType.EffectResisted));
            Assert.AreEqual(2, PathFinder.PlannedMove(s.State, 1, s.Plans[1]));
        }

        [Test]
        public void CadaRobot_ArrancaConSuArmaIdeal()
        {
            var catalog = Catalog.Default();
            foreach (var main in catalog.Mains.Keys)
            {
                var ideal = catalog.Pieces.Values.Where(p => p.BestFor == main).ToList();
                CollectionAssert.AreEquivalent(new[] { Slot.Weapon, Slot.Armor, Slot.Legs }, ideal.Select(p => p.Slot), main);
                CollectionAssert.Contains(catalog.StarterLoadouts.Single(l => l.MainId == main).Hangar, ideal.Single(p => p.Slot == Slot.Weapon).Id);
            }
        }
    }
}
