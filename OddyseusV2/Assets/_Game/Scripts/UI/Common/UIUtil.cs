using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    public static class UIUtil
    {
        public static void Click()
        {
            GameManager.Instance.PlayClick();
        }

        // Sets the first TextMeshPro text inside a button.
        public static void SetButtonText(Button b, string text)
        {
            if (b == null) return;
            var t = b.GetComponentInChildren<TMP_Text>(true);
            if (t != null) t.text = text;
        }

        public static void SetText(TMP_Text t, string text)
        {
            if (t != null) t.text = text;
        }

        public static void SetSprite(Image img, Sprite s)
        {
            if (img == null) return;
            img.sprite = s;
            img.enabled = s != null;
        }

        // For a bar: set the Image Type to "Filled" in the Inspector.
        public static void SetFill(Image img, float value)
        {
            if (img != null) img.fillAmount = Mathf.Clamp01(value);
        }

        public static void SetActive(GameObject go, bool on)
        {
            if (go != null && go.activeSelf != on) go.SetActive(on);
        }

        public static void ClearChildren(Transform parent)
        {
            if (parent == null) return;
            for (int i = parent.childCount - 1; i >= 0; i--) Object.Destroy(parent.GetChild(i).gameObject);
        }
    }
}
