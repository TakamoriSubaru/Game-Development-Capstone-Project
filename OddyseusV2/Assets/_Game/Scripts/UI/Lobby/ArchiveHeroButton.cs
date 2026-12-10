using System;
using Oddyseus.Core;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One hero in the Almanac list. Make it a prefab. Locked heroes show as a dark silhouette named "???".
    public class ArchiveHeroButton : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image portrait;
        [SerializeField] TMP_Text nameText;
        [Tooltip("Shown on the selected hero")]
        [SerializeField] GameObject selectedMark;

        public void Bind(UnitData hero, bool selected, bool locked, Action clicked)
        {
            UIUtil.SetSprite(portrait, GameManager.Instance.Config.Portrait(hero.Id));
            if (portrait != null) portrait.color = locked ? Color.black : Color.white;
            UIUtil.SetText(nameText, locked ? "???" : hero.Name);
            UIUtil.SetActive(selectedMark, selected);
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => { UIUtil.Click(); clicked(); });
        }
    }
}
