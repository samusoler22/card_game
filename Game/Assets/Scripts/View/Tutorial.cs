using System;
using System.Collections.Generic;
using CardGame.Core;

namespace CardGame.View
{
    /// <summary>Primera partida guiada: tres turnos contra un rival con guion. Dice qué toca hacer y deja hacer solo eso. Sin dependencias visuales.</summary>
    public sealed class Tutorial
    {
        public enum Act { Cell, Card, Piece, Attack, Threats, Clear, Dive, Resolve }

        public sealed class Step
        {
            public int Turn;
            public string Title, Text;
            /// <summary>Lo que hay que lograr. Nulo si solo hay que leer, o resolver el turno.</summary>
            internal Func<Planner, bool, bool> Goal;
            internal Func<Act, string, bool> Allows = (act, id) => false;
            /// <summary>Qué señalar: el nombre de un elemento de la interfaz o una casilla. Una carta se señala hasta elegirla y después, su objetivo.</summary>
            public string Element, Card;
            public Cell? Cell;
            public bool Resolves;
            /// <summary>Solo para leer: avanza con el botón Seguir.</summary>
            public bool Reads => Goal == null && !Resolves;
        }

        private const string Me = "vanta", Foe = "bastion", Shot = "rafaga", Troop = "colibri", Bomb = "granada", Armor = "blindaje_compuesto";
        /// <summary>Con esta vida, lo que se hace en los tres turnos alcanza justo para ganar.</summary>
        private const int FoeHp = 14;

        private static readonly Cell Depot = Cell.Parse("D4"), Nest = Cell.Parse("C5"), Ambush = Cell.Parse("E5");

        public readonly MatchState Start;
        public readonly RivalDef Rival = new RivalDef { Id = "practica", Name = "Práctica" };
        public readonly List<Step> Steps;
        public int Index { get; private set; }
        public Step Current => Steps[Index];

        /// <summary>Usa siempre el contenido original: con otros números el guion no cerraría.</summary>
        public Tutorial()
        {
            var catalog = Catalog.Default();
            Loadout Of(string main) => catalog.StarterLoadouts.Find(loadout => loadout.MainId == main);
            Start = MatchFactory.Create(catalog, Board.Default(), Of(Me), Of(Foe), 1);
            Set(Start.Players[0], new[] { Shot, Troop, Bomb }, new[] { "misil_cazador", "reparacion" }, new[] { Armor, "escudo_fase", "propulsores", "enjambre_plasma" });
            Set(Start.Players[1], new string[0], new string[0], new string[0]);
            Start.Players[0].Scrap = 2;
            var foe = Start.MainOf(1);
            foe.Hp = foe.MaxHp = FoeHp;

            string mine = catalog.Mains[Me].Name, his = catalog.Mains[Foe].Name;
            Steps = new List<Step>
            {
                new Step { Turn = 1, Title = "Tu primera pelea", Text = $"Manejás a {mine}, el robot de abajo. Para ganar tenés que destruir a {his}, el naranja.\n\nLos dos planean en secreto y después todo pasa a la vez." },
                new Step { Turn = 1, Title = "Movete", Text = $"Tocá la casilla marcada. Es un depósito: si terminás el turno encima, ganás chatarra extra.", Cell = Depot,
                    Allows = (act, id) => act == Act.Cell && (id == "D2" || id == "D3" || id == "D4"), Goal = (planner, _) => planner.Destination == Depot },
                new Step { Turn = 1, Title = "Tu ataque es gratis", Text = $"Todos los turnos disparás tu arma sin gastar nada. Ya está apuntando a {his}.\n\nEs guiada: lo sigue aunque se mueva, si queda a {catalog.StockWeapon.Range} casillas o menos y a la vista.", Element = "atacar" },
                new Step { Turn = 1, Title = "Jugá una carta", Text = $"Las cartas gastan energía, que sube cada turno y no se guarda.\n\nTocá Ráfaga y después a {his}.", Card = Shot, Cell = foe.Cell,
                    Allows = (act, id) => act == Act.Card && id == Shot || act == Act.Cell && id == foe.Cell.ToString(), Goal = (planner, _) => Planned(planner, Shot) },
                Resolve(1, "Resolvé el turno", "Ya está tu plan. Tocá Resolver turno y mirá cómo se cruzan los dos."),

                new Step { Turn = 2, Title = "Los dos se movieron", Text = $"Tus disparos guiados siguieron a {his}. El suyo pega 3, pero te sacó 1: {mine} frena 2 si recorre 3 casillas.\n\nGanaste 3 de chatarra: 2 por turno y 1 por el depósito. Con eso se compran piezas." },
                new Step { Turn = 2, Title = "Respondé con una pieza", Text = $"Este turno te quedás en el depósito, así que el golpe entraría entero. Es {Words.Ballistic}: lo frena la {Words.Armor}. El {Words.Shield} frena la {Words.Energy}.\n\nComprá el Blindaje Compuesto: +2 de {Words.Armor} desde ya.", Element = "hangar-" + Armor,
                    Allows = (act, id) => act == Act.Piece && id == Armor, Goal = (planner, _) => planner.Plan.BuyPiece == Armor },
                new Step { Turn = 2, Title = "Desplegá una tropa", Text = "Las tropas pelean solas desde el turno siguiente.\n\nTocá Colibrí y después la casilla marcada.", Card = Troop, Cell = Nest,
                    Allows = (act, id) => act == Act.Card && id == Troop || act == Act.Cell && id == Nest.ToString(), Goal = (planner, _) => Planned(planner, Troop) },
                Resolve(2, "Resolvé el turno", $"Fijate cuánto te saca su golpe, ahora que tenés {Words.Armor}."),

                new Step { Turn = 3, Title = "¿Dónde puede pegar?", Text = $"Te quedaste quieto y su golpe de 3 igual quedó en 1: eso hizo la {Words.Armor}.\n\nAhora tocá Amenazas, para ver las casillas que el rival puede atacar.", Element = "amenazas",
                    Allows = (act, id) => act == Act.Threats, Goal = (_, threats) => threats },
                new Step { Turn = 3, Title = "Adelantate", Text = $"{his} se te viene encima. La Granada es fija: pega en la casilla que elijas y en las de al lado, haya quien haya.\n\nTocala y tirala adonde va a estar, no adonde está.", Card = Bomb, Cell = Ambush,
                    Allows = (act, id) => act == Act.Threats || act == Act.Card && id == Bomb || act == Act.Cell && id == Ambush.ToString(), Goal = (planner, _) => Planned(planner, Bomb) },
                Resolve(3, "Terminalo", "Tu arma, la Granada y el Colibrí atacan juntos. Resolvé el turno.")
            };
        }

        private static Step Resolve(int turn, string title, string text) =>
            new Step { Turn = turn, Title = title, Text = text, Element = "resolver", Resolves = true, Allows = (act, id) => act == Act.Resolve || act == Act.Threats && turn == 3 };

        private static void Set(PlayerState player, string[] hand, string[] deck, string[] hangar)
        {
            player.Hand = new List<string>(hand);
            player.Deck = new List<string>(deck);
            player.Hangar = new List<string>(hangar);
            // La mano está elegida a propósito: no se ofrece cambiarla.
            player.Mulliganed = true;
        }

        private static bool Planned(Planner planner, string card)
        {
            int index = planner.Own.Hand.IndexOf(card);
            return index >= 0 && planner.IsPlanned(index);
        }

        public bool Allows(Act act, string id = null) => Current.Allows(act, id);

        /// <summary>Avanza después de leer.</summary>
        public void Next() { if (Current.Reads) Index++; }

        /// <summary>Avanza si ya se logró lo que pedía el paso.</summary>
        public bool Check(Planner planner, bool threats)
        {
            if (Current.Goal == null || !Current.Goal(planner, threats)) return false;
            Index++;
            return true;
        }

        /// <summary>Al empezar un turno se ubica en su primer paso.</summary>
        public void Begin(int turn)
        {
            int first = Steps.FindIndex(step => step.Turn == turn);
            if (first > Index) Index = first;
        }

        /// <summary>Lo que hace el rival en cada turno, siempre igual.</summary>
        public static PlayerPlan RivalPlan(MatchState state)
        {
            var plan = new PlayerPlan { BasicAttack = Target.Unit(state.MainOf(0).Id) };
            if (state.Turn == 1) plan.Path.AddRange(new[] { Cell.Parse("E7"), Cell.Parse("E6") });
            if (state.Turn == 3) plan.Path.Add(Ambush);
            return plan;
        }
    }
}
