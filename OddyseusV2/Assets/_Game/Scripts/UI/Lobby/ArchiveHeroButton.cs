using System;
using Oddyseus.Core;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One hero in the Hero Archive list. Make it a prefab.
    public class ArchiveHeroButton : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image portrait;
        [SerializeField] TMP_Text nameText;
        [Tooltip("Shown on the selected hero")]
        [SerializeField] GameObject selectedMark;

        public void Bind(UnitData hero, bool selected, Action clicked)
        {
            UIUtil.SetSprite(portrait, GameManager.Instance.Config.Portrait(hero.Id));
            UIUtil.SetText(nameText, hero.Name);
            UIUtil.SetActive(selectedMark, selected);
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => { UIUtil.Click(); clicked(); });
        }
    }
}
