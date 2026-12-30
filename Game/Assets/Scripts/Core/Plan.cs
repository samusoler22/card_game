using System.Collections.Generic;

namespace CardGame.Core
{
    /// <summary>A qué apunta un ataque o carta. Solo se usa el campo que pide su puntería.</summary>
    public struct Target
    {
        public int UnitId;
        public Cell Cell;
        public Direction Direction;

        public static Target Unit(int id) => new Target { UnitId = id };
        public static Target At(Cell cell) => new Target { Cell = cell };
        public static Target Toward(Direction direction) => new Target { Direction = direction };
    }

    public struct CardPlay
    {
        public int HandIndex;
        public Target Target;
        public CardPlay(int handIndex, Target target = default) { HandIndex = handIndex; Target = target; }
    }

    /// <summary>Todo lo que un jugador decide en un turno.</summary>
    public sealed class PlayerPlan
    {
        /// <summary>Pieza a comprar, o nulo. Si es una que ya está puesta, la mejora un nivel.</summary>
        public string BuyPiece;
        /// <summary>Segunda compra del turno, para quien puede hacer dos. Va siempre en otra ranura.</summary>
        public string ExtraPiece;
        public List<CardPlay> Cards = new List<CardPlay>();
        /// <summary>Casillas a recorrer en orden, sin incluir la inicial.</summary>
        public List<Cell> Path = new List<Cell>();
        /// <summary>Objetivo del ataque básico, o nulo para no atacar.</summary>
        public Target? BasicAttack;

        public bool Buys(string piece) => piece != null && (BuyPiece == piece || ExtraPiece == piece);

        /// <summary>Las compras del turno, en orden.</summary>
        public IEnumerable<string> Purchases()
        {
            if (BuyPiece != null) yield return BuyPiece;
            if (ExtraPiece != null) yield return ExtraPiece;
        }
    }

    public enum Phase { Equip, Support, Deploy, Move, Attack, Close }

    public enum EventType
    {
        PieceEquipped, EffectApplied, EffectResisted, Repaired, Deployed, DeployCancelled,
        Moved, MoveBlocked, MineTriggered, MineDestroyed, AttackFired, AttackMissed, Damaged, Pushed,
        Overload, Destroyed, DepotControlled, ScrapGained, CardDrawn, MatchEnded, PieceUpgraded, Reborn
    }

    /// <summary>Por qué falló un ataque.</summary>
    public enum MissReason { None, OutOfRange, Interference, Obstacle, Decoy, Empty, MineGone, Submerged }

    /// <summary>Algo que pasó al resolver el turno. La vista los anima en orden.</summary>
    public sealed class GameEvent
    {
        public Phase Phase;
        public EventType Type;
        public int Player = -1;
        public int UnitId, TargetId;
        public Cell From, To;
        /// <summary>En Destroyed vale 1 si la unidad se destruyó a sí misma.</summary>
        public int Amount;
        /// <summary>Solo en AttackMissed. Amount lleva la distancia al objetivo.</summary>
        public MissReason Reason;
        /// <summary>Solo en AttackMissed: hasta dónde llegaba el ataque, sin contar la Interferencia.</summary>
        public int Reach;
        /// <summary>Carta, pieza, habilidad o efecto que lo causó.</summary>
        public string Ref;

        public override string ToString() =>
            $"{Phase}/{Type} p{Player} u{UnitId}>{TargetId} {From}>{To} x{Amount} {Ref}";
    }
}
