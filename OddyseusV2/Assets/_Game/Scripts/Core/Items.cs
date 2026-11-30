using System.Collections.Generic;

namespace Oddyseus.Core
{
    // Equipment = permanent for the run (boss drops, Elite rewards, Shop boons).
    // Effect = stat mods for every fielded hero, plus a few run-level bonuses.
    public class EquipmentDef
    {
        public string Id;
        public string Name;
        public string Description;
        public int Price;                   // Shop price (0 = not sold in the Shop)
        public int PackId;                  // > 0 = dropped by the boss of this Pack
        public StatMod[] Mods = new StatMod[0];
        public float GoldBonus;             // +25% Gold from battles = 0.25
        public float AfterBattleHeal;       // heal fielded survivors by this % of max HP after a win
    }

    public enum BlessingEffect { Heal, PartySpeed, AtkUp, DefUp, Focus, FoodAndRegen, ActFirst, Lightning }

    // Blessing = single-use divine buff bought with Gold (GDD 6.2).
    // Used in battle instead of a skill. Afterwards the target's Stamina drops to 0.
    public class BlessingDef
    {
        public string Id;
        public string God;
        public string Description;
        public TargetType Target;           // SingleAlly, AllAllies or AllEnemies
        public int Price;
        public BlessingEffect Effect;
        public float Power;
    }

    // One reward or cost from an Event or Resource choice.
    public class EventOutcome
    {
        public int Weight = 1;              // chance relative to the other outcomes of the same choice
        public string Text;                 // what the player reads afterwards
        public int Food, Gold, Men;
        public float HpPercent;             // -0.10 = every living hero loses 10% max HP (never below 1)
        public int Stamina;                 // +1 = every living hero gains 1 Stamina
        public bool ReviveOne;              // brings back one fallen hero at 30% HP
        public string EquipmentId;          // gives this equipment ("random" = random Shop boon)
        public string BlessingId;           // gives this blessing ("random" = random)
        public int TimeAtSea;
    }

    public class EventChoice
    {
        public string Text;
        public List<EventOutcome> Outcomes = new List<EventOutcome>();
    }

    public class EventDef
    {
        public string Id;
        public string Title;
        public string Body;
        public List<EventChoice> Choices = new List<EventChoice>();
    }
}
