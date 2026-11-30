using Oddyseus.Core;
using Oddyseus.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // The Map scene controller: Pack choice, the island map, Events, Rest Stops, Shop, Crew, and the end screen.
    // Put this on an empty object (e.g. "MapScreen") and drag every panel in.
    public class MapScreen : MonoBehaviour
    {
        [Header("Always visible")]
        [SerializeField] TopBar topBar;
        [SerializeField] MapView mapView;
        [SerializeField] Button crewButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button menuButton;

        [Header("Panels (can start hidden or visible, the script hides them)")]
        [SerializeField] PackSelectPanel packSelectPanel;
        [SerializeField] EventPanel eventPanel;
        [SerializeField] ShopPanel shopPanel;
        [SerializeField] CrewPanel crewPanel;
        [SerializeField] RunEndPanel runEndPanel;
        [SerializeField] SettingsPanel settingsPanel;
        [SerializeField] MessagePanel messagePanel;

        Run run;

        void Start()
        {
            var gm = GameManager.Instance;
            run = gm.EnsureRun();
            gm.Audio.PlayMusic(gm.Config.mapMusic);

            packSelectPanel.Hide();
            eventPanel.Hide();
            shopPanel.Hide();
            crewPanel.Hide();
            runEndPanel.Hide();

            if (crewButton != null) crewButton.onClick.AddListener(() => { UIUtil.Click(); crewPanel.Show(run, Save); });
            if (settingsButton != null) settingsButton.onClick.AddListener(() => { UIUtil.Click(); settingsPanel.Open(); });
            if (menuButton != null) menuButton.onClick.AddListener(() => { UIUtil.Click(); Save(); gm.LoadScene(SceneNames.Title); });

            Refresh();
        }

        void Save()
        {
            GameManager.Instance.Save();
        }

        // Decides what the player sees right now.
        void Refresh()
        {
            topBar.Refresh(run);

            if (run.Status != RunStatus.Active)
            {
                mapView.Build(null, null);
                runEndPanel.Show(run, () =>
                {
                    GameManager.Instance.EndRun();
                    GameManager.Instance.LoadScene(SceneNames.Title);
                });
                return;
            }

            if (run.NeedsPackChoice)
            {
                mapView.Build(null, null);
                packSelectPanel.Show(run, OnPackChosen);
                ShowNotice();   // after the panel, so the message is drawn on top
                return;
            }

            mapView.Build(run, OnNodeClicked);

            // Back on an island that was not finished (Continue, or coming back from a lost Boss fight).
            if (!run.NodeResolved && run.CurrentMapNode != null)
            {
                OpenNode(run.CurrentMapNode, false);
                return;
            }
            ShowNotice();
        }

        void ShowNotice()
        {
            if (string.IsNullOrEmpty(run.Notice)) return;
            string text = run.Notice;
            run.Notice = "";
            Save();
            messagePanel.Show("Onward", text, null);
        }

        void OnPackChosen(int packId)
        {
            run.ChoosePack(packId);
            Save();
            packSelectPanel.Hide();
            Refresh();
        }

        void OnNodeClicked(int nodeId)
        {
            UIUtil.Click();
            var node = run.Enter(nodeId);
            if (node == null) return;
            Save();
            mapView.Build(run, OnNodeClicked);
            OpenNode(node, true);
        }

        // fresh = the player just clicked this island (false = resuming it).
        void OpenNode(MapNode node, bool fresh)
        {
            string revealed = fresh && node.WasUnknown ? "The ? island was: " + MapGraph.TypeName(node.Type) + "." : null;

            if (Run.IsBattleNode(node.Type))
            {
                if (revealed != null)
                {
                    messagePanel.Show("Unknown island", revealed, GoToBattle);
                    return;
                }
                GoToBattle();
                return;
            }

            switch (node.Type)
            {
                case NodeType.Event:
                case NodeType.Resource:
                    var ev = run.CurrentEvent();
                    eventPanel.Show(ev, choice =>
                    {
                        string result = run.ChooseEvent(choice);
                        Save();
                        topBar.Refresh(run);
                        messagePanel.Show(ev.Title, result, Refresh);
                    });
                    break;

                case NodeType.RestStop:
                    messagePanel.Show("Rest Stop",
                        "A quiet harbor. The crew can rest OR trade, not both.\n\n" +
                        "Rest: every hero recovers HP and 1 Stamina.\nShop: buy Food, equipment and Blessings.",
                        new[] { "Rest", "Shop" },
                        new System.Action[] { Rest, OpenShop });
                    break;
            }
        }

        void GoToBattle()
        {
            GameManager.Instance.LoadScene(SceneNames.Battle);
        }

        void Rest()
        {
            string text = run.Rest();
            Save();
            topBar.Refresh(run);
            messagePanel.Show("Rest Stop", text, Refresh);
        }

        void OpenShop()
        {
            shopPanel.Show(run,
                () => { Save(); topBar.Refresh(run); },
                () => { run.LeaveShop(); Save(); Refresh(); });
        }
    }
}
