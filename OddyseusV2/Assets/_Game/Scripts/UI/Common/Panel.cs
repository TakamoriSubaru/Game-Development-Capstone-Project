using UnityEngine;

namespace Oddyseus.UI
{
    // Base for full-screen panels. The screen controller hides them at Start and shows them when needed.
    public class Panel : MonoBehaviour
    {
        public bool IsOpen { get { return gameObject.activeSelf; } }

        public void Open()
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
