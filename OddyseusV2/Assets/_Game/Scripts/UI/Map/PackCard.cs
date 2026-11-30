using System;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One Pack choice on the Pack select panel.
    public class PackCard : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image art;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text bossText;
        [SerializeField] TMP_Text descriptionText;

        Action onClick;

        void Awake()
        {
            button.onClick.AddListener(() => { if (onClick != null) { UIUtil.Click(); onClick(); } });
        }

        public void Bind(PackDef pack, Action clicked)
        {
            gameObject.SetActive(pack != null);
            if (pack == null) return;
            onClick = clicked;
            UIUtil.SetSprite(art, GameManager.Instance.Config.PackArt(pack.Id));
            UIUtil.SetText(nameText, pack.Name);
            UIUtil.SetText(bossText, "Boss: " + pack.Boss + " (" + pack.Theme + ")");
            UIUtil.SetText(descriptionText, pack.Description + (pack.GodRealmChance >= 0.5f ? "\nA god watches over this place." : ""));
        }
    }
}
