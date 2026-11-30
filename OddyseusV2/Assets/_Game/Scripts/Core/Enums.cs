namespace Oddyseus.Core
{
    // Hero roles (GDD 5.1)
    public enum Role { DPS, Healer, DoTApplier, BufferDebuffer, Tank }

    public enum SkillKind { Damage, Heal, Status }

    public enum TargetType { SingleEnemy, AllEnemies, SingleAlly, AllAllies, Self }

    // Status effects. Potency meaning:
    //   AtkUp/AtkDown/DefUp/DefDown : percent (0.25 = 25%)
    //   SpdUp                       : flat speed added to the round roll
    //   Bleed                       : percent of max HP lost at the start of each turn
    //   Guard                       : percent of damage blocked (0.5 = half)
    //   Focus                       : every hit is a critical hit
    public enum StatusType { AtkUp, AtkDown, DefUp, DefDown, SpdUp, Bleed, Guard, Focus }

    // Battle Island variants (GDD 4)
    public enum BattleEnv { OpenSea, CoastalRaid, Cave, Underworld, OpenWilds, GodRealm }

    public enum BattleOutcome { Ongoing, Victory, Defeat }

    public enum BattleEventKind { Damage, Heal, Status, Bleed, Info }

    // Map node types. Unknown = shows "?" and becomes Battle/Event/Resource/Elite when entered.
    public enum NodeType { Battle, Elite, Event, Resource, RestStop, Boss, GodRealm, Unknown }

    public enum RunStatus { Active, Won, Lost }
}
