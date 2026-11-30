using System.Collections.Generic;
using Oddyseus.Core;

namespace Oddyseus.Data
{
    public class EndingDef
    {
        public string Id;
        public string Title;
        public string Text;
        public string Requirement;      // shown to the player so they know what to aim for
    }

    // GDD 7. The ending depends on who is still alive when the ship reaches Ithaca:
    //   Good   = all 8 heroes alive AND no sailor lost (Men >= starting Men). The hardest.
    //   True   = Odysseus is the ONLY hero left alive.
    //   Normal = anything in between.
    //   Secret = (idea, off by default) the voyage took too long.
    public static class EndingCatalog
    {
        public static readonly EndingDef Good = new EndingDef
        {
            Id = "good", Title = "Good Ending: All Hands Home",
            Requirement = "Every hero alive and no sailor lost.",
            Text = "Every hero and every sailor steps onto Ithaca's shore. The gods threw everything they had at this ship, " +
                   "and not one name has to be carved into stone. Tonight the whole island feasts, and the songs they sing " +
                   "will be about a crew that stayed together."
        };

        public static readonly EndingDef True = new EndingDef
        {
            Id = "true", Title = "True Ending: The Last Man",
            Requirement = "Odysseus is the only hero still alive.",
            Text = "Odysseus reaches Ithaca alone, just as the old story was always told. No one on the beach recognizes " +
                   "the tired man who climbs out of the surf. He carries the names of his crew with him, and he will say " +
                   "every one of them before he says his own."
        };

        public static readonly EndingDef Normal = new EndingDef
        {
            Id = "normal", Title = "Ending: Home at Last",
            Requirement = "Reach Ithaca with some of the crew.",
            Text = "The ship limps into Ithaca's harbor with part of its crew. Not everyone made it, and the empty oars are " +
                   "hard to look at. But home is home, and the fires of the palace are still burning."
        };

        public static readonly EndingDef Secret = new EndingDef
        {
            Id = "secret", Title = "Secret Ending: Too Late",
            Requirement = "???",
            Text = "The voyage took too long. Ithaca has forgotten its king, and the house is cold. Odysseus looks up at " +
                   "the sky that kept him from home, and turns his spear against the old gods."
        };

        public static readonly EndingDef Lost = new EndingDef
        {
            Id = "lost", Title = "Lost at Sea",
            Requirement = "",
            Text = "The voyage ends here. Ithaca waits for a ship that will never come."
        };

        // The three endings a player can collect (Secret is added when it is enabled).
        public static List<EndingDef> Collectable
        {
            get
            {
                var list = new List<EndingDef> { Good, True, Normal };
                if (Balance.SecretEndingEnabled) list.Add(Secret);
                return list;
            }
        }

        public static EndingDef Decide(Run run)
        {
            if (Balance.SecretEndingEnabled && run.TimeAtSea >= Balance.SecretEndingTimeAtSea) return Secret;
            if (IsGood(run)) return Good;
            if (IsTrue(run)) return True;
            return Normal;
        }

        static bool OdysseusAlive(Run run)
        {
            int o = run.IndexOfHero("odysseus");
            return o >= 0 && run.Heroes[o].Alive;
        }

        static bool IsGood(Run run) { return run.AliveHeroCount == run.Heroes.Count && run.Men >= run.StartMen; }
        static bool IsTrue(Run run) { return OdysseusAlive(run) && run.AliveHeroCount == 1; }

        // "If you reached Ithaca right now" - shown during the run so the player can steer toward an ending.
        public static string Forecast(Run run)
        {
            var lines = new List<string>();
            lines.Add("If you reached Ithaca now: " + Decide(run).Title);
            lines.Add("");
            lines.Add("Good: every hero alive (" + run.AliveHeroCount + "/" + run.Heroes.Count + ") and no sailor lost (Men " + run.Men + "/" + run.StartMen + ")");
            lines.Add("True: Odysseus is the only hero left (" + (run.AliveHeroCount - (OdysseusAlive(run) ? 1 : 0)) + " others still alive)");
            lines.Add("Normal: anything in between");
            return string.Join("\n", lines.ToArray());
        }

        // One line per hero for the end screen.
        public static string Epilogue(Run run)
        {
            var lines = new List<string>();
            for (int i = 0; i < run.Heroes.Count; i++)
            {
                string id = run.Heroes[i].Id;
                bool alive = run.Heroes[i].Alive;
                string line;
                if (!heroLines.TryGetValue(id, out line)) continue;
                var name = run.HeroData(i).Name;
                lines.Add(alive ? name + " " + line.Split('|')[0] : name + " " + line.Split('|')[1]);
            }
            return string.Join("\n", lines.ToArray());
        }

        // "alive text|fallen text"
        static readonly Dictionary<string, string> heroLines = new Dictionary<string, string>
        {
            { "odysseus",   "takes back his throne and finally holds his wife and son again.|never sees the shores of Ithaca. The story ends without its hero." },
            { "eurylochus", "grumbles all the way home, then is the first to kneel on the beach.|stood his ground to the very end, stubborn as ever." },
            { "diomedes",   "sails on to Argos, already looking for the next war.|fell like he lived: charging first into the fight." },
            { "epeius",     "builds a new ship for the harbor of Ithaca.|is remembered by every wound he ever closed." },
            { "polites",    "stays at Odysseus's side, as he always promised.|gave his life for his dearest friend. Odysseus keeps his name close." },
            { "perimedes",  "returns to the sea, teaching young sailors to read the waves.|rests now beneath the waves he knew so well." },
            { "elpenor",    "grows up on the voyage and comes home a man.|was the youngest of them all, and the first they mourn." },
            { "eurybates",  "announces the king's return to the whole island.|has no voice left to carry the news home." },
        };

        public static EndingDef Get(string id)
        {
            switch (id)
            {
                case "good": return Good;
                case "true": return True;
                case "normal": return Normal;
                case "secret": return Secret;
                case "lost": return Lost;
            }
            return null;
        }
    }
}
