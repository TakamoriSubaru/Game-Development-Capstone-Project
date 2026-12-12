using Oddyseus.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Title scene: logo and a Start button, then the Lobby. Settings live in the Lobby.
    // Put this on an empty object (e.g. "TitleScreen") and drag the buttons in.
    public class TitleScreen : MonoBehaviour
    {
        [Tooltip("A big (even full-screen, transparent) button: clicking anywhere goes to the Lobby")]
        [SerializeField] Button startButton;
        [Tooltip("Optional (leave empty for a Start-only title). Hidden in the Web build, where Quit does nothing")]
        [SerializeField] Button quitButton;

        void Start()
        {
            var gm = GameManager.Instance;
            gm.Audio.PlayMusic(gm.Config.titleMusic);

            startButton.onClick.AddListener(() => { UIUtil.Click(); gm.GoTo(SceneNames.Lobby); });
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(Application.Quit);
                quitButton.gameObject.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
            }
        }
    }
}
