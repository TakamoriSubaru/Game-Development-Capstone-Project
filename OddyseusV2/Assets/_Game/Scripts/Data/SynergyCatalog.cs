using System;
using System.Collections.Generic;
using Oddyseus.Core;

namespace Oddyseus.Data
{
    // Members = only the heroes named in Requires get the bonus. Party = every fielded hero.
    public enum SynergyScope { Members, Party }

    public class SynergyDef
    {
        public string Id;
        public string Name;
        public string Description;
        public string[] Requires;            // hero ids that must ALL be fielded together
        public SynergyScope Scope;
        public StatMod[] Mods = new StatMod[0];
        public int ExtraStaminaCost;         // Doubt in the Ranks
        public int ExtraStatusTurns;         // Herald's Word
        public float BleedBonus;             // Watch Over the Young (Perimedes only)
        public float Round1AtkBonus;         // Hidden in the Belly
        public float LowHpDamageCut;         // Under the Rams
        public bool DearestCompanion;        // Polites +ATK while Odysseus is below 50% HP
    }

    // GDD 5.4. Adding a synergy = adding one entry here.
    public static class SynergyCatalog
    {
        public static readonly List<SynergyDef> All = new List<SynergyDef>
        {
            new SynergyDef { Id = "brothers_in_arms", Name = "Brothers in Arms", Requires = new[] { "polites", "eurylochus" },
                Description = "Polites and Eurylochus gain +20% DEF.", Scope = SynergyScope.Members, Mods = new[] { new StatMod(StatKey.Def, 0.2f) } },
            new SynergyDef { Id = "doubt_in_the_ranks", Name = "Doubt in the Ranks", Requires = new[] { "odysseus", "eurylochus" },
                Description = "Both gain +20% ATK, but use 1 extra Stamina.", Scope = SynergyScope.Members, Mods = new[] { new StatMod(StatKey.Atk, 0.2f) }, ExtraStaminaCost = 1 },
            new SynergyDef { Id = "night_raiders", Name = "Night Raiders", Requires = new[] { "odysseus", "diomedes" },
                Description = "Both gain +1 SPD and +15% Crit.", Scope = SynergyScope.Members, Mods = new[] { new StatMod(StatKey.Speed, 1f), new StatMod(StatKey.Crit, 0.15f) } },
            new SynergyDef { Id = "dearest_companion", Name = "Dearest Companion", Requires = new[] { "odysseus", "polites" },
                Description = "Polites gains +30% ATK while Odysseus is below 50% HP.", Scope = SynergyScope.Members, DearestCompanion = true },
            new SynergyDef { Id = "heralds_word", Name = "Herald's Word", Requires = new[] { "odysseus", "eurybates" },
                Description = "Their buffs and debuffs last 1 turn longer.", Scope = SynergyScope.Members, ExtraStatusTurns = 1 },
            new SynergyDef { Id = "watch_over_the_young", Name = "Watch Over the Young", Requires = new[] { "perimedes", "elpenor" },
                Description = "Elpenor gains +20% DEF. Perimedes's Bleed is 50% stronger.", Scope = SynergyScope.Members, BleedBonus = 0.5f },
            new SynergyDef { Id = "crew_of_ithaca", Name = "Crew of Ithaca", Requires = new[] { "odysseus", "polites", "eurylochus" },
                Description = "The whole party gains +10% ATK and +10% DEF.", Scope = SynergyScope.Party, Mods = new[] { new StatMod(StatKey.Atk, 0.1f), new StatMod(StatKey.Def, 0.1f) } },
            new SynergyDef { Id = "hidden_in_the_belly", Name = "Hidden in the Belly", Requires = new[] { "odysseus", "epeius", "diomedes" },
                Description = "The whole party gains +50% ATK in round 1.", Scope = SynergyScope.Party, Round1AtkBonus = 0.5f },
            new SynergyDef { Id = "under_the_rams", Name = "Under the Rams", Requires = new[] { "odysseus", "polites", "perimedes" },
                Description = "Damage taken -25% while the party is below 50% total HP.", Scope = SynergyScope.Party, LowHpDamageCut = 0.25f },
        };

        public static List<SynergyDef> Resolve(List<string> heroIds)
        {
            var active = new List<SynergyDef>();
            foreach (var s in All)
            {
                bool ok = true;
                foreach (var id in s.Requires) if (!heroIds.Contains(id)) { ok = false; break; }
                if (ok) active.Add(s);
            }
            return active;
        }

        // Puts the bonuses onto the battle's heroes and rules.
        public static void Apply(BattleSystem b, List<SynergyDef> active)
        {
            foreach (var s in active)
            {
                b.ActiveSynergies.Add(s.Name);
                if (s.Round1AtkBonus > 0f) b.Rules.Round1AtkBonus += s.Round1AtkBonus;
                if (s.LowHpDamageCut > 0f) b.Rules.LowHpDamageCut = Math.Max(b.Rules.LowHpDamageCut, s.LowHpDamageCut);
                if (s.DearestCompanion) b.Rules.DearestCompanion = true;

                foreach (var u in b.Allies)
                {
                    bool member = Array.IndexOf(s.Requires, u.Id) >= 0;
                    if (s.Scope == SynergyScope.Members && !member) continue;
                    foreach (var m in s.Mods) u.AddMod(m);
                    u.ExtraStatusTurns += s.ExtraStatusTurns;
                }

                // Special cases that only touch one hero.
                if (s.Id == "watch_over_the_young")
                    foreach (var u in b.Allies)
                    {
                        if (u.Id == "elpenor") u.AddMod(new StatMod(StatKey.Def, 0.2f));
                        if (u.Id == "perimedes") u.BleedBonus += s.BleedBonus;
                    }
            }
        }
    }
}
