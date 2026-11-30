using System;
using Oddyseus.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One of the 4 skill buttons in battle.
    public class SkillButton : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text descriptionText;
        [Tooltip("Shown while this skill is picked and waiting for a target")]
        [SerializeField] GameObject selectedMark;

        Action onClick;

        void Awake()
        {
            button.onClick.AddListener(() => { if (onClick != null) { UIUtil.Click(); onClick(); } });
        }

        public void Bind(Skill skill, Action clicked)
        {
            gameObject.SetActive(skill != null);
            onClick = clicked;
            if (skill == null) return;
            UIUtil.SetText(nameText, skill.Name);
            UIUtil.SetText(descriptionText, skill.Description);
            SetSelected(false);
        }

        public void SetSelected(bool on) { UIUtil.SetActive(selectedMark, on); }

        public void SetInteractable(bool on) { button.interactable = on; }
    }
}
