using System;
using Oddyseus.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One skill in the Crew panel. Click to equip or unequip.
    public class SkillRow : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text descriptionText;
        [Tooltip("Shown when the skill is equipped")]
        [SerializeField] GameObject equippedMark;

        public void Bind(Skill skill, bool equipped, Action onClick)
        {
            UIUtil.SetText(nameText, skill.Name);
            UIUtil.SetText(descriptionText, skill.Description);
            UIUtil.SetActive(equippedMark, equipped);
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => { UIUtil.Click(); onClick(); });
        }
    }
}
