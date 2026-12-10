using Oddyseus.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oddyseus.Game
{
    // Holds the current run between scenes. Created automatically the first time anything asks for it,
    // so you never add it to a scene yourself, and you can press Play in any scene.
    public class GameManager : MonoBehaviour
    {
        static GameManager instance;

        public static GameManager Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("GameManager");
                    instance = go.AddComponent<GameManager>();
                    instance.Audio = go.AddComponent<AudioManager>();
                    instance.Transition = go.AddComponent<ScreenTransition>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        public AudioManager Audio { get; private set; }
        public ScreenTransition Transition { get; private set; }
        public GameConfig Config { get { return GameConfig.Instance; } }
        public Run Run { get; private set; }

        // When you press Play inside the Map or Battle scene, load the saved run (or start a test run).
        public Run EnsureRun()
        {
            if (Run != null) return Run;
            Run = SaveSystem.Load();
            if (Run == null)
            {
                Debug.Log("Oddyseus: no run in progress, starting a test run.");
                NewRun();
            }
            return Run;
        }

        public void NewRun()
        {
            Run = Run.Create(Random.Range(1, int.MaxValue), SaveSystem.Meta.UnlockedHeroes());
            SaveSystem.Meta.RunStarted();
            Save();
        }

        public bool ContinueRun()
        {
            Run = SaveSystem.Load();
            return Run != null;
        }

        public void Save()
        {
            if (Run != null) SaveSystem.Save(Run);
        }

        // Called when the player leaves the end screen.
        public void EndRun()
        {
            if (Run != null)
            {
                SaveSystem.Meta.RunEnded(Run);
                SaveSystem.SaveMeta();
            }
            Run = null;
            SaveSystem.Delete();
        }

        // Instant scene change (Map <-> Battle).
        public void LoadScene(string scene)
        {
            SceneManager.LoadScene(scene);
        }

        // Scene change with the petal transition (Title, Lobby, Dungeon Hub, Story).
        public void GoTo(string scene)
        {
            Transition.Play(() => SceneManager.LoadScene(scene), true);
        }

        public void PlayClick() { Audio.PlaySfx(Config.clickSfx); }
    }
}
