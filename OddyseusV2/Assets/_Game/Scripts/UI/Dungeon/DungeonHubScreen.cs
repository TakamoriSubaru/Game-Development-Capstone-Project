using System.Text;
using Oddyseus.Core;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // The DungeonHub scene (like Limbus Company's Mirror Dungeon screen):
    //   left   : Achievements, Armory, Maps buttons (each opens its screen with the petal transition)
    //   center : big art of the voyage
    //   right  : player title, voyage status, records, and the Set Sail / Continue button
    //   top    : Back (to the Lobby's map table)
    // Put this on an empty object (e.g. "DungeonHubScreen") and fill the slots.
    public class DungeonHubScreen : MonoBehaviour
    {
        [Header("Left")]
        [SerializeField] Button achievementsButton;
        [SerializeField] Button armoryButton;
        [SerializeField] Button mapsButton;

        [Header("Center")]
        [Tooltip("Optional: shows the art of the map in progress (GameConfig > Pack Art)")]
        [SerializeField] Image voyageArt;
        [SerializeField] TMP_Text voyageNameText;

        [Header("Right")]
        [Tooltip("The player's title (chosen in Achievements)")]
        [SerializeField] TMP_Text titleText;
        [Tooltip("e.g. Exploring: Before departure")]
        [SerializeField] TMP_Text statusText;
        [Tooltip("Optional: voyages completed, best floor, endings found")]
        [SerializeField] TMP_Text recordText;
        [Tooltip("Set Sail (new voyage) or Continue")]
        [SerializeField] Button enterButton;
        [Tooltip("Optional: shown only while a voyage is underway")]
        [SerializeField] Button abandonButton;

        [Header("Top")]
        [SerializeField] Button backButton;

        [Header("Panels")]
        [SerializeField] AchievementsPanel achievementsPanel;
        [SerializeField] ArmoryPanel armoryPanel;
        [SerializeField] MapsPanel mapsPanel;
        [SerializeField] MessagePanel messagePanel;

        GameManager GM { get { return GameManager.Instance; } }
        bool leaving;

        void Start()
        {
            GM.Audio.PlayMusic(GM.Config.dungeonHubMusic != null ? GM.Config.dungeonHubMusic : GM.Config.lobbyMusic);
            if (SaveSystem.HasSave) GM.ContinueRun();

            achievementsButton.onClick.AddListener(() => OpenPanel(achievementsPanel));
            armoryButton.onClick.AddListener(() => OpenPanel(armoryPanel));
            mapsButton.onClick.AddListener(() => OpenPanel(mapsPanel));
            enterButton.onClick.AddListener(Enter);
            if (abandonButton != null) abandonButton.onClick.AddListener(Abandon);
            backButton.onClick.AddListener(Back);

            if (achievementsPanel != null) achievementsPanel.Hide();
            if (armoryPanel != null) armoryPanel.Hide();
            if (mapsPanel != null) mapsPanel.Hide();

            Refresh();
            ShowNewAchievements();
        }

        void Refresh()
        {
            var meta = SaveSystem.Meta;
            var run = SaveSystem.HasSave ? GM.Run : null;

            UIUtil.SetText(titleText, string.IsNullOrEmpty(meta.Title) ? "" : meta.Title);

            if (run == null)
            {
                UIUtil.SetText(voyageNameText, "The Voyage Home");
                UIUtil.SetText(statusText, "Exploring:\n<size=80%>Before departure</size>");
                UIUtil.SetSprite(voyageArt, GM.Config.defaultBackground);
                UIUtil.SetButtonText(enterButton, "Set Sail");
            }
            else
            {
                var pack = run.CurrentPack;
                UIUtil.SetText(voyageNameText, pack != null ? pack.Name : PackCatalog.FloorName(run.Floor));
                UIUtil.SetText(statusText, "Exploring:\n<size=80%>Floor " + run.Floor + " · " +
                    (pack != null ? pack.Name : "Choosing a course") + "</size>");
                UIUtil.SetSprite(voyageArt, pack != null ? GM.Config.PackArt(pack.Id) : GM.Config.defaultBackground);
                UIUtil.SetButtonText(enterButton, "Continue");
            }
            if (abandonButton != null) abandonButton.gameObject.SetActive(run != null);

            UIUtil.SetText(recordText,
                "Voyages completed: " + meta.RunsWon +
                "\nBest floor: " + meta.BestFloor +
                "\nEndings found: " + SaveSystem.EndingsFound + "/" + EndingCatalog.Collectable.Count);
        }

        // Shows the achievements finished since the last visit, once.
        void ShowNewAchievements()
        {
            var meta = SaveSystem.Meta;
            if (meta.NewAchievements.Count == 0 || messagePanel == null) return;
            var sb = new StringBuilder();
            foreach (var id in meta.NewAchievements)
            {
                var a = AchievementCatalog.Get(id);
                if (a != null) sb.Append(a.Name).Append("\n<size=80%>").Append(a.Reward.Label).Append("</size>\n\n");
            }
            meta.NewAchievements.Clear();
            SaveSystem.SaveMeta();
            messagePanel.Show("Achievement unlocked", sb.ToString().TrimEnd(), null);
        }

        void OpenPanel(Panel panel)
        {
            if (leaving || panel == null) return;
            UIUtil.Click();
            GM.Transition.Play(() =>
            {
                System.Action close = () => GM.Transition.Play(() => { panel.Hide(); Refresh(); });
                if (panel is AchievementsPanel) ((AchievementsPanel)panel).Show(close);
                else if (panel is ArmoryPanel) ((ArmoryPanel)panel).Show(close);
                else if (panel is MapsPanel) ((MapsPanel)panel).Show(close);
            });
        }

        void Enter()
        {
            if (leaving) return;
            UIUtil.Click();
            leaving = true;
            if (!SaveSystem.HasSave || GM.Run == null) GM.NewRun();
            GM.GoTo(SceneNames.Map);
        }

        void Abandon()
        {
            if (leaving) return;
            UIUtil.Click();
            messagePanel.Show("Abandon the voyage?", "The ship turns back. Everything found on this voyage stays in the Armory.",
                new[] { "Abandon", "Cancel" },
                new System.Action[]
                {
                    () =>
                    {
                        if (GM.Run != null) GM.Run.Status = RunStatus.Lost;
                        GM.EndRun();
                        Refresh();
                        ShowNewAchievements();
                    },
                    null
                });
        }

        void Back()
        {
            if (leaving) return;
            UIUtil.Click();
            leaving = true;
            LobbyScreen.OpenTableOnLoad = true;
            GM.GoTo(SceneNames.Lobby);
        }
    }
}
