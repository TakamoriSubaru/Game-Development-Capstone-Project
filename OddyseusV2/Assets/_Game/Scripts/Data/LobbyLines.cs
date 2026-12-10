using System.Collections.Generic;

namespace Oddyseus.Data
{
    // What the Lobby character says when you tap them. Writers: add lines freely.
    public static class LobbyLines
    {
        static readonly Dictionary<string, string[]> lines = new Dictionary<string, string[]>
        {
            { "odysseus", new[] { "Every island is a puzzle. Every puzzle has a way out.", "Ithaca is waiting. So are the gods, unfortunately.", "Rest while you can. The sea never does." } },
            { "eurylochus", new[] { "Another voyage? Fine. But I'm keeping an eye on you, Captain.", "The men are tired. So am I.", "If this goes wrong, I said so first." } },
            { "diomedes", new[] { "I wounded a god once. Point me at the next one.", "Sitting still makes my spear arm itch.", "Glory doesn't wait in the harbor." } },
            { "epeius", new[] { "Hold still, I'm almost done with this patch.", "I built a horse that ended a war. I can fix a hull.", "Bring me back in one piece and I'll keep you that way." } },
            { "polites", new[] { "Good morning! Isn't the sea beautiful today?", "Whatever we face, we face it together.", "Don't forget to eat something, alright?" } },
            { "perimedes", new[] { "Read the waves. They tell you everything.", "Patience. A small cut is enough if you wait.", "I've sailed worse waters than these. Barely." } },
            { "elpenor", new[] { "Is it time to go? I'm ready! Mostly.", "I'll prove I belong on this crew.", "Did anyone see where I left my sandal?" } },
            { "eurybates", new[] { "The crew is assembled and awaiting your word.", "I'll announce our return when the time comes.", "Fast feet, fast news. That's my job." } },
            { "nobody", new[] { "You keep calling. I keep answering. Who do you think I am?", "I was in the cave too. You just never looked.", "Names are heavy. I put mine down long ago." } },
        };

        public static string Random(string heroId, System.Random rng)
        {
            string[] list;
            if (!lines.TryGetValue(heroId, out list) || list.Length == 0) return "...";
            return list[rng.Next(list.Length)];
        }
    }
}
