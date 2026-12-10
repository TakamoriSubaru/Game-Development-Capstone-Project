using Oddyseus.Core;
using UnityEngine;

namespace Oddyseus.Game
{
    // Saves the run and the permanent progress as JSON in PlayerPrefs. PlayerPrefs also works in the Web (itch.io) build.
    public static class SaveSystem
    {
        const string KeyRun = "Oddyseus.Run";

        public static bool HasSave { get { return PlayerPrefs.HasKey(KeyRun); } }

        public static void Save(Run run)
        {
            if (run == null) return;
            PlayerPrefs.SetString(KeyRun, JsonUtility.ToJson(run));
            Meta.Absorb(run);
            SaveMeta();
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

        // ---------- progress that stays between runs (achievements, discoveries, unlocks)

        const string KeyMeta = "Oddyseus.Meta";
        static MetaProgress meta;

        public static MetaProgress Meta
        {
            get
            {
                if (meta != null) return meta;
                if (PlayerPrefs.HasKey(KeyMeta))
                {
                    try { meta = JsonUtility.FromJson<MetaProgress>(PlayerPrefs.GetString(KeyMeta)); }
                    catch (System.Exception e) { Debug.LogWarning("Oddyseus: progress could not be read. " + e.Message); }
                }
                if (meta == null)
                {
                    meta = new MetaProgress();
                    // keep records from the older save format
                    meta.RunsWon = PlayerPrefs.GetInt("Oddyseus.RunsWon", 0);
                    meta.BestFloor = PlayerPrefs.GetInt("Oddyseus.BestFloor", 0);
                    foreach (var id in PlayerPrefs.GetString("Oddyseus.EndingsFound", "").Split(','))
                        if (id.Length > 0) meta.Endings.Add(id);
                }
                return meta;
            }
        }

        public static void SaveMeta()
        {
            PlayerPrefs.SetString(KeyMeta, JsonUtility.ToJson(Meta));
            PlayerPrefs.Save();
        }

        // Story mode (Steven & Ben): call this when the player clears a chapter.
        //   Oddyseus.Game.SaveSystem.CompleteChapter(1);
        public static void CompleteChapter(int chapter)
        {
            Meta.CompleteChapter(chapter);
            SaveMeta();
        }

        // Testing only: wipes achievements, discoveries and unlocks.
        public static void ResetMeta()
        {
            meta = new MetaProgress();
            SaveMeta();
        }

        public static int RunsWon { get { return Meta.RunsWon; } }
        public static int BestFloor { get { return Meta.BestFloor; } }

        // Which hero stands in the Lobby (hero id). Falls back to Odysseus if that hero is locked.
        public static string LobbyHero
        {
            get
            {
                string id = PlayerPrefs.GetString("Oddyseus.LobbyHero", "odysseus");
                return Meta.HasHero(id) ? id : "odysseus";
            }
            set { PlayerPrefs.SetString("Oddyseus.LobbyHero", value); PlayerPrefs.Save(); }
        }

        // ---------- endings collected

        public static bool HasEnding(string id) { return Meta.Endings.Contains(id); }

        public static int EndingsFound
        {
            get
            {
                int n = 0;
                foreach (var e in Oddyseus.Data.EndingCatalog.Collectable) if (HasEnding(e.Id)) n++;
                return n;
            }
        }
    }
}
