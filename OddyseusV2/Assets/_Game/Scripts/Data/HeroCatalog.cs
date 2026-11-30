using System.Collections.Generic;
using Oddyseus.Core;

namespace Oddyseus.Data
{
    // The 8 heroes from GDD 5.1. Each has 8 skills; the first 4 are equipped at the start of a run.
    // Skill numbers are first guesses for playtesting. Ids are used by Synergies and by the art (GameConfig).
    public static class HeroCatalog
    {
        const TargetType One = TargetType.SingleEnemy;
        const TargetType AllE = TargetType.AllEnemies;
        const TargetType Ally = TargetType.SingleAlly;
        const TargetType AllA = TargetType.AllAllies;
        const TargetType Self = TargetType.Self;

        public static readonly List<UnitData> All = new List<UnitData>
        {
            H("odysseus", "Odysseus", "King of Ithaca", Role.BufferDebuffer, 110, 20, 15, 4, 6,
              "Clever and cunning. Turns the tide by outsmarting the enemy.",
              Skill.Dmg("Spear Thrust", "Strike one enemy.", One, 1.0f),
              Skill.Fx("Rally", "All allies ATK +25% for 2 turns.", AllA, StatusType.AtkUp, 2, 0.25f),
              Skill.Fx("Cunning Ploy", "All enemies DEF -25% for 2 turns.", AllE, StatusType.DefDown, 2, 0.25f),
              Skill.DmgFx("Feint", "Light hit, enemy ATK -25% for 2 turns.", One, 0.7f, StatusType.AtkDown, 2, 0.25f),
              Skill.Fx("Inspire", "One ally SPD +3 for 2 turns.", Ally, StatusType.SpdUp, 2, 3f),
              Skill.Dmg("Bow of Odysseus", "Heavy shot at one enemy.", One, 1.4f),
              Skill.Fx("Battle Plan", "All allies DEF +20% for 2 turns.", AllA, StatusType.DefUp, 2, 0.2f),
              Skill.DmgFx("Trojan Trick", "Hit all enemies, ATK -15% for 2 turns.", AllE, 0.5f, StatusType.AtkDown, 2, 0.15f)),

            H("eurylochus", "Eurylochus", "Second-in-Command", Role.Tank, 160, 16, 30, 2, 4,
              "Brave but stubborn. Holds the line when others break.",
              Skill.DmgFx("Shield Bash", "Hit one enemy, ATK -20% for 2 turns.", One, 0.9f, StatusType.AtkDown, 2, 0.2f),
              Skill.Fx("Hold the Line", "Block 60% of damage for 2 turns.", Self, StatusType.Guard, 2, 0.6f),
              Skill.Fx("Fortify", "All allies DEF +20% for 2 turns.", AllA, StatusType.DefUp, 2, 0.2f),
              Skill.Dmg("Heavy Swing", "Strong hit on one enemy.", One, 1.2f),
              Skill.Fx("Iron Wall", "One ally blocks 50% of damage for 2 turns.", Ally, StatusType.Guard, 2, 0.5f),
              Skill.Fx("Stubborn", "Own DEF +50% for 3 turns.", Self, StatusType.DefUp, 3, 0.5f),
              Skill.Dmg("Counter Charge", "Hit all enemies.", AllE, 0.6f),
              Skill.Heal("Second Wind", "Heal himself.", Self, 1.2f)),

            H("diomedes", "Diomedes", "Hero of Argos", Role.DPS, 115, 28, 14, 4, 6,
              "A fearless warrior who once wounded a god.",
              Skill.Dmg("Lunge", "Strike one enemy.", One, 1.1f),
              Skill.Dmg("Sweep", "Hit all enemies.", AllE, 0.6f),
              Skill.DmgFx("Piercing Strike", "Hit one enemy, DEF -25% for 2 turns.", One, 1.0f, StatusType.DefDown, 2, 0.25f),
              Skill.Fx("War Cry", "Own ATK +30% for 2 turns.", Self, StatusType.AtkUp, 2, 0.3f),
              Skill.Dmg("Twin Strikes", "Two fast cuts on one enemy.", One, 1.3f),
              Skill.DmgFx("Bloodied Blade", "Hit one enemy, Bleed 5% for 3 turns.", One, 1.0f, StatusType.Bleed, 3, 0.05f),
              Skill.Fx("Fearless", "Every hit is critical for 2 turns.", Self, StatusType.Focus, 2, 1f),
              Skill.Dmg("God-Wounder", "Huge hit on one enemy.", One, 1.6f)),

            H("epeius", "Epeius", "Builder of the Horse", Role.Healer, 100, 18, 16, 3, 5,
              "A craftsman who keeps the crew in one piece.",
              Skill.Heal("Mend", "Heal one ally.", Ally, 1.6f),
              Skill.Heal("Field Kit", "Heal all allies a little.", AllA, 0.8f),
              Skill.Dmg("Hammer Blow", "Strike one enemy.", One, 0.9f),
              Skill.Fx("Craft Shield", "One ally blocks 40% of damage for 2 turns.", Ally, StatusType.Guard, 2, 0.4f),
              Skill.Fx("Reinforce Armor", "All allies DEF +15% for 2 turns.", AllA, StatusType.DefUp, 2, 0.15f),
              Skill.Heal("Quick Patch", "Small heal on one ally.", Ally, 1.0f),
              Skill.Dmg("Spring Trap", "Hit all enemies.", AllE, 0.5f),
              Skill.Fx("Steady Hands", "Own ATK +30% for 2 turns (stronger heals).", Self, StatusType.AtkUp, 2, 0.3f)),

            H("polites", "Polites", "Loyal Friend", Role.DPS, 120, 25, 18, 3, 5,
              "Odysseus's dearest friend. Kind, loyal and brave.",
              Skill.Dmg("Loyal Strike", "Strike one enemy.", One, 1.1f),
              Skill.Dmg("Spirited Slash", "Hit all enemies.", AllE, 0.7f),
              Skill.Fx("Cover Friend", "One ally blocks 40% of damage for 2 turns.", Ally, StatusType.Guard, 2, 0.4f),
              Skill.Heal("Kind Heart", "Heal one ally a little.", Ally, 0.8f),
              Skill.Dmg("Brave Charge", "Heavy hit on one enemy.", One, 1.4f),
              Skill.DmgFx("Wound", "Hit one enemy, Bleed 4% for 2 turns.", One, 1.0f, StatusType.Bleed, 2, 0.04f),
              Skill.Fx("Cheer", "All allies ATK +15% for 2 turns.", AllA, StatusType.AtkUp, 2, 0.15f),
              Skill.Dmg("Finishing Blow", "Huge hit on one enemy.", One, 1.5f)),

            H("perimedes", "Perimedes", "Veteran Sailor", Role.DoTApplier, 105, 20, 14, 4, 6,
              "Wears enemies down a cut at a time.",
              Skill.DmgFx("Rend", "Hit one enemy, Bleed 6% for 3 turns.", One, 0.8f, StatusType.Bleed, 3, 0.06f),
              Skill.DmgFx("Lacerate", "Hit all enemies, Bleed 4% for 3 turns.", AllE, 0.4f, StatusType.Bleed, 3, 0.04f),
              Skill.DmgFx("Hamstring", "Hit one enemy, DEF -20% for 2 turns.", One, 0.7f, StatusType.DefDown, 2, 0.2f),
              Skill.Dmg("Vital Strike", "Strong hit on one enemy.", One, 1.3f),
              Skill.DmgFx("Serrated Knife", "Hit one enemy, Bleed 5% for 2 turns.", One, 1.0f, StatusType.Bleed, 2, 0.05f),
              Skill.Dmg("Deep Cut", "Strike one enemy.", One, 1.2f),
              Skill.Dmg("Blood Price", "Hit all enemies.", AllE, 0.5f),
              Skill.Fx("Sharpen", "Own ATK +25% for 2 turns.", Self, StatusType.AtkUp, 2, 0.25f)),

            H("elpenor", "Elpenor", "Youngest of the Crew", Role.DPS, 80, 32, 8, 5, 7,
              "Hits hard, falls fast. Keep him safe.",
              Skill.Dmg("Reckless Swing", "Heavy hit on one enemy.", One, 1.4f),
              Skill.Dmg("Wild Flurry", "Hit all enemies.", AllE, 0.7f),
              Skill.Fx("Drunken Rage", "Own ATK +40% for 2 turns.", Self, StatusType.AtkUp, 2, 0.4f),
              Skill.Dmg("Quick Jab", "Fast hit on one enemy.", One, 0.9f),
              Skill.Dmg("Haymaker", "Huge hit on one enemy.", One, 1.8f),
              Skill.DmgFx("Brawl", "Hit one enemy, DEF -20% for 2 turns.", One, 1.0f, StatusType.DefDown, 2, 0.2f),
              Skill.Heal("Last Drink", "Heal himself.", Self, 1.0f),
              Skill.Dmg("Leap", "Strong hit on one enemy.", One, 1.2f)),

            H("eurybates", "Eurybates", "The Herald", Role.BufferDebuffer, 105, 18, 16, 5, 7,
              "Odysseus's herald. Fast, sharp and always first to speak.",
              Skill.Fx("Herald's Call", "All allies SPD +2 for 2 turns.", AllA, StatusType.SpdUp, 2, 2f),
              Skill.Fx("Weaken", "One enemy ATK -30% for 2 turns.", One, StatusType.AtkDown, 2, 0.3f),
              Skill.Fx("Expose", "One enemy DEF -30% for 2 turns.", One, StatusType.DefDown, 2, 0.3f),
              Skill.Dmg("Javelin", "Strike one enemy.", One, 1.0f),
              Skill.Fx("Banner", "All allies ATK +20% for 2 turns.", AllA, StatusType.AtkUp, 2, 0.2f),
              Skill.Fx("Rout", "All enemies ATK -15% for 2 turns.", AllE, StatusType.AtkDown, 2, 0.15f),
              Skill.Fx("Ward", "One ally DEF +30% for 2 turns.", Ally, StatusType.DefUp, 2, 0.3f),
              Skill.Dmg("Swift Strike", "Fast hit on one enemy.", One, 0.9f)),
        };

        static UnitData H(string id, string name, string title, Role role, int hp, int atk, int def, int spdMin, int spdMax,
                          string bio, params Skill[] skills)
        {
            return new UnitData
            {
                Id = id, Name = name, Title = title, Role = role, MaxHp = hp, Atk = atk, Def = def,
                SpeedMin = spdMin, SpeedMax = spdMax, Bio = bio, Skills = new List<Skill>(skills)
            };
        }

        public static UnitData Get(string id)
        {
            for (int i = 0; i < All.Count; i++) if (All[i].Id == id) return All[i];
            return null;
        }
    }
}
