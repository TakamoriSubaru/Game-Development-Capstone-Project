using Oddyseus.Core;
using UnityEngine;

namespace Oddyseus.Game
{
    // Saves the run as JSON in PlayerPrefs. PlayerPrefs also works in the Web (itch.io) build.
    public static class SaveSystem
    {
        const string KeyRun = "Oddyseus.Run";
        const string KeyRunsWon = "Oddyseus.RunsWon";
        const string KeyBestFloor = "Oddyseus.BestFloor";

        public static bool HasSave { get { return PlayerPrefs.HasKey(KeyRun); } }

        public static void Save(Run run)
        {
            if (run == null) return;
            PlayerPrefs.SetString(KeyRun, JsonUtility.ToJson(run));
            if (run.Floor > BestFloor) PlayerPrefs.SetInt(KeyBestFloor, run.Floor);
            PlayerPrefs.Save();
        }

        public static Run Load()
        {
            if (!HasSave) return null;
            try
            {
                var run = JsonUtility.FromJson<Run>(PlayerPrefs.GetString(KeyRun));
                if (run == null || run.Heroes == null || run.Heroes.Count == 0) return null;
                return run;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Oddyseus: save file could not be read, starting fresh. " + e.Message);
                return null;
            }
        }

        public static void Delete()
        {
            PlayerPrefs.DeleteKey(KeyRun);
            PlayerPrefs.Save();
        }

        public static void RecordWin()
        {
            PlayerPrefs.SetInt(KeyRunsWon, RunsWon + 1);
            PlayerPrefs.Save();
        }

        public static int RunsWon { get { return PlayerPrefs.GetInt(KeyRunsWon, 0); } }

        // Which hero stands in the Lobby (hero id).
        public static string LobbyHero
        {
            get { return PlayerPrefs.GetString("Oddyseus.LobbyHero", "odysseus"); }
            set { PlayerPrefs.SetString("Oddyseus.LobbyHero", value); PlayerPrefs.Save(); }
        }

        // ---------- endings collected ----------

        const string KeyEndings = "Oddyseus.EndingsFound";

        public static bool HasEnding(string id)
        {
            return ("," + PlayerPrefs.GetString(KeyEndings, "") + ",").Contains("," + id + ",");
        }

        public static void RecordEnding(string id)
        {
            if (string.IsNullOrEmpty(id) || id == "lost" || HasEnding(id)) return;
            string cur = PlayerPrefs.GetString(KeyEndings, "");
            PlayerPrefs.SetString(KeyEndings, cur.Length == 0 ? id : cur + "," + id);
            PlayerPrefs.Save();
        }

        public static int EndingsFound
        {
            get
            {
                int n = 0;
                foreach (var e in Oddyseus.Data.EndingCatalog.Collectable) if (HasEnding(e.Id)) n++;
                return n;
            }
        }
        public static int BestFloor { get { return PlayerPrefs.GetInt(KeyBestFloor, 0); } }
    }
}
