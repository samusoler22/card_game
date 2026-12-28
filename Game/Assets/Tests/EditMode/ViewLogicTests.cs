using System.Linq;
using CardGame.View;
using NUnit.Framework;
using UnityEditor;

namespace CardGame.Core.Tests
{
    public class ViewLogicTests
    {
        private static Cell C(string name) => Cell.Parse(name);
        private static ContentAsset Asset => AssetDatabase.LoadAssetAtPath<ContentAsset>("Assets/Data/Contenido.asset");

        [Test]
        public void Contenido_SeConvierteSinPerderNada()
        {
            var catalog = Asset.ToCatalog();
            Assert.AreEqual(24, catalog.Cards.Count);
            Assert.AreEqual(9, catalog.Pieces.Count);
            Assert.IsNull(catalog.Pieces["orugas"].Attack);
            Assert.IsNull(catalog.Cards["barrera"].Troop);
            Assert.IsNull(catalog.Cards["muralla"].Troop.Attack);
            Assert.AreEqual(3, catalog.Cards["lince"].Troop.Attack.Damage);
            foreach (var loadout in catalog.Rivals.Select(r => r.Loadout).Concat(catalog.StarterLoadouts))
                Assert.IsNull(MatchFactory.Validate(catalog, loadout), loadout.Name);
        }

        [Test]
        public void Textos_TodasLasCartasYPiezasTienenDescripcion()
        {
            var catalog = Catalog.Default();
            foreach (var card in catalog.Cards.Values) Assert.IsNotEmpty(Texts.Card(card), card.Id);
            foreach (var piece in catalog.Pieces.Values) Assert.IsNotEmpty(Texts.Piece(piece), piece.Id);
        }

        [Test]
        public void Planificador_QuitarImpulsoAcortaElRecorrido()
        {
            var s = new Scenario();
            s.State.Players[0].Hand.Add("impulso");
            var planner = new Planner(s.State, 0);
            Assert.IsNull(planner.Play(0));
            Assert.IsNull(planner.MoveTo(C("D6")));
            Assert.AreEqual(5, planner.Plan.Path.Count);
            planner.Unplay(0);
            Assert.AreEqual(C("D4"), planner.Destination);
            Assert.IsNull(PlanValidator.Validate(s.State, 0, planner.Plan));
        }

        [Test]
        public void Planificador_ExtiendeElRecorridoCasillaPorCasilla()
        {
            var planner = new Planner(new Scenario().State, 0);
            planner.MoveTo(C("E1"));
            planner.MoveTo(C("E2"));
            planner.MoveTo(C("D2"));
            Assert.AreEqual(3, planner.Plan.Path.Count);
            planner.MoveTo(C("D1"));
            Assert.AreEqual(0, planner.Plan.Path.Count);
        }

        [Test]
        public void Planificador_CambiarDeArmaReiniciaElObjetivo()
        {
            var s = new Scenario();
            s.State.Players[0].Hangar.Add("canon_riel");
            var planner = new Planner(s.State, 0);
            Assert.IsNotNull(planner.Plan.BasicAttack, "arma guiada: apunta sola al rival");
            planner.ToggleBuy("canon_riel");
            Assert.IsNull(planner.Plan.BasicAttack);
            planner.ToggleBuy("canon_riel");
            Assert.IsNotNull(planner.Plan.BasicAttack);
        }

        [Test]
        public void Pronostico_DeTropaCoincideConLoQueHace()
        {
            var s = new Scenario();
            var bird = s.Troop(0, "colibri", "D3");
            var (cell, target) = TroopForecast.Of(s.State, bird);
            s.Resolve();
            Assert.AreEqual(s.Find(bird).Cell, cell);
            Assert.IsTrue(target.IsMain);
        }
    }
}
