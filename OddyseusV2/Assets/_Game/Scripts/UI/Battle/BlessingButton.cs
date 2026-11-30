using System;
using Oddyseus.Core;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One Blessing in the battle's Blessing list. Make it a prefab.
    public class BlessingButton : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image icon;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text descriptionText;

        public void Bind(BlessingDef b, Action clicked)
        {
            UIUtil.SetSprite(icon, GameManager.Instance.Config.ItemIcon(b.Id));
            UIUtil.SetText(nameText, b.God);
            UIUtil.SetText(descriptionText, b.Description + "\nAfterwards: Stamina drops to 0.");
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => { UIUtil.Click(); clicked(); });
        }
    }
}
