using System;
using System.Collections.Generic;

namespace CardGame.Core
{
    public enum DamageType { Ballistic, Energy }
    public enum Aim { Guided, Cell, Line, Cross }
    public enum Slot { Weapon, Armor, Legs }
    public enum Passive { None, Trail, Anchor, Sight, Ram, Swarm, Salvage }
    public enum TroopBehaviour { Hold, HuntNearest, HuntMain, SeekDepot, FollowMain }
    public enum CardKind { Troop, Mine, Attack, Support }

    public enum SupportEffect
    {
        None, Move, Armor, Shield, Decoy, Repair, Penetration, Overdrive, TroopModule, Corrosion, Interference, Emp
    }

    [Serializable]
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

    [Serializable]
    public sealed class MainDef
    {
        public string Id, Name;
        public int Hp, Move;
        public Passive Passive;
    }

    [Serializable]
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

    [Serializable]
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

    [Serializable]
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

    /// <summary>Lo que un jugador trae a la partida.</summary>
    [Serializable]
    public sealed class Loadout
    {
        public string Name;
        public string MainId;
        public List<string> Deck = new List<string>();
        public List<string> Hangar = new List<string>();
    }

    [Serializable]
    public sealed class RivalDef
    {
        public string Id, Name, Description;
        public Loadout Loadout = new Loadout();
        /// <summary>Lo que se desbloquea al vencerlo en el torneo.</summary>
        public List<string> PrizeCards = new List<string>(), PrizePieces = new List<string>();
        /// <summary>Cuánto prefiere dañar antes que cuidarse. 1 es neutral.</summary>
        public float Aggression = 1f;
        /// <summary>Cuánto valora adaptar sus piezas a las tuyas. 1 es neutral.</summary>
        public float Adaptation = 1f;
    }

    /// <summary>Números generales de la partida.</summary>
    [Serializable]
    public sealed class Rules
    {
        public int DeckSize = 20, MaxCopies = 2, HangarSize = 6;
        public int OpeningHand = 4, MaxHand = 8;
        public int StartEnergy = 2, MaxEnergy = 8;
        public int ScrapPerTurn = 2, ScrapPerDepot = 1, ScrapPerKill = 1;
        public int MaxTroops = 4, DeployRange = 2;
        public int TrailSteps = 3, TrailReduction = 2, AnchorArmor = 1, AnchorShield = 1;
        public int SightRange = 4, SightDamage = 2, RamSteps = 2, RamDamage = 2;
        public int SwarmRange = 1, SwarmHp = 2, SalvageDiscount = 1;
        public int OverloadTurn = 11, OverloadStep = 2;
    }

    /// <summary>Todo el contenido disponible: definiciones por identificador.</summary>
    public sealed partial class Catalog
    {
        public Rules Rules = new Rules();
        public readonly Dictionary<string, MainDef> Mains = new Dictionary<string, MainDef>();
        public readonly Dictionary<string, PieceDef> Pieces = new Dictionary<string, PieceDef>();
        public readonly Dictionary<string, CardDef> Cards = new Dictionary<string, CardDef>();
        public readonly List<Loadout> StarterLoadouts = new List<Loadout>();
        public readonly List<RivalDef> Rivals = new List<RivalDef>();
        public AttackDef StockWeapon;

        public void Add(MainDef def) => Mains.Add(def.Id, def);
        public void Add(PieceDef def) => Pieces.Add(def.Id, def);
        public void Add(CardDef def) => Cards.Add(def.Id, def);
    }
}
