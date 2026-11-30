using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Title scene. Put this on an empty object (e.g. "TitleScreen") and drag the buttons in.
    public class TitleScreen : MonoBehaviour
    {
        [SerializeField] Button continueButton;
        [SerializeField] Button newRunButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button quitButton;
        [SerializeField] SettingsPanel settingsPanel;
        [SerializeField] MessagePanel messagePanel;
        [Tooltip("Optional: shows runs won and best floor")]
        [SerializeField] TMP_Text statsText;

        void Start()
        {
            var gm = GameManager.Instance;
            gm.Audio.PlayMusic(gm.Config.titleMusic);

            continueButton.onClick.AddListener(Continue);
            newRunButton.onClick.AddListener(NewRun);
            if (settingsButton != null) settingsButton.onClick.AddListener(() => { UIUtil.Click(); settingsPanel.Open(); });
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(Application.Quit);
                // Quit does nothing in a browser, so hide it in the Web build.
                quitButton.gameObject.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
            }

            continueButton.interactable = SaveSystem.HasSave;
            if (statsText != null)
                statsText.text = SaveSystem.RunsWon > 0 || SaveSystem.BestFloor > 0
                    ? "Voyages completed: " + SaveSystem.RunsWon + "   Best floor: " + SaveSystem.BestFloor +
                      "   Endings found: " + SaveSystem.EndingsFound + "/" + Oddyseus.Data.EndingCatalog.Collectable.Count
                    : "";
        }

        void Continue()
        {
            UIUtil.Click();
            if (GameManager.Instance.ContinueRun()) GameManager.Instance.LoadScene(SceneNames.Map);
            else
            {
                continueButton.interactable = false;
                messagePanel.Show("No voyage found", "The saved run could not be loaded. Start a new run.", null);
            }
        }

        void NewRun()
        {
            UIUtil.Click();
            if (SaveSystem.HasSave)
            {
                messagePanel.Show("Start a new voyage?", "Your current run will be lost.",
                    new[] { "Start new", "Cancel" },
                    new System.Action[] { StartNew, null });
                return;
            }
            StartNew();
        }

        void StartNew()
        {
            GameManager.Instance.NewRun();
            GameManager.Instance.LoadScene(SceneNames.Map);
        }
    }
}
