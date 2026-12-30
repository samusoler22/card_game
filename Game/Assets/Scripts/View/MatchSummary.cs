using System.Collections.Generic;
using System.Linq;
using CardGame.Core;

namespace CardGame.View
{
    /// <summary>Lo que hizo cada jugador en la partida, para contarlo al final. Solo escucha los eventos.</summary>
    public sealed class MatchSummary
    {
        public sealed class Side
        {
            /// <summary>Daño hecho al robot rival, y con qué.</summary>
            public readonly Dictionary<string, int> DamageBy = new Dictionary<string, int>();
            public int Kills, Fired, Missed, Scrap;
            public int Damage => DamageBy.Values.Sum();
            public string Best => DamageBy.OrderByDescending(d => d.Value).ThenBy(d => d.Key).Select(d => d.Key).FirstOrDefault();
        }

        public readonly Side[] Sides = { new Side(), new Side() };
        /// <summary>Lo que dejó sin vida al robot de cada jugador; nulo si sigue en pie.</summary>
        public readonly string[] FinishedBy = new string[2];
        public const string Overload = "sobrecarga_arena";

        /// <summary>Suma un turno. El estado es el de antes de resolverlo.</summary>
        public void Add(MatchState before, IEnumerable<GameEvent> events)
        {
            var life = new[] { before.MainOf(0).Hp, before.MainOf(1).Hp };
            foreach (var e in events)
            {
                int hurt = e.TargetId == before.MainOf(0).Id ? 0 : e.TargetId == before.MainOf(1).Id ? 1 : -1;
                switch (e.Type)
                {
                    case EventType.AttackFired: Sides[e.Player].Fired++; break;
                    case EventType.AttackMissed: Sides[e.Player].Missed++; break;
                    case EventType.ScrapGained: Sides[e.Player].Scrap += e.Amount; break;
                    case EventType.Destroyed:
                        if (!before.Catalog.Mains.ContainsKey(e.Ref) && e.Amount == 0) Sides[1 - e.Player].Kills++;
                        break;
                    case EventType.Reborn:
                        if (hurt < 0) break;
                        life[hurt] = e.Amount;
                        FinishedBy[hurt] = null;
                        break;
                    case EventType.Repaired:
                        if (hurt >= 0) life[hurt] += e.Amount;
                        break;
                    case EventType.Damaged:
                    case EventType.Overload:
                        if (hurt < 0) break;
                        string cause = e.Type == EventType.Overload ? Overload : e.Ref;
                        if (e.Type == EventType.Damaged)
                        {
                            var by = Sides[1 - hurt].DamageBy;
                            by[cause] = (by.TryGetValue(cause, out int total) ? total : 0) + e.Amount;
                        }
                        life[hurt] -= e.Amount;
                        if (life[hurt] <= 0 && FinishedBy[hurt] == null) FinishedBy[hurt] = cause;
                        break;
                }
            }
        }

        /// <summary>Cómo terminó, en una oración.</summary>
        public string Ending(MatchState end, string rival, int viewer = 0)
        {
            // Espacio que no se corta, para que el número no quede solo en otra línea.
            string turn = $"en el turno\u00A0{end.Turn}";
            bool both = FinishedBy[0] != null && FinishedBy[1] != null;
            if (end.Outcome == Outcome.Draw) return $"Los dos robots cayeron a la vez {turn}.";
            bool won = end.Outcome == (viewer == 0 ? Outcome.Player0Wins : Outcome.Player1Wins);
            if (both) return $"Los dos robots cayeron {turn}, pero {(won ? "el tuyo" : "el de " + rival)} quedó menos dañado.";
            string cause = FinishedBy[won ? 1 - viewer : viewer];
            if (cause == Overload) return won ? $"La sobrecarga de la arena terminó con {rival} {turn}." : $"La sobrecarga de la arena terminó con tu robot {turn}.";
            string with = cause == null ? "" : cause == "arma_serie" ? $" con {(won ? "tu" : "su")} arma de serie" : " con " + Texts.NameOf(end.Catalog, cause);
            return won ? $"Destruiste a {rival}{with} {turn}." : $"{rival} te destruyó{with} {turn}.";
        }

        /// <summary>Qué funcionó si ganaste, o qué probar la próxima si no.</summary>
        public string Advice(MatchState end, int viewer = 0)
        {
            Side own = Sides[viewer], other = Sides[1 - viewer];
            var catalog = end.Catalog;
            if (end.Outcome == (viewer == 0 ? Outcome.Player0Wins : Outcome.Player1Wins))
                return own.Best == null ? null : $"Lo que más dañó al rival: {Texts.NameOf(catalog, own.Best)}, con {own.DamageBy[own.Best]} de daño en total.";

            if (own.Missed >= 4 && own.Missed * 2 >= own.Fired)
                return $"Fallaste {own.Missed} de {own.Fired} ataques. Los guiados siguen al rival si queda en alcance y a la vista; los fijos conviene apuntarlos adonde va a estar.";
            if (other.Damage == 0) return "La arena daña a los dos robots en los últimos turnos: conviene llegar a ese momento con más vida que el rival.";

            int energy = other.DamageBy.Where(d => Texts.AttackOf(catalog, d.Key)?.Type == DamageType.Energy).Sum(d => d.Value);
            int ballistic = other.DamageBy.Where(d => Texts.AttackOf(catalog, d.Key)?.Type == DamageType.Ballistic).Sum(d => d.Value);
            bool isEnergy = energy > ballistic;
            int percent = (int)System.Math.Round(100.0 * (isEnergy ? energy : ballistic) / other.Damage);
            if (percent < 50) return "Buena parte del daño te volvió de tus propios ataques, por sus Espinas o púas: cuando el rival devuelve daño, conviene pegar pocas veces y fuerte.";
            string kind = isEnergy ? "de " + Words.Energy : Words.Ballistic, start = $"El {percent}% del daño que recibiste fue {kind}. ";
            int Guard(PieceDef piece) => isEnergy ? piece.Shield : piece.Armor;
            var guard = catalog.Pieces.Values.Where(p => p.Slot == Slot.Armor).OrderByDescending(p => System.Math.Min(2, Guard(p))).ThenBy(p => p.Cost).First();
            var player = end.Players[viewer];
            if (player.Equipped[(int)Slot.Armor] == guard.Id) return start + $"Ya tenías {guard.Name}: probá también cortar la línea de tiro con los obstáculos.";
            string bonus = $"{guard.Name} (+{Guard(guard)} de {(isEnergy ? Words.Shield : Words.Armor)})";
            return start + (player.Hangar.Contains(guard.Id) ? $"Tenías {bonus} en el hangar: la próxima conviene comprar esa pieza antes." : $"Probá sumar {bonus} a tu hangar.");
        }
    }
}
