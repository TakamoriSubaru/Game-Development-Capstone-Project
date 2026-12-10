using System.Collections.Generic;
using Oddyseus.Core;

namespace Oddyseus.Data
{
    // One Pack = one map. Each Floor has 5 Packs; the player picks 1 of 3 offered.
    public class PackDef
    {
        public int Id;
        public int Floor;
        public string Name;
        public BattleEnv Env;
        public string Boss;
        public string Theme;            // the boss's fighting style
        public float GodRealmChance;    // chance that the map has a God Realm island
        public string Description;
    }

    public static class PackCatalog
    {
        static PackDef P(int id, int floor, string name, BattleEnv env, string boss, string theme, float god, string desc)
        {
            return new PackDef { Id = id, Floor = floor, Name = name, Env = env, Boss = boss, Theme = theme, GodRealmChance = god, Description = desc };
        }

        public static readonly PackDef[] All =
        {
            P(1, 1, "Ismaros", BattleEnv.CoastalRaid, "Cicone Warlord", "Bleed", 0.2f, "The raid that started it all."),
            P(2, 1, "Lotus Shore", BattleEnv.OpenWilds, "Lotus Elder", "Lull", 0.2f, "Sweet flowers that make sailors forget home."),
            P(3, 1, "Cyclops Cave", BattleEnv.Cave, "Polyphemus", "Crush", 0.2f, "A giant's cave full of sheep and bones."),
            P(4, 1, "Triton's Strait", BattleEnv.OpenSea, "Triton", "Guard", 0.2f, "Narrow waters ruled by the sea's herald."),
            P(5, 1, "Aeolus's Isle", BattleEnv.OpenWilds, "Aeolus", "Tempo", 0.6f, "A floating island where the winds are kept."),

            P(6, 2, "Laestrygonian Harbor", BattleEnv.CoastalRaid, "King Antiphates", "Burst", 0.2f, "A calm harbor that hides a giant tribe."),
            P(7, 2, "Circe's Garden", BattleEnv.OpenWilds, "Circe", "Hex", 0.3f, "A witch's home where men become swine."),
            P(8, 2, "Sirens' Reef", BattleEnv.OpenSea, "The Sirens", "Charm", 0.2f, "Beautiful songs over a field of wrecks."),
            P(9, 2, "Thrinacia", BattleEnv.OpenWilds, "Lampetia", "Greed", 0.4f, "The sacred cattle of the Sun graze here."),
            P(10, 2, "Planctae", BattleEnv.CoastalRaid, "The Clashing Rocks", "Pinch", 0.2f, "Cliffs that crash together."),

            P(11, 3, "Gate of Nekyia", BattleEnv.Underworld, "Shade of Ajax", "Reflect", 0.2f, "The door to the land of the dead."),
            P(12, 3, "Tartarus", BattleEnv.Underworld, "Sisyphus", "Burden", 0.2f, "Endless punishment, endless toil."),
            P(13, 3, "Persephone's Threshold", BattleEnv.Underworld, "Gorgon's Shade", "Petrify", 0.4f, "Where the queen of the dead keeps watch."),
            P(14, 3, "Scylla's Lair", BattleEnv.Cave, "Scylla", "Multi-Target", 0.2f, "Six heads wait above the strait."),
            P(15, 3, "Charybdis", BattleEnv.OpenSea, "Charybdis", "Drain", 0.2f, "A whirlpool that swallows ships whole."),

            P(16, 4, "Ogygia", BattleEnv.OpenWilds, "Calypso", "Stasis", 0.3f, "A paradise that will not let you leave."),
            P(17, 4, "Poseidon's Wrath", BattleEnv.OpenSea, "Poseidon", "Storm", 0.3f, "The Earth-Shaker himself rises from the sea."),
            P(18, 4, "Athena's Mind-Palace", BattleEnv.OpenWilds, "Athena's Trial", "Mirror", 0.8f, "A test of wisdom from the grey-eyed goddess."),
            P(19, 4, "Ithaca Shore", BattleEnv.CoastalRaid, "Eurymachus", "Ambush", 0.2f, "Home at last, but the suitors are waiting."),
            P(20, 4, "Ithaca Hall", BattleEnv.Cave, "Antinous", "Siege", 0.2f, "Take back the palace from the suitors."),
        };

        // Floor names from the Dungeon Mode document.
        public static readonly string[] FloorNames = { "Initial Voyage", "Cursed Island", "Edge of the World", "The Journey Home" };

        public static string FloorName(int floor)
        {
            return floor >= 1 && floor <= FloorNames.Length ? FloorNames[floor - 1] : "Floor " + floor;
        }

        public static string EnvName(BattleEnv env)
        {
            switch (env)
            {
                case BattleEnv.OpenSea: return "Open Sea";
                case BattleEnv.CoastalRaid: return "Coastal Raid";
                case BattleEnv.Cave: return "Cave";
                case BattleEnv.Underworld: return "Underworld";
                case BattleEnv.OpenWilds: return "Open Wilds";
                default: return "God Realm";
            }
        }

        public static PackDef Get(int id)
        {
            for (int i = 0; i < All.Length; i++) if (All[i].Id == id) return All[i];
            return null;
        }

        public static List<PackDef> ForFloor(int floor)
        {
            var list = new List<PackDef>();
            for (int i = 0; i < All.Length; i++) if (All[i].Floor == floor) list.Add(All[i]);
            return list;
        }
    }
}
