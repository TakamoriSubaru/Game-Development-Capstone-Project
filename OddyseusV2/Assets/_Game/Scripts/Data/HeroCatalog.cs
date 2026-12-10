using System.Collections.Generic;
using Oddyseus.Core;

namespace Oddyseus.Data
{
    // The 8 heroes from GDD 5.3, plus the secret hero Nobody. Each has 8 skills; the first 4 are equipped at the start of a run.
    // Skill numbers are first guesses for playtesting. Ids are used by the art (GameConfig) and the endings.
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
              Skill.Fx("Rally", "Rouses the crew to fight harder for a while.", AllA, StatusType.AtkUp, 2, 0.25f),
              Skill.Fx("Cunning Ploy", "A clever trick leaves the enemy line open.", AllE, StatusType.DefDown, 2, 0.25f),
              Skill.DmgFx("Feint", "A light hit that throws the enemy off balance.", One, 0.7f, StatusType.AtkDown, 2, 0.25f),
              Skill.Fx("Inspire", "Spurs a friend to move sooner.", Ally, StatusType.SpdUp, 2, 3f),
              Skill.Dmg("Bow of Odysseus", "Heavy shot at one enemy.", One, 1.4f),
              Skill.Fx("Battle Plan", "The crew braces for what is coming.", AllA, StatusType.DefUp, 2, 0.2f),
              Skill.DmgFx("Trojan Trick", "Strikes the whole enemy line and shakes their resolve.", AllE, 0.5f, StatusType.AtkDown, 2, 0.15f)),

            H("eurylochus", "Eurylochus", "Second-in-Command", Role.Tank, 160, 16, 30, 2, 4,
              "Brave but stubborn. Holds the line when others break.",
              Skill.DmgFx("Shield Bash", "A shield to the face. They hit softer after.", One, 0.9f, StatusType.AtkDown, 2, 0.2f),
              Skill.Fx("Hold the Line", "Plants his feet. Little gets through.", Self, StatusType.Guard, 2, 0.6f),
              Skill.Fx("Fortify", "The crew braces for what is coming.", AllA, StatusType.DefUp, 2, 0.2f),
              Skill.Dmg("Heavy Swing", "Strong hit on one enemy.", One, 1.2f),
              Skill.Fx("Iron Wall", "Stands in front of a friend.", Ally, StatusType.Guard, 2, 0.5f),
              Skill.Fx("Stubborn", "Refuses to fall.", Self, StatusType.DefUp, 3, 0.5f),
              Skill.Dmg("Counter Charge", "Hit all enemies.", AllE, 0.6f),
              Skill.Heal("Second Wind", "Catches his breath.", Self, 1.2f)),

            H("diomedes", "Diomedes", "Hero of Argos", Role.DPS, 115, 28, 14, 4, 6,
              "A fearless warrior who once wounded a god.",
              Skill.Dmg("Lunge", "Strike one enemy.", One, 1.1f),
              Skill.Dmg("Sweep", "Hit all enemies.", AllE, 0.6f),
              Skill.DmgFx("Piercing Strike", "Finds the gap in their armor.", One, 1.0f, StatusType.DefDown, 2, 0.25f),
              Skill.Fx("War Cry", "A roar that sharpens his blade.", Self, StatusType.AtkUp, 2, 0.3f),
              Skill.Dmg("Twin Strikes", "Two fast cuts on one enemy.", One, 1.3f),
              Skill.DmgFx("Bloodied Blade", "A cut that keeps bleeding.", One, 1.0f, StatusType.Bleed, 3, 0.05f),
              Skill.Fx("Fearless", "Nothing can miss its mark for a moment.", Self, StatusType.Focus, 2, 1f),
              Skill.Dmg("God-Wounder", "Huge hit on one enemy.", One, 1.6f)),

            H("epeius", "Epeius", "Builder of the Horse", Role.Healer, 100, 18, 16, 3, 5,
              "A craftsman who keeps the crew in one piece.",
              Skill.Heal("Mend", "Patches up a wounded friend.", Ally, 1.6f),
              Skill.Heal("Field Kit", "A little care for everyone.", AllA, 0.8f),
              Skill.Dmg("Hammer Blow", "Strike one enemy.", One, 0.9f),
              Skill.Fx("Craft Shield", "Gives a friend some cover.", Ally, StatusType.Guard, 2, 0.4f),
              Skill.Fx("Reinforce Armor", "Tightens straps and plates.", AllA, StatusType.DefUp, 2, 0.15f),
              Skill.Heal("Quick Patch", "A quick bandage.", Ally, 1.0f),
              Skill.Dmg("Spring Trap", "Hit all enemies.", AllE, 0.5f),
              Skill.Fx("Steady Hands", "Steadies his hands. His work improves.", Self, StatusType.AtkUp, 2, 0.3f)),

            H("polites", "Polites", "Loyal Friend", Role.DPS, 120, 25, 18, 3, 5,
              "Odysseus's dearest friend. Kind, loyal and brave.",
              Skill.Dmg("Loyal Strike", "Strike one enemy.", One, 1.1f),
              Skill.Dmg("Spirited Slash", "Hit all enemies.", AllE, 0.7f),
              Skill.Fx("Cover Friend", "Gives a friend some cover.", Ally, StatusType.Guard, 2, 0.4f),
              Skill.Heal("Kind Heart", "A kind word and a little care.", Ally, 0.8f),
              Skill.Dmg("Brave Charge", "Heavy hit on one enemy.", One, 1.4f),
              Skill.DmgFx("Wound", "Leaves a wound that keeps bleeding.", One, 1.0f, StatusType.Bleed, 2, 0.04f),
              Skill.Fx("Cheer", "Lifts the crew's spirits.", AllA, StatusType.AtkUp, 2, 0.15f),
              Skill.Dmg("Finishing Blow", "Huge hit on one enemy.", One, 1.5f)),

            H("perimedes", "Perimedes", "Veteran Sailor", Role.DoTApplier, 105, 20, 14, 4, 6,
              "Wears enemies down a cut at a time.",
              Skill.DmgFx("Rend", "Tears flesh. The bleeding lasts.", One, 0.8f, StatusType.Bleed, 3, 0.06f),
              Skill.DmgFx("Lacerate", "Cuts across the whole line.", AllE, 0.4f, StatusType.Bleed, 3, 0.04f),
              Skill.DmgFx("Hamstring", "Cripples a foe and leaves them open.", One, 0.7f, StatusType.DefDown, 2, 0.2f),
              Skill.Dmg("Vital Strike", "Strong hit on one enemy.", One, 1.3f),
              Skill.DmgFx("Serrated Knife", "A jagged blade that keeps them bleeding.", One, 1.0f, StatusType.Bleed, 2, 0.05f),
              Skill.Dmg("Deep Cut", "Strike one enemy.", One, 1.2f),
              Skill.Dmg("Blood Price", "Hit all enemies.", AllE, 0.5f),
              Skill.Fx("Sharpen", "Hones his edge.", Self, StatusType.AtkUp, 2, 0.25f)),

            H("elpenor", "Elpenor", "Youngest of the Crew", Role.DPS, 80, 32, 8, 5, 7,
              "Hits hard, falls fast. Keep him safe.",
              Skill.Dmg("Reckless Swing", "Heavy hit on one enemy.", One, 1.4f),
              Skill.Dmg("Wild Flurry", "Hit all enemies.", AllE, 0.7f),
              Skill.Fx("Drunken Rage", "Drinks deep and fights wild.", Self, StatusType.AtkUp, 2, 0.4f),
              Skill.Dmg("Quick Jab", "Fast hit on one enemy.", One, 0.9f),
              Skill.Dmg("Haymaker", "Huge hit on one enemy.", One, 1.8f),
              Skill.DmgFx("Brawl", "Cripples a foe and leaves them open.", One, 1.0f, StatusType.DefDown, 2, 0.2f),
              Skill.Heal("Last Drink", "Catches his breath.", Self, 1.0f),
              Skill.Dmg("Leap", "Strong hit on one enemy.", One, 1.2f)),

            H("eurybates", "Eurybates", "The Herald", Role.BufferDebuffer, 105, 18, 16, 5, 7,
              "Odysseus's herald. Fast, sharp and always first to speak.",
              Skill.Fx("Herald's Call", "Calls the crew to move quickly.", AllA, StatusType.SpdUp, 2, 2f),
              Skill.Fx("Weaken", "Saps a foe's strength.", One, StatusType.AtkDown, 2, 0.3f),
              Skill.Fx("Expose", "Points out a foe's weakness.", One, StatusType.DefDown, 2, 0.3f),
              Skill.Dmg("Javelin", "Strike one enemy.", One, 1.0f),
              Skill.Fx("Banner", "Raises the banner of Ithaca.", AllA, StatusType.AtkUp, 2, 0.2f),
              Skill.Fx("Rout", "Sows fear among the enemy.", AllE, StatusType.AtkDown, 2, 0.15f),
              Skill.Fx("Ward", "Shields a friend from harm.", Ally, StatusType.DefUp, 2, 0.3f),
              Skill.Dmg("Swift Strike", "Fast hit on one enemy.", One, 0.9f)),

            // Secret hero: unlocked by pressing the 4 Lobby trinkets in story order (UnlockCatalog).
            // Draft skills for the designers to rework.
            H("nobody", "Nobody", "The Man Without a Name", Role.DPS, 120, 25, 16, 4, 7,
              "A masked figure who answers to no name. He knows the crew far too well.",
              Skill.Dmg("No One's Blade", "Strike one enemy from nowhere.", One, 1.1f),
              Skill.DmgFx("Blinding Stake", "Aims for the eye. They hit wild after.", One, 0.9f, StatusType.AtkDown, 2, 0.3f),
              Skill.Fx("Nameless", "Hard to hit what has no name.", Self, StatusType.Guard, 2, 0.5f),
              Skill.Fx("Wine of Maron", "A strong wine leaves the enemy careless.", AllE, StatusType.DefDown, 2, 0.25f),
              Skill.DmgFx("Hidden Edge", "A cut that keeps bleeding.", One, 1.0f, StatusType.Bleed, 3, 0.05f),
              Skill.Fx("Under the Ram", "Slips out of sight and waits.", Self, StatusType.DefUp, 3, 0.4f),
              Skill.Fx("Cry to No One", "The enemy calls for help that never comes.", AllE, StatusType.AtkDown, 2, 0.2f),
              Skill.Dmg("Taunt the Giant", "Hits every enemy at once.", AllE, 0.6f)),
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
