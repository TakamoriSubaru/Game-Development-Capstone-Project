using System.Collections;
using Oddyseus.Game;
using UnityEngine;

namespace Oddyseus.UI
{
    // The Lobby scene (Limbus Company style): one room with 4 objects.
    //   Character -> Character Room (inside this same scene)
    //   Window    -> Story scene
    //   Map       -> Dungeon (Map scene)
    //   Door      -> Exit
    // Finds every HubObject in the scene by itself. Put this on an empty object (e.g. "LobbyScreen").
    public class LobbyScreen : MonoBehaviour
    {
        [Tooltip("A full-screen black Image with a CanvasGroup, last in the Canvas. Used for fade in / out")]
        [SerializeField] CanvasGroup fade;
        [SerializeField] float fadeTime = 0.4f;
        [SerializeField] CharacterRoom characterRoom;
        [SerializeField] MessagePanel messagePanel;

        HubObject[] objects;
        bool busy;

        void Start()
        {
            var gm = GameManager.Instance;
            gm.Audio.PlayMusic(gm.Config.lobbyMusic != null ? gm.Config.lobbyMusic : gm.Config.titleMusic);

            objects = FindObjectsByType<HubObject>(FindObjectsSortMode.None);
            foreach (var o in objects) o.Clicked = OnClicked;
            if (characterRoom != null) characterRoom.Hide();

            if (fade != null)
            {
                fade.alpha = 1f;
                StartCoroutine(Fade(1f, 0f));
            }
        }

        void OnClicked(HubObject o)
        {
            if (busy) return;
            UIUtil.Click();
            switch (o.Destination)
            {
                case HubDestination.Lobby:
                    StartCoroutine(OpenCharacterRoom(o));
                    break;

                case HubDestination.Dungeon:
                    if (SaveSystem.HasSave)
                    {
                        SetLocked(true);
                        messagePanel.Show("Dungeon", "A voyage is still underway.",
                            new[] { "Continue", "New voyage", "Cancel" },
                            new System.Action[]
                            {
                                () => Go(o, () => { var gm = GameManager.Instance; if (!gm.ContinueRun()) gm.NewRun(); gm.LoadScene(SceneNames.Map); }),
                                () => messagePanel.Show("Start a new voyage?", "The current voyage will be lost.",
                                          new[] { "Start new", "Cancel" },
                                          new System.Action[] { () => Go(o, NewRun), () => SetLocked(false) }),
                                () => SetLocked(false)
                            });
                        return;
                    }
                    Go(o, NewRun);
                    break;

                case HubDestination.Story:
                    if (!Application.CanStreamedLevelBeLoaded(SceneNames.Story))
                    {
                        messagePanel.Show("Story", "The story is still being written. Coming soon.", null);
                        return;
                    }
                    Go(o, () => GameManager.Instance.LoadScene(SceneNames.Story));
                    break;

                case HubDestination.Exit:
                    Go(o, () =>
                    {
                        // A browser cannot be closed by the game: go back to the Title instead.
                        if (Application.platform == RuntimePlatform.WebGLPlayer || Application.isEditor)
                            GameManager.Instance.LoadScene(SceneNames.Title);
                        else Application.Quit();
                    });
                    break;
            }
        }

        static void NewRun()
        {
            GameManager.Instance.NewRun();
            GameManager.Instance.LoadScene(SceneNames.Map);
        }

        void Go(HubObject o, System.Action then)
        {
            StartCoroutine(GoRoutine(o, then));
        }

        IEnumerator GoRoutine(HubObject o, System.Action then)
        {
            busy = true;
            SetLocked(true);
            yield return o.PlayPress();
            if (fade != null) yield return Fade(0f, 1f);
            then();
        }

        // Character: fade to the character room inside this scene, and back again.
        IEnumerator OpenCharacterRoom(HubObject o)
        {
            busy = true;
            SetLocked(true);
            yield return o.PlayPress();
            if (fade != null) yield return Fade(0f, 1f);
            o.ResetLook();
            characterRoom.Show(() => StartCoroutine(CloseCharacterRoom()));
            if (fade != null) yield return Fade(1f, 0f);
        }

        IEnumerator CloseCharacterRoom()
        {
            if (fade != null) yield return Fade(0f, 1f);
            characterRoom.Hide();
            if (fade != null) yield return Fade(1f, 0f);
            SetLocked(false);
            busy = false;
        }

        void SetLocked(bool on)
        {
            foreach (var o in objects) o.SetLocked(on);
        }

        IEnumerator Fade(float from, float to)
        {
            fade.blocksRaycasts = true;
            fade.transform.SetAsLastSibling();
            float t = 0f;
            while (t < fadeTime)
            {
                t += Time.unscaledDeltaTime;
                fade.alpha = Mathf.Lerp(from, to, t / fadeTime);
                yield return null;
            }
            fade.alpha = to;
            fade.blocksRaycasts = to > 0.5f;
        }
    }
}
