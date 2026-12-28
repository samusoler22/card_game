using System.Collections.Generic;

namespace CardGame.Core
{
    public enum DamageType { Ballistic, Energy }
    public enum Aim { Guided, Cell, Line, Cross }
    public enum Slot { Weapon, Armor, Legs }
    public enum Passive { None, Trail, Anchor }
    public enum TroopBehaviour { Hold, HuntNearest, HuntMain, SeekDepot, FollowMain }
    public enum CardKind { Troop, Mine, Attack, Support }

    public enum SupportEffect
    {
        None, Move, Armor, Shield, Decoy, Repair, Penetration, Overdrive, TroopModule, Corrosion, Interference, Emp
    }

    public sealed class AttackDef
    {
        public int Damage;
        public DamageType Type;
        public Aim Aim;
        public int Range;
        public int Penetration;
        public bool IgnoresObstacles;
        public int Push;
    }

    public sealed class MainDef
    {
        public string Id, Name;
        public int Hp, Move;
        public Passive Passive;
    }

    public sealed class TroopDef
    {
        public string Id, Name;
        public int Hp, Move, Armor;
        public AttackDef Attack;
        public TroopBehaviour Behaviour;
        /// <summary>Vida que repara por turno a un aliado adyacente.</summary>
        public int Repair;
        /// <summary>Daño extra para aliados a AuraRange casillas o menos.</summary>
        public int AuraDamage, AuraRange;
    }

    public sealed class PieceDef
    {
        public string Id, Name;
        public Slot Slot;
        public int Cost;
        public AttackDef Attack;
        public int Armor, Shield, Repair, Move;
        /// <summary>Inmune a empujes y a perder movimiento.</summary>
        public bool Steady;
        /// <summary>Atraviesa obstáculos y unidades al moverse.</summary>
        public bool Leaps;
    }

    public sealed class CardDef
    {
        public string Id, Name;
        public CardKind Kind;
        public int Energy;
        public TroopDef Troop;
        public AttackDef Attack;
        public SupportEffect Effect;
        public int Amount;
        /// <summary>Alcance de los debuffs con objetivo.</summary>
        public int Range;
        /// <summary>Turnos que dura, contando el actual.</summary>
        public int Turns = 1;
    }

    /// <summary>Números generales de la partida.</summary>
    public sealed class Rules
    {
        public int DeckSize = 20, MaxCopies = 2, HangarSize = 6;
        public int OpeningHand = 4, MaxHand = 8;
        public int StartEnergy = 2, MaxEnergy = 8;
        public int ScrapPerTurn = 2, ScrapPerDepot = 1, ScrapPerKill = 1;
        public int MaxTroops = 4, DeployRange = 2;
        public int TrailSteps = 3, TrailReduction = 2, AnchorArmor = 1, AnchorShield = 1;
        public int OverloadTurn = 13, OverloadStep = 2;
    }

    /// <summary>Todo el contenido disponible: definiciones por identificador.</summary>
    public sealed partial class Catalog
    {
        public readonly Rules Rules = new Rules();
        public readonly Dictionary<string, MainDef> Mains = new Dictionary<string, MainDef>();
        public readonly Dictionary<string, PieceDef> Pieces = new Dictionary<string, PieceDef>();
        public readonly Dictionary<string, CardDef> Cards = new Dictionary<string, CardDef>();
        public AttackDef StockWeapon;

        public void Add(MainDef def) => Mains.Add(def.Id, def);
        public void Add(PieceDef def) => Pieces.Add(def.Id, def);
        public void Add(CardDef def) => Cards.Add(def.Id, def);
    }
}
