using System;
using System.Collections.Generic;
using System.Linq;
using CardGame.Core;

namespace CardGame.AI
{
    public enum Difficulty { Easy, Normal, Hard }

    /// <summary>
    /// Prueba planes propios contra respuestas probables del rival y elige el que mejor resulta en promedio.
    /// La dificultad solo cambia cuántos evalúa.
    /// </summary>
    public static class AiPlayer
    {
        private static readonly RivalDef Neutral = new RivalDef();

        public static PlayerPlan Choose(MatchState real, int p, RivalDef style, Difficulty difficulty, Random random)
        {
            int candidates = difficulty == Difficulty.Easy ? 6 : difficulty == Difficulty.Normal ? 60 : 200;
            int worlds = difficulty == Difficulty.Easy ? 1 : difficulty == Difficulty.Normal ? 4 : 8;
            int replies = difficulty == Difficulty.Easy ? 1 : 8;

            // Cada mundo es una suposición de lo oculto, con una respuesta rival razonable.
            var imagined = new List<(MatchState state, PlayerPlan reply)>();
            for (int i = 0; i < worlds; i++)
            {
                var state = Observation.Imagine(real, p, random);
                imagined.Add((state, BestReply(state, p, replies, random)));
            }

            var plans = new List<(PlayerPlan plan, float score)>();
            for (int i = 0; i < candidates; i++)
            {
                var plan = PlanGenerator.Create(imagined[0].state, p, random);
                plans.Add((plan, Average(plan, 0, Math.Min(2, worlds))));
            }
            // Todos se prueban en dos mundos; los mejores, en todos.
            return plans.OrderByDescending(x => x.score).Take(Math.Max(1, candidates / 4))
                .OrderByDescending(x => Average(x.plan, 0, worlds)).First().plan;

            float Average(PlayerPlan plan, int from, int to)
            {
                float total = 0, worst = float.MaxValue;
                for (int i = from; i < to; i++)
                {
                    float score = Evaluator.Score(Simulate(imagined[i].state, p, plan, imagined[i].reply), p, style);
                    total += score;
                    worst = Math.Min(worst, score);
                }
                return total / (to - from) * 0.8f + worst * 0.2f;
            }
        }

        /// <summary>Cambia la mano inicial si no tiene nada jugable en los dos primeros turnos.</summary>
        public static bool WantsMulligan(MatchState state, int p) =>
            state.Players[p].Hand.Count(id => state.Catalog.Cards[id].Energy <= state.Catalog.Rules.StartEnergy + 1) < 2;

        private static PlayerPlan BestReply(MatchState state, int p, int count, Random random)
        {
            var mine = PlanGenerator.Create(state, p, random);
            PlayerPlan best = null;
            float bestScore = float.MinValue;
            for (int i = 0; i < count; i++)
            {
                var plan = PlanGenerator.Create(state, 1 - p, random);
                float score = Evaluator.Score(Simulate(state, 1 - p, plan, mine), 1 - p, Neutral);
                if (score <= bestScore && best != null) continue;
                best = plan;
                bestScore = score;
            }
            return best;
        }

        private static MatchState Simulate(MatchState state, int p, PlayerPlan own, PlayerPlan other) =>
            (p == 0 ? TurnResolver.Resolve(state, own, other) : TurnResolver.Resolve(state, other, own)).State;
    }
}
