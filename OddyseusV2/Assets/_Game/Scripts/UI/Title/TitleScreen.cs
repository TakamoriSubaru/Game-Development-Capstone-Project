using Oddyseus.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Title scene: logo and "Tap to start", then the Hub.
    // Put this on an empty object (e.g. "TitleScreen") and drag the buttons in.
    public class TitleScreen : MonoBehaviour
    {
        [Tooltip("A big (even full-screen, transparent) button: clicking anywhere goes to the Hub")]
        [SerializeField] Button startButton;
        [Tooltip("Optional. Hidden in the Web build, where Quit does nothing")]
        [SerializeField] Button quitButton;

        void Start()
        {
            var gm = GameManager.Instance;
            gm.Audio.PlayMusic(gm.Config.titleMusic);

            startButton.onClick.AddListener(() => { UIUtil.Click(); gm.LoadScene(SceneNames.Hub); });
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(Application.Quit);
                quitButton.gameObject.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
            }
        }
    }
}
