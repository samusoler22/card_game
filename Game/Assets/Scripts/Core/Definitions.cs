using System;
using System.Collections.Generic;

namespace CardGame.Core
{
    public enum DamageType { Ballistic, Energy }
    public enum Aim { Guided, Cell, Line, Cross }
    public enum Slot { Weapon, Armor, Legs }
    public enum Passive { None, Trail, Anchor, Sight, Ram, Swarm, Salvage, Duality, Flight, Dive, Reap, Bite, Rebirth, Pounce, Web, Gravity, Echo }
    public enum TroopBehaviour { Hold, HuntNearest, HuntMain, SeekDepot, FollowMain }
    public enum CardKind { Troop, Mine, Attack, Support }

    public enum SupportEffect
    {
        None, Move, Armor, Shield, Decoy, Repair, Penetration, Overdrive, TroopModule, Corrosion, Interference, Emp,
        Fortify, FieldRepair, Recycle, Supplies, Stabilize, Rally, Thorns, Sabotage, Regen,
        /// <summary>Solo los pone Inmersión: sumergido, y torpedo listo para el turno siguiente.</summary>
        Submerged, Torpedo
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
        /// <summary>Casillas que acerca al objetivo.</summary>
        public int Pull;
        /// <summary>Vida que recupera quien ataca por cada objetivo alcanzado.</summary>
        public int Drain;
        /// <summary>Daño extra si al objetivo le queda la mitad de la vida o menos.</summary>
        public int Finisher;
        /// <summary>Daño extra si quien ataca recorrió ChargeSteps casillas o más.</summary>
        public int Charge;
        /// <summary>Daño extra si quien ataca no se movió.</summary>
        public int Braced;
        /// <summary>Daño extra por cada tropa propia en la arena.</summary>
        public int PerTroop;
        /// <summary>Tope del daño extra por chatarra guardada: +1 cada HoardStep.</summary>
        public int Hoard;
        /// <summary>Armadura y escudo que pierde el objetivo durante el turno siguiente.</summary>
        public int Corrode;
        /// <summary>Movimiento que pierde el objetivo durante el turno siguiente.</summary>
        public int Slow;
        /// <summary>Solo en minas: quien la pisa no sigue caminando.</summary>
        public bool Stops;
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
        /// <summary>Defensas extra para aliados a AuraRange casillas o menos.</summary>
        public int AuraArmor, AuraShield;
        /// <summary>Energía extra por turno para su dueño, sin pasar del máximo.</summary>
        public int Energy;
        /// <summary>Al atacar se destruye.</summary>
        public bool Explodes;
        /// <summary>Ataca a todos los rivales que alcance, no a uno.</summary>
        public bool HitsAll;
    }

    /// <summary>Qué tan potente es una pieza: ordena el hangar.</summary>
    public enum Tier { Basic, Advanced, Elite }

    /// <summary>Lo que suma una pieza por cada nivel comprado con chatarra durante la partida.</summary>
    [Serializable]
    public sealed class PieceUpgrade
    {
        public int Damage, Armor, Shield, Move;
        public int MaxLevel;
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
        /// <summary>Las minas que pisa se rompen sin dañarlo ni frenarlo.</summary>
        public bool MineProof;
        /// <summary>Daño que devuelve por cada ataque recibido.</summary>
        public int Thorns;
        /// <summary>Cuánto le saca al golpe más fuerte de cada turno.</summary>
        public int Soak;
        /// <summary>Armadura y escudo extra: sin moverse, tras recorrer ChargeSteps casillas, o con media vida o menos.</summary>
        public int Firm, Dash, LastStand;
        /// <summary>Tope de armadura y escudo extra: 1 por tropa propia, o 1 por cada GuardStep de chatarra sin gastar.</summary>
        public int Escort, Hoard;
        /// <summary>Daño extra del ataque básico: siempre, tras recorrer ChargeSteps casillas, o sin moverse.</summary>
        public int Damage, DashDamage, StillDamage;
        /// <summary>Chatarra y energía extra por turno, y casillas extra para desplegar.</summary>
        public int Income, Energy, Deploy;
        /// <summary>Robot con el que mejor combina. No impide que la usen los demás.</summary>
        public string BestFor;
        public Tier Tier;
        public PieceUpgrade Upgrade = new PieceUpgrade();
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
        /// <summary>Colores de su robot: primario, secundario y terciario, como "8C4A2F,5A5148,". Vacío: el original.</summary>
        public string Colors = "";
        /// <summary>Arena donde se lo enfrenta en el torneo: el identificador de una de Board.All.</summary>
        public string Arena = "central";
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
        public int DeckSize = 20, MaxCopies = 2, HangarSize = 8;
        public int OpeningHand = 4, MaxHand = 8;
        public int StartEnergy = 2, MaxEnergy = 8;
        public int ScrapPerTurn = 2, ScrapPerDepot = 1, ScrapPerKill = 1;
        public int MaxTroops = 4, DeployRange = 2;
        public int TrailSteps = 3, TrailReduction = 2, AnchorArmor = 1, AnchorShield = 1;
        public int SightRange = 4, SightDamage = 2, RamSteps = 2, RamDamage = 2;
        public int SwarmRange = 1, SwarmHp = 2, SalvageDiscount = 1, SalvageBuys = 2;
        /// <summary>Robots de dos formas: Dualidad cambia defensa por daño (DualCalm es lo que pega de menos al defenderse); Vuelo, movimiento por alcance.</summary>
        public int DualGuard = 2, DualCalm = 1, DualDamage = 2, FlightMove = 1, SniperRange = 2, SniperDamage = 1, SniperBrake = 1;
        public int TorpedoDamage = 3, ReapLimit = 3, ReapRepair = 2, BiteDamage = 2;
        public int RebirthHp = 10, RebirthDamage = 4, PounceRange = 3, PounceSlow = 1;
        public int WebLimit = 3, GravityRange = 3, EchoTurns = 2;
        public int ChargeSteps = 3, HoardStep = 2, GuardStep = 3;
        /// <summary>Costo del primer nivel de una pieza, y cuánto sube cada uno.</summary>
        public int UpgradeCost = 4, UpgradeStep = 2;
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
