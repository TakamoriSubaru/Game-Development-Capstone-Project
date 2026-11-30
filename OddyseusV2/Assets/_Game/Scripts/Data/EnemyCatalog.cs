using System;
using System.Collections.Generic;
using Oddyseus.Core;

namespace Oddyseus.Data
{
    // Regular enemies per Battle Island variant, plus one boss per Pack (built from its Theme).
    // Stats are for Floor 1; later Floors scale them with Balance.FloorScaling.
    public static class EnemyCatalog
    {
        const TargetType One = TargetType.SingleEnemy;
        const TargetType AllE = TargetType.AllEnemies;
        const TargetType Ally = TargetType.SingleAlly;
        const TargetType AllA = TargetType.AllAllies;
        const TargetType Self = TargetType.Self;

        static EnemyAI Fighter() { return new EnemyAI { Attack = 5, Defend = 1 }; }
        static EnemyAI Support() { return new EnemyAI { Attack = 3, Defend = 1, Buff = 2, Debuff = 2, Heal = 3 }; }
        static EnemyAI BossAI() { return new EnemyAI { Attack = 5, Defend = 1, Buff = 1.5f, Debuff = 1.5f, Heal = 2 }; }

        // Must be declared BEFORE All: static fields are set up from top to bottom.
        static readonly Dictionary<string, BattleEnv> envOf = new Dictionary<string, BattleEnv>();

        public static readonly List<UnitData> All = new List<UnitData>
        {
            // Open Sea
            E("sea_raider", "Sea Raider", BattleEnv.OpenSea, 60, 14, 8, 3, 5, Fighter(),
              Skill.Dmg("Cutlass", "", One, 1.0f), Skill.Dmg("Boarding Rush", "", AllE, 0.5f)),
            E("sea_serpent", "Sea Serpent", BattleEnv.OpenSea, 80, 16, 10, 2, 4, Fighter(),
              Skill.DmgFx("Venom Bite", "", One, 0.9f, StatusType.Bleed, 2, 0.05f), Skill.Dmg("Coil", "", One, 1.1f)),
            E("storm_harpy", "Storm Harpy", BattleEnv.OpenSea, 45, 15, 5, 5, 7, Support(),
              Skill.Dmg("Talon Dive", "", One, 1.0f), Skill.Fx("Screech", "", AllE, StatusType.AtkDown, 2, 0.15f)),

            // Coastal Raid
            E("cicone_warrior", "Cicone Warrior", BattleEnv.CoastalRaid, 70, 15, 12, 3, 5, Fighter(),
              Skill.Dmg("Spear Jab", "", One, 1.0f), Skill.Fx("Raise Shield", "", Self, StatusType.Guard, 1, 0.5f)),
            E("cicone_archer", "Cicone Archer", BattleEnv.CoastalRaid, 50, 17, 6, 4, 6, Fighter(),
              Skill.Dmg("Arrow", "", One, 1.0f), Skill.Dmg("Volley", "", AllE, 0.45f)),
            E("cicone_shaman", "Cicone Shaman", BattleEnv.CoastalRaid, 55, 12, 8, 3, 5, Support(),
              Skill.Dmg("Bone Staff", "", One, 0.8f), Skill.Heal("War Chant", "", Ally, 1.4f), Skill.Fx("Curse", "", One, StatusType.DefDown, 2, 0.2f)),

            // Cave / Lair
            E("cave_brute", "Cave Brute", BattleEnv.Cave, 100, 18, 14, 2, 3, Fighter(),
              Skill.Dmg("Club", "", One, 1.1f), Skill.Fx("Thick Hide", "", Self, StatusType.DefUp, 2, 0.3f)),
            E("giant_rat", "Giant Rat", BattleEnv.Cave, 40, 12, 5, 4, 6, Fighter(),
              Skill.DmgFx("Gnaw", "", One, 0.9f, StatusType.Bleed, 2, 0.04f)),
            E("rock_thrower", "Rock Thrower", BattleEnv.Cave, 70, 16, 10, 3, 4, Fighter(),
              Skill.Dmg("Hurl Stone", "", One, 1.1f), Skill.Dmg("Rockslide", "", AllE, 0.5f)),

            // Underworld
            E("shade", "Shade", BattleEnv.Underworld, 60, 15, 6, 4, 6, Support(),
              Skill.Dmg("Cold Touch", "", One, 1.0f), Skill.Fx("Despair", "", One, StatusType.AtkDown, 2, 0.25f)),
            E("bone_warrior", "Bone Warrior", BattleEnv.Underworld, 80, 16, 14, 2, 4, Fighter(),
              Skill.Dmg("Rusted Blade", "", One, 1.1f), Skill.Fx("Bone Shield", "", Self, StatusType.Guard, 1, 0.5f)),
            E("lost_soul", "Lost Soul", BattleEnv.Underworld, 50, 13, 5, 3, 5, Support(),
              Skill.Dmg("Wail", "", AllE, 0.45f), Skill.Heal("Soul Mend", "", Ally, 1.3f)),

            // Open Wilds
            E("wild_boar", "Wild Boar", BattleEnv.OpenWilds, 75, 17, 10, 3, 5, Fighter(),
              Skill.Dmg("Gore", "", One, 1.1f), Skill.Dmg("Trample", "", AllE, 0.5f)),
            E("enchanted_wolf", "Enchanted Wolf", BattleEnv.OpenWilds, 55, 16, 8, 5, 7, Fighter(),
              Skill.DmgFx("Savage Bite", "", One, 1.0f, StatusType.Bleed, 2, 0.04f)),
            E("lotus_eater", "Lotus Eater", BattleEnv.OpenWilds, 55, 10, 8, 3, 5, Support(),
              Skill.Dmg("Slap", "", One, 0.8f), Skill.Fx("Lotus Dust", "", AllE, StatusType.AtkDown, 2, 0.2f), Skill.Heal("Nectar", "", Ally, 1.3f)),
        };

        static UnitData E(string id, string name, BattleEnv env, int hp, int atk, int def, int sMin, int sMax, EnemyAI ai, params Skill[] skills)
        {
            envOf[id] = env;
            return new UnitData
            {
                Id = id, Name = name, Role = Role.DPS, MaxHp = hp, Atk = atk, Def = def,
                SpeedMin = sMin, SpeedMax = sMax, AI = ai, Skills = new List<Skill>(skills)
            };
        }

        public static UnitData Get(string id)
        {
            for (int i = 0; i < All.Count; i++) if (All[i].Id == id) return All[i];
            return null;
        }

        public static List<UnitData> ForEnv(BattleEnv env)
        {
            var list = new List<UnitData>();
            foreach (var d in All) if (envOf[d.Id] == env) list.Add(d);
            return list;
        }

        // Copy of a template, stronger on later Floors.
        static UnitData Scaled(UnitData template, int floor, float extra)
        {
            var d = template.Clone();
            float m = (1f + Balance.FloorScaling * (floor - 1)) * extra;
            d.MaxHp = (int)Math.Round(d.MaxHp * m);
            d.Atk = (int)Math.Round(d.Atk * m);
            d.Def = (int)Math.Round(d.Def * (1f + 0.5f * (m - 1f)));
            return d;
        }

        // Builds the enemies for one node.
        public static Encounter BuildEncounter(PackDef pack, int floor, NodeType type, Random rng)
        {
            var enc = new Encounter { Env = type == NodeType.GodRealm ? BattleEnv.GodRealm : pack.Env };
            var pool = ForEnv(pack.Env);
            int count;
            float extra = 1f;

            switch (type)
            {
                case NodeType.Boss:
                    var boss = BuildBoss(pack, floor);
                    enc.Enemies.Add(boss);
                    int minions = floor >= 3 ? 2 : 1;
                    for (int i = 0; i < minions; i++) enc.Enemies.Add(Scaled(pool[rng.Next(pool.Count)], floor, 1f));
                    NumberDuplicates(enc.Enemies);
                    enc.Title = "Boss: " + boss.Name;
                    enc.Gold = Balance.GoldPerBoss + Balance.GoldPerFloor * floor;
                    return enc;
                case NodeType.Elite:
                    count = 3; extra = Balance.EliteScaling;
                    enc.Title = "Elite Battle";
                    enc.Gold = Balance.GoldPerElite;
                    break;
                case NodeType.GodRealm:
                    count = 3; extra = Balance.EliteScaling;
                    enc.Title = "God Realm";
                    enc.Gold = Balance.GoldPerElite;
                    break;
                default:
                    count = rng.Next(2, 4);
                    enc.Title = "Battle";
                    enc.Gold = Balance.GoldPerBattle;
                    break;
            }
            enc.Gold += Balance.GoldPerFloor * floor;
            for (int i = 0; i < count; i++)
            {
                var d = Scaled(pool[rng.Next(pool.Count)], floor, extra);
                if (type == NodeType.GodRealm)
                {
                    // GDD 4: God Realm enemies carry god boons.
                    d.Name = "Divine " + d.Name;
                    d.Def = (int)Math.Round(d.Def * 1.2f);
                }
                enc.Enemies.Add(d);
            }
            NumberDuplicates(enc.Enemies);
            return enc;
        }

        // "Sea Raider", "Sea Raider" -> "Sea Raider A", "Sea Raider B"
        static void NumberDuplicates(List<UnitData> list)
        {
            var counts = new Dictionary<string, int>();
            foreach (var d in list) counts[d.Name] = counts.ContainsKey(d.Name) ? counts[d.Name] + 1 : 1;
            var seen = new Dictionary<string, int>();
            foreach (var d in list)
            {
                if (counts[d.Name] < 2) continue;
                string baseName = d.Name;
                int k = seen.ContainsKey(baseName) ? seen[baseName] : 0;
                seen[baseName] = k + 1;
                d.Name = baseName + " " + (char)('A' + k);
            }
        }

        // One boss per Pack. The Theme decides the skills.
        public static UnitData BuildBoss(PackDef pack, int floor)
        {
            var d = new UnitData
            {
                Id = "boss_" + pack.Id, Name = pack.Boss, Title = pack.Theme, Role = Role.DPS, IsBoss = true,
                MaxHp = 260, Atk = 20, Def = 16, SpeedMin = 3, SpeedMax = 5, AI = BossAI(),
                Skills = new List<Skill>(BossSkills(pack.Theme))
            };
            return Scaled(d, floor, 1f);
        }

        static Skill[] BossSkills(string theme)
        {
            switch (theme)
            {
                case "Bleed": return new[] { Skill.DmgFx("Rending Spear", "", One, 1.2f, StatusType.Bleed, 3, 0.06f), Skill.DmgFx("Cleave", "", AllE, 0.6f, StatusType.Bleed, 2, 0.04f), Skill.Fx("Warlord's Shout", "", Self, StatusType.AtkUp, 2, 0.3f) };
                case "Lull": return new[] { Skill.Dmg("Petal Lash", "", One, 1.0f), Skill.Fx("Lotus Haze", "", AllE, StatusType.AtkDown, 2, 0.25f), Skill.Heal("Bloom", "", Self, 1.2f) };
                case "Crush": return new[] { Skill.Dmg("Boulder Smash", "", One, 1.6f), Skill.Dmg("Stomp", "", AllE, 0.7f), Skill.Fx("Roar", "", Self, StatusType.AtkUp, 2, 0.3f) };
                case "Guard": return new[] { Skill.Dmg("Trident Jab", "", One, 1.1f), Skill.Dmg("Tidal Wave", "", AllE, 0.6f), Skill.Fx("Coral Shell", "", Self, StatusType.Guard, 2, 0.5f) };
                case "Tempo": return new[] { Skill.Dmg("Wind Shear", "", One, 1.1f), Skill.Dmg("Gale", "", AllE, 0.6f), Skill.Fx("Tailwind", "", Self, StatusType.SpdUp, 3, 3f) };
                case "Burst": return new[] { Skill.Dmg("Giant's Hurl", "", One, 1.7f), Skill.Dmg("Crushing Grip", "", One, 1.2f), Skill.Heal("Feast", "", Self, 1.0f) };
                case "Hex": return new[] { Skill.Dmg("Witch Bolt", "", One, 1.2f), Skill.Fx("Hex", "", One, StatusType.DefDown, 2, 0.3f), Skill.Fx("Transmute", "", AllE, StatusType.AtkDown, 2, 0.2f) };
                case "Charm": return new[] { Skill.DmgFx("Talons", "", One, 1.1f, StatusType.Bleed, 2, 0.04f), Skill.Dmg("Shriek", "", AllE, 0.6f), Skill.Fx("Siren Song", "", AllE, StatusType.AtkDown, 2, 0.3f) };
                case "Greed": return new[] { Skill.Dmg("Golden Strike", "", One, 1.2f), Skill.Dmg("Stampede", "", AllE, 0.6f), Skill.Fx("Sun Glare", "", AllE, StatusType.DefDown, 2, 0.2f) };
                case "Pinch": return new[] { Skill.Dmg("Clashing Rocks", "", AllE, 0.8f), Skill.Dmg("Grind", "", One, 1.3f) };
                case "Reflect": return new[] { Skill.Dmg("Spear of Ajax", "", One, 1.4f), Skill.Fx("Shield Wall", "", Self, StatusType.Guard, 2, 0.5f), Skill.Fx("Grim Resolve", "", Self, StatusType.DefUp, 2, 0.4f) };
                case "Burden": return new[] { Skill.Dmg("Crush", "", One, 1.3f), Skill.Dmg("Boulder Roll", "", AllE, 0.7f), Skill.Fx("Endless Toil", "", One, StatusType.AtkDown, 2, 0.3f) };
                case "Petrify": return new[] { Skill.Dmg("Bite", "", One, 1.2f), Skill.DmgFx("Serpent Hair", "", AllE, 0.5f, StatusType.Bleed, 2, 0.03f), Skill.Fx("Stone Gaze", "", One, StatusType.DefDown, 2, 0.4f) };
                case "Multi-Target": return new[] { Skill.Dmg("Six Heads", "", AllE, 0.8f), Skill.Dmg("Snatch", "", One, 1.3f), Skill.DmgFx("Lash", "", AllE, 0.5f, StatusType.Bleed, 2, 0.04f) };
                case "Drain": return new[] { Skill.Dmg("Whirlpool", "", AllE, 0.7f), Skill.DmgFx("Undertow", "", One, 1.2f, StatusType.AtkDown, 2, 0.2f), Skill.Heal("Swallow", "", Self, 1.2f) };
                case "Stasis": return new[] { Skill.Dmg("Weave", "", One, 1.1f), Skill.Fx("Enchanting Song", "", AllE, StatusType.AtkDown, 2, 0.25f), Skill.Heal("Tend", "", Self, 1.0f) };
                case "Storm": return new[] { Skill.Dmg("Trident", "", One, 1.5f), Skill.Dmg("Earthquake", "", AllE, 0.9f), Skill.Fx("Wrath", "", Self, StatusType.AtkUp, 2, 0.3f) };
                case "Mirror": return new[] { Skill.Dmg("Wisdom Strike", "", One, 1.3f), Skill.Fx("Owl Gaze", "", AllE, StatusType.DefDown, 2, 0.2f), Skill.Fx("Aegis", "", Self, StatusType.DefUp, 2, 0.4f) };
                case "Ambush": return new[] { Skill.Dmg("Ambush", "", AllE, 0.7f), Skill.DmgFx("Dagger", "", One, 1.2f, StatusType.Bleed, 2, 0.05f) };
                case "Siege": return new[] { Skill.Dmg("Spear", "", One, 1.3f), Skill.Dmg("Arrow Rain", "", AllE, 0.7f), Skill.Fx("Taunt", "", One, StatusType.AtkDown, 2, 0.3f), Skill.Heal("Suitors' Feast", "", Self, 1.0f) };
            }
            return new[] { Skill.Dmg("Strike", "", One, 1.2f), Skill.Dmg("Sweep", "", AllE, 0.6f) };
        }
    }
}
