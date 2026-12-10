using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One square in the Armory / Maps grids (a relic, a blessing, a map, an enemy, a boss).
    // Not discovered yet = the picture turns into a black silhouette and the name is "???".
    // Make it a prefab: a Button with an Icon image and a Name text.
    public class CodexEntry : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image icon;
        [SerializeField] TMP_Text nameText;
        [Tooltip("Optional: shown on the selected entry")]
        [SerializeField] GameObject selectedMark;

        public void Bind(Sprite sprite, string name, bool discovered, bool selected, Action clicked)
        {
            UIUtil.SetSprite(icon, sprite);
            if (icon != null) icon.color = discovered ? Color.white : Color.black;
            UIUtil.SetText(nameText, discovered ? name : "???");
            UIUtil.SetActive(selectedMark, selected);
            if (button == null) return;
            button.onClick.RemoveAllListeners();
            button.interactable = clicked != null;
            if (clicked != null) button.onClick.AddListener(() => { UIUtil.Click(); clicked(); });
        }
    }
}
