using System;
using System.Collections.Generic;
using System.Linq;
using CardGame.AI;
using NUnit.Framework;

namespace CardGame.Core.Tests
{
    public class AiTests
    {
        private static MatchState NewMatch(uint seed)
        {
            var catalog = Catalog.Default();
            return MatchFactory.Create(catalog, Board.Default(), catalog.StarterLoadouts[0], catalog.Rivals[0].Loadout, seed);
        }

        private static string Describe(PlayerPlan plan) =>
            plan.BuyPiece + "+" + plan.ExtraPiece + "|" + string.Join(";", plan.Cards.Select(c => $"{c.HandIndex}:{c.Target.UnitId}{c.Target.Cell}{c.Target.Direction}"))
            + "|" + string.Join(",", plan.Path) + "|" + plan.BasicAttack?.UnitId + plan.BasicAttack?.Cell + plan.BasicAttack?.Direction;

        [Test]
        public void NoEspia_LoOcultoNoCambiaSuPlan()
        {
            for (uint seed = 1; seed <= 10; seed++)
            {
                var real = NewMatch(seed);
                var altered = real.Clone();
                var hidden = altered.Players[0];
                for (int i = 0; i < hidden.Hand.Count; i++) hidden.Hand[i] = "sobrecarga";
                for (int i = 0; i < hidden.Deck.Count; i++) hidden.Deck[i] = "mina";
                hidden.Hangar[0] = "mortero_nova";
                altered.Players[1].Deck.Reverse();

                string first = Describe(AiPlayer.Choose(real, 1, real.Catalog.Rivals[0], Difficulty.Normal, new Random(7)));
                string second = Describe(AiPlayer.Choose(altered, 1, real.Catalog.Rivals[0], Difficulty.Normal, new Random(7)));
                Assert.AreEqual(first, second, "semilla " + seed);
            }
        }

        [Test]
        public void Normal_LeGanaAFacil()
        {
            int wins = 0;
            for (int i = 0; i < 40; i++)
            {
                var catalog = Catalog.Default();
                var loadout = catalog.StarterLoadouts[1];
                var state = MatchFactory.Create(catalog, Board.Default(), loadout, loadout, (uint)i + 1);
                var random = new Random(i);
                int strong = i % 2;
                while (state.Outcome == Outcome.Ongoing)
                {
                    var plans = new PlayerPlan[2];
                    for (int p = 0; p < 2; p++)
                        plans[p] = AiPlayer.Choose(state, p, new RivalDef(), p == strong ? Difficulty.Normal : Difficulty.Easy, random);
                    state = TurnResolver.Resolve(state, plans[0], plans[1]).State;
                }
                if (state.Outcome == (strong == 0 ? Outcome.Player0Wins : Outcome.Player1Wins)) wins++;
            }
            Assert.Greater(wins, 26, "de 40");
        }

        [Test]
        public void Rivales_TienenArmadosValidos()
        {
            var catalog = Catalog.Default();
            foreach (var loadout in catalog.Rivals.Select(r => r.Loadout).Concat(catalog.StarterLoadouts))
                Assert.IsNull(MatchFactory.Validate(catalog, loadout), loadout.Name);
        }
    }
}
