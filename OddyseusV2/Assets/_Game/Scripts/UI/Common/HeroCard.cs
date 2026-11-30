using System;
using Oddyseus.Core;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One hero in a list (battle prep, crew screen). Make it a prefab.
    public class HeroCard : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image portrait;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text roleText;
        [SerializeField] TMP_Text hpText;
        [Tooltip("Image with Image Type = Filled")]
        [SerializeField] Image hpFill;
        [SerializeField] TMP_Text staminaText;
        [Tooltip("Shown when the card is selected (e.g. a gold border)")]
        [SerializeField] GameObject selectedMark;
        [Tooltip("Shown when the hero is dead or cannot be picked")]
        [SerializeField] GameObject disabledMark;

        Action onClick;

        void Awake()
        {
            if (button != null) button.onClick.AddListener(() => { if (onClick != null) { UIUtil.Click(); onClick(); } });
        }

        public void Bind(Run run, int heroIndex, bool selected, bool usable, Action clicked)
        {
            var h = run.Heroes[heroIndex];
            var d = run.HeroData(heroIndex);
            onClick = clicked;
            UIUtil.SetSprite(portrait, GameManager.Instance.Config.Portrait(d.Id));
            UIUtil.SetText(nameText, d.Name);
            UIUtil.SetText(roleText, UnitData.RoleLabel(d.Role));
            UIUtil.SetText(hpText, h.Alive ? h.Hp + "/" + d.MaxHp : "Fallen");
            UIUtil.SetFill(hpFill, h.Alive ? (float)h.Hp / d.MaxHp : 0f);
            UIUtil.SetText(staminaText, h.Alive ? "Stamina " + h.Stamina + "/" + Balance.MaxStamina : "");
            UIUtil.SetActive(selectedMark, selected);
            UIUtil.SetActive(disabledMark, !usable);
            if (button != null) button.interactable = clicked != null;
        }
    }
}
