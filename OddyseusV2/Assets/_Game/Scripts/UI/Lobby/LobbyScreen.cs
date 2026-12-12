using System.Collections;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // The Lobby: one room you explore with the mouse (Hub view). Parts of the room are HubObjects:
    //   the door (Exit), a shelf (Almanac), and one object each for Story and Dungeon. They highlight on hover
    //   and play a sound when pressed. Settings is a normal button.
    // Hidden keepsakes (TrinketObject, one per Story chapter cleared) do NOT highlight; pressing one shows a line
    // in the caption box. Pressing all 4 in story order calls the secret hero.
    // Optional extras that still work: a Lobby character (Character slots) and a separate Table view.
    // Every change between views or scenes uses the petal transition.
    // Put this on an empty object (e.g. "LobbyScreen") and fill the slots.
    public class LobbyScreen : MonoBehaviour
    {
        // Set by the Dungeon Hub's Back button: the Lobby then opens on the table, not the room.
        public static bool OpenTableOnLoad;

        [Header("Views (two full-screen objects inside the Canvas)")]
        [SerializeField] GameObject hubView;
        [SerializeField] GameObject tableView;

        [Header("Caption box (keepsake lines). Character slots are optional: leave them empty for a room without a character")]
        [Tooltip("Big full-body image of the chosen hero")]
        [SerializeField] Image characterImage;
        [Tooltip("A Button on the character: tap to hear a line")]
        [SerializeField] Button characterButton;
        [SerializeField] TMP_Text characterNameText;
        [Tooltip("The speech bubble object (hidden until the hero speaks)")]
        [SerializeField] GameObject speechBubble;
        [SerializeField] TMP_Text dialogueText;
        [Tooltip("Seconds a line stays on screen (0 = stays)")]
        [SerializeField] float lineTime = 6f;
        [Tooltip("How far the hero walks toward the table/door before the transition")]
        [SerializeField] float walkDistance = 260f;
        [SerializeField] float walkTime = 0.35f;

        [Header("Buttons")]
        [SerializeField] Button almanacButton;
        [SerializeField] Button settingsButton;
        [Tooltip("On the Table view: back to the room")]
        [SerializeField] Button tableBackButton;

        [Header("Panels")]
        [SerializeField] HeroArchivePanel almanacPanel;
        [SerializeField] SettingsPanel settingsPanel;
        [SerializeField] MessagePanel messagePanel;

        HubObject[] objects;
        TrinketObject[] trinkets;
        readonly System.Random rng = new System.Random();
        readonly System.Collections.Generic.List<int> secretSteps = new System.Collections.Generic.List<int>();
        bool busy;
        float lineTimer;
        Vector2 characterHome;

        GameManager GM { get { return GameManager.Instance; } }

        void Start()
        {
            GM.Audio.PlayMusic(GM.Config.lobbyMusic != null ? GM.Config.lobbyMusic : GM.Config.titleMusic);

            objects = GetComponentsInViews<HubObject>();
            foreach (var o in objects) o.Clicked = OnObjectClicked;
            trinkets = GetComponentsInViews<TrinketObject>();
            foreach (var t in trinkets) { t.Clicked = OnTrinket; t.Refresh(); }

            if (characterButton != null) characterButton.onClick.AddListener(Talk);
            if (almanacButton != null) almanacButton.onClick.AddListener(() => { UIUtil.Click(); almanacPanel.Show(ShowCharacter); });
            if (settingsButton != null) settingsButton.onClick.AddListener(() => { UIUtil.Click(); settingsPanel.Open(); });
            if (tableBackButton != null) tableBackButton.onClick.AddListener(BackToRoom);
            if (almanacPanel != null) almanacPanel.Hide();
            if (characterImage != null) characterHome = characterImage.rectTransform.anchoredPosition;

            ShowView(OpenTableOnLoad && tableView != null);
            TimeOfDayArt.Announced = Say;
            OpenTableOnLoad = false;
            ShowCharacter();
        }

        void OnDestroy()
        {
            if (TimeOfDayArt.Announced == (System.Action<string>)Say) TimeOfDayArt.Announced = null;
        }

        void Update()
        {
            if (lineTime > 0f && lineTimer > 0f)
            {
                lineTimer -= Time.unscaledDeltaTime;
                if (lineTimer <= 0f) UIUtil.SetActive(speechBubble, false);
            }
        }

        T[] GetComponentsInViews<T>() where T : Component
        {
            var list = new System.Collections.Generic.List<T>();
            if (hubView != null) list.AddRange(hubView.GetComponentsInChildren<T>(true));
            if (tableView != null) list.AddRange(tableView.GetComponentsInChildren<T>(true));
            return list.ToArray();
        }

        void ShowView(bool table)
        {
            UIUtil.SetActive(hubView, !table);
            UIUtil.SetActive(tableView, table);
        }

        // ---------------------------------------------------------------- character

        void ShowCharacter()
        {
            var hero = HeroCatalog.Get(SaveSystem.LobbyHero) ?? HeroCatalog.All[0];
            UIUtil.SetSprite(characterImage, GM.Config.LobbyArt(hero.Id));
            UIUtil.SetText(characterNameText, hero.Name);
            UIUtil.SetActive(speechBubble, false);
        }

        void Talk()
        {
            UIUtil.Click();
            Say(LobbyLines.Random(SaveSystem.LobbyHero, rng));
        }

        void Say(string line)
        {
            UIUtil.SetText(dialogueText, line);
            UIUtil.SetActive(speechBubble, true);
            lineTimer = lineTime;
        }

        // ---------------------------------------------------------------- trinkets + the secret

        void OnTrinket(TrinketObject t)
        {
            if (busy) return;
            var def = UnlockCatalog.Trinket(t.Chapter);
            if (def == null) return;

            var meta = SaveSystem.Meta;
            bool haveAll = true;
            foreach (var d in UnlockCatalog.Trinkets) if (!meta.HasTrinket(d.Chapter)) haveAll = false;
            if (!haveAll || meta.HasHero(UnlockCatalog.SecretHero)) { Say(def.Line); return; }

            // all 4 trinkets owned and Nobody not met yet: track the order they are pressed in
            var order = UnlockCatalog.SecretOrder;
            bool wrong = false;
            if (t.Chapter == order[secretSteps.Count]) secretSteps.Add(t.Chapter);
            else
            {
                wrong = secretSteps.Count > 0;
                secretSteps.Clear();
                if (t.Chapter == order[0]) secretSteps.Add(t.Chapter);
            }

            if (secretSteps.Count == order.Length)
            {
                secretSteps.Clear();
                meta.UnlockHero(UnlockCatalog.SecretHero);
                meta.CheckAchievements();
                SaveSystem.SaveMeta();
                UIUtil.SetActive(speechBubble, false);
                messagePanel.Show("...", UnlockCatalog.SecretReveal + "\n\n<size=80%>Nobody has joined the crew.</size>", null);
                return;
            }
            Say(wrong ? UnlockCatalog.SecretHint : def.Line);
        }

        // ---------------------------------------------------------------- objects

        void OnObjectClicked(HubObject o)
        {
            if (busy) return;
            switch (o.Destination)
            {
                case HubDestination.Almanac:
                    if (almanacPanel != null) almanacPanel.Show(ShowCharacter);
                    break;

                case HubDestination.Table:
                    StartCoroutine(GoToTable(o));
                    break;

                case HubDestination.Dungeon:
                    StartCoroutine(Leave(o, SceneNames.DungeonHub));
                    break;

                case HubDestination.Story:
                    if (!Application.CanStreamedLevelBeLoaded(SceneNames.Story))
                    {
                        messagePanel.Show("Story", "The story is still being written. Coming soon.", null);
                        return;
                    }
                    StartCoroutine(Leave(o, SceneNames.Story));
                    break;

                case HubDestination.Exit:
                    StartCoroutine(Leave(o, SceneNames.Title));
                    break;
            }
        }

        IEnumerator GoToTable(HubObject o)
        {
            Lock(true);
            yield return o.PlayPress();
            yield return Walk(o);
            GM.Transition.Play(() =>
            {
                o.ResetLook();
                ResetCharacter();
                ShowView(true);
                Lock(false);
            });
        }

        void BackToRoom()
        {
            if (busy) return;
            UIUtil.Click();
            Lock(true);
            GM.Transition.Play(() =>
            {
                foreach (var o in objects) o.ResetLook();
                ShowView(false);
                Lock(false);
            });
        }

        IEnumerator Leave(HubObject o, string scene)
        {
            Lock(true);
            yield return o.PlayPress();
            if (hubView != null && hubView.activeSelf) yield return Walk(o);
            GM.GoTo(scene);
        }

        // The hero takes a few steps toward the object that was pressed.
        IEnumerator Walk(HubObject o)
        {
            if (characterImage == null || walkDistance <= 0f) yield break;
            UIUtil.SetActive(speechBubble, false);
            var rt = characterImage.rectTransform;
            float side = Mathf.Sign(o.transform.position.x - rt.position.x);
            if (side == 0f) side = 1f;
            Vector2 from = rt.anchoredPosition;
            Vector2 to = from + new Vector2(side * walkDistance, 0f);
            float t = 0f;
            while (t < walkTime)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / walkTime);
                rt.anchoredPosition = Vector2.Lerp(from, to, k) + new Vector2(0f, Mathf.Abs(Mathf.Sin(k * Mathf.PI * 3f)) * 12f);
                yield return null;
            }
        }

        void ResetCharacter()
        {
            if (characterImage != null) characterImage.rectTransform.anchoredPosition = characterHome;
        }

        void Lock(bool on)
        {
            busy = on;
            foreach (var o in objects) o.SetLocked(on);
        }
    }
}
