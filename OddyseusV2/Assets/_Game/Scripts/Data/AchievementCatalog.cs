using System;
using System.Collections.Generic;
using Oddyseus.Core;

namespace Oddyseus.Data
{
    public enum RewardKind { None, Hero, Skin, Title }

    public class Reward
    {
        public RewardKind Kind;
        public string Id;        // hero id, skin id ("odysseus_beggar") or the title text
        public string Label;     // what the Achievements screen shows

        public static Reward Hero(string id, string name) { return new Reward { Kind = RewardKind.Hero, Id = id, Label = "Hero: " + name }; }
        public static Reward Skin(string id, string label) { return new Reward { Kind = RewardKind.Skin, Id = id, Label = "Skin: " + label }; }
        public static Reward Title(string title) { return new Reward { Kind = RewardKind.Title, Id = title, Label = "Title: " + title }; }
    }

    public class AchievementDef
    {
        public string Id;
        public string Name;
        public string Goal;                     // shown to the player
        public bool Hidden;                     // name shows "???" until done
        public string Tease;                    // hidden achievements: a vague hint shown instead of the goal
        public Reward Reward;
        public Func<MetaProgress, bool> Done;
    }

    // Dungeon Mode achievements. Rewards: heroes, skins (art by id in GameConfig > Portraits / Lobby Art) and titles.
    // Designers: add more freely. A dungeon-only extra hero = add the hero to HeroCatalog and give it here as a Reward.
    public static class AchievementCatalog
    {
        static AchievementDef A(string id, string name, string goal, Reward reward, Func<MetaProgress, bool> done, bool hidden = false, string tease = "")
        {
            return new AchievementDef { Id = id, Name = name, Goal = goal, Reward = reward, Done = done, Hidden = hidden, Tease = tease };
        }

        static int RelicsFound(MetaProgress m)
        {
            int n = 0;
            foreach (var e in ItemCatalog.Equipment) if (m.SeenItems.Contains(e.Id)) n++;
            return n;
        }

        static bool AllGods(MetaProgress m)
        {
            foreach (var b in ItemCatalog.Blessings) if (!m.SeenBlessings.Contains(b.Id)) return false;
            return true;
        }

        public static readonly List<AchievementDef> All = new List<AchievementDef>
        {
            A("set_sail", "Set Sail", "Start your first voyage.",
              Reward.Title("Deckhand"), m => m.RunsStarted >= 1),
            A("blooded", "Blooded", "Win 10 battles.",
              Reward.Title("Oarsman"), m => m.BattlesWon >= 10),
            A("first_boss", "Monster Slayer", "Defeat a boss.",
              Reward.Title("Monster Slayer"), m => m.BeatenPacks.Count >= 1),
            A("edge", "Edge of the World", "Reach the third floor.",
              Reward.Hero("elpenor", "Elpenor"), m => m.BestFloor >= 3),
            A("home", "Home at Last", "Finish a voyage.",
              Reward.Hero("eurybates", "Eurybates"), m => m.RunsWon >= 1),
            A("shipwreck", "Lost at Sea", "Lose a voyage.",
              Reward.Title("Shipwrecked"), m => m.RunsLost >= 1),
            A("spoils", "Spoils of War", "Find 10 different relics.",
              Reward.Title("Collector"), m => RelicsFound(m) >= 10),
            A("veteran", "Veteran of the Wine-Dark Sea", "Win 50 battles.",
              Reward.Skin("diomedes_argive", "Diomedes, Argive Plate"), m => m.BattlesWon >= 50),
            A("ten_heads", "Ten Heads on the Mast", "Defeat 10 different bosses.",
              Reward.Skin("odysseus_beggar", "Odysseus, Beggar King"), m => m.BeatenPacks.Count >= 10),
            A("pantheon", "Favored by Olympus", "Receive a blessing from every god.",
              Reward.Skin("polites_laurel", "Polites, Laurel Crown"), AllGods),
            A("all_bosses", "Bane of Monsters", "Defeat every boss.",
              Reward.Title("Bane of Monsters"), m => m.BeatenPacks.Count >= PackCatalog.All.Length),
            A("good_end", "All Hands Home", "Bring everyone home.",
              Reward.Skin("eurylochus_ithacan", "Eurylochus, Captain of Ithaca"), m => m.Endings.Contains("good"), true, "Leave no one behind."),
            A("true_end", "The Last Man", "Come home alone.",
              Reward.Title("The Last Man"), m => m.Endings.Contains("true"), true, "Some come home alone."),
            A("nobody", "Who Are You?", "Meet Nobody.",
              Reward.Title("Friend of Nobody"), m => m.HasHero(UnlockCatalog.SecretHero), true, "Someone in this house has no name. Look closely."),
        };

        public static AchievementDef Get(string id)
        {
            foreach (var a in All) if (a.Id == id) return a;
            return null;
        }
    }
}
