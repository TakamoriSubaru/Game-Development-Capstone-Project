using System.Collections.Generic;

namespace Oddyseus.Data
{
    // One golden trinket in the Lobby. It appears (and glows) once its Story chapter is cleared.
    public class TrinketDef
    {
        public int Chapter;
        public string Name;
        public string Line;      // what the Lobby character says when it is pressed
    }

    // Who the player starts with, what unlocks what, and the hidden character.
    //   Story chapter cleared -> its heroes + its trinket.
    //   Dungeon achievement   -> some heroes too (see AchievementCatalog), so both modes can unlock them.
    //   All 4 trinkets pressed in story order (1, 2, 3, 4) -> the secret hero Nobody.
    public static class UnlockCatalog
    {
        // Party size is 4 and fielding costs Stamina, so the Dungeon needs a bench from the start.
        public static readonly List<string> StartHeroes = new List<string>
        {
            "odysseus", "eurylochus", "diomedes", "epeius", "polites", "perimedes"
        };

        // Story chapter -> heroes it unlocks (GDD 3.1). Chapters 1 and 2 heroes are already in the start list.
        static readonly Dictionary<int, string[]> chapterHeroes = new Dictionary<int, string[]>
        {
            { 1, new[] { "eurylochus", "diomedes", "epeius" } },
            { 2, new[] { "polites", "perimedes" } },
            { 3, new[] { "elpenor", "eurybates" } },
            { 4, new string[0] },
        };

        public static string[] HeroesForChapter(int chapter)
        {
            string[] list;
            return chapterHeroes.TryGetValue(chapter, out list) ? list : new string[0];
        }

        public static readonly List<TrinketDef> Trinkets = new List<TrinketDef>
        {
            new TrinketDef { Chapter = 1, Name = "Wooden Horse",
                Line = "A little wooden horse. Ten years of war, and a toy and a lie ended it." },
            new TrinketDef { Chapter = 2, Name = "Olive Stake",
                Line = "The stake from the giant's cave. He asked for a name that night. The answer saved us." },
            new TrinketDef { Chapter = 3, Name = "Bag of Winds",
                Line = "Aeolus's bag, empty now. Someone opened it within sight of home. I can still hear the wind." },
            new TrinketDef { Chapter = 4, Name = "Trident Shard",
                Line = "A shard of the Earth-Shaker's trident. He has not forgiven us. He never will." },
        };

        public static TrinketDef Trinket(int chapter)
        {
            foreach (var t in Trinkets) if (t.Chapter == chapter) return t;
            return null;
        }

        // ---------- hints shown under a locked hero's silhouette (Almanac)
        // Vague on purpose: the player has to work it out.
        static readonly Dictionary<string, string> hints = new Dictionary<string, string>
        {
            { "elpenor", "The youngest of the crew waits where the world ends." },
            { "eurybates", "The herald runs ahead to Ithaca. Finish the voyage to meet him." },
            { "nobody", "Four keepsakes are hidden in this house. They remember the order of the voyage." },
        };

        public static string Hint(string heroId)
        {
            string h;
            return hints.TryGetValue(heroId, out h) ? h : "";
        }

        // ---------- the secret hero

        public const string SecretHero = "nobody";

        // Press the trinkets in the order of the story to call him.
        public static readonly int[] SecretOrder = { 1, 2, 3, 4 };

        public const string SecretHint = "Horse, stake, wind, sea... Strange. It feels like they want to be held in order.";

        public const string SecretReveal = "Someone has been standing behind you the whole time.\n\"Who are you?\"\n\"Nobody.\"";
    }
}
