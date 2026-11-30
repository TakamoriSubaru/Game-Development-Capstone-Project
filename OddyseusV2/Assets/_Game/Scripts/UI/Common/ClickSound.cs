using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Add to any Button to play the click sound from GameConfig.
    [RequireComponent(typeof(Button))]
    public class ClickSound : MonoBehaviour
    {
        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(UIUtil.Click);
        }
    }
}
