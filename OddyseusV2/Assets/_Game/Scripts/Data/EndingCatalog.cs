using Oddyseus.Core;

namespace Oddyseus.Data
{
    public class EndingDef
    {
        public string Id;
        public string Title;
        public string Text;
    }

    // GDD 7: Good = everyone home, True = only Odysseus, Normal = some of the crew.
    public static class EndingCatalog
    {
        public static readonly EndingDef Good = new EndingDef { Id = "good", Title = "Good Ending: All Hands Home",
            Text = "Every hero and every sailor steps onto Ithaca's shore. Against all the gods, no one was left behind." };
        public static readonly EndingDef True = new EndingDef { Id = "true", Title = "True Ending: The Last Man",
            Text = "Odysseus reaches Ithaca alone, as the old story says. He carries the names of his crew with him." };
        public static readonly EndingDef Normal = new EndingDef { Id = "normal", Title = "Ending: Home at Last",
            Text = "The ship reaches Ithaca with some of the crew. Not everyone made it, but home is home." };
        public static readonly EndingDef Secret = new EndingDef { Id = "secret", Title = "Secret Ending: Too Late",
            Text = "The journey took too long. Ithaca has forgotten its king, and Odysseus turns his spear against the old gods." };
        public static readonly EndingDef Lost = new EndingDef { Id = "lost", Title = "Lost at Sea",
            Text = "The voyage ends here. Ithaca waits for a ship that will never come." };

        public static EndingDef Decide(Run run)
        {
            if (Balance.SecretEndingEnabled && run.TimeAtSea >= Balance.SecretEndingTimeAtSea) return Secret;

            int alive = run.AliveHeroCount;
            int o = run.IndexOfHero("odysseus");
            bool odysseusAlive = o >= 0 && run.Heroes[o].Alive;

            if (alive == run.Heroes.Count && run.Men >= run.StartMen) return Good;
            if (odysseusAlive && alive == 1) return True;
            return Normal;
        }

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
