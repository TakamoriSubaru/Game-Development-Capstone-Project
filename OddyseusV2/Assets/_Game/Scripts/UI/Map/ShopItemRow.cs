using System;
using Oddyseus.Core;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One row in the Shop. Make it a prefab.
    public class ShopItemRow : MonoBehaviour
    {
        [SerializeField] Image icon;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text descriptionText;
        [SerializeField] TMP_Text priceText;
        [SerializeField] Button buyButton;
        [Tooltip("Shown when the item is sold")]
        [SerializeField] GameObject soldMark;

        public void Bind(ShopItem item, int gold, Action onBuy)
        {
            var cfg = GameManager.Instance.Config;
            UIUtil.SetSprite(icon, item.Kind == ShopKind.Food ? cfg.ItemIcon("food") : cfg.ItemIcon(item.RefId));
            UIUtil.SetText(nameText, item.Name);
            UIUtil.SetText(descriptionText, item.Description);
            UIUtil.SetText(priceText, item.Sold ? "Sold" : item.Price + " Gold");
            UIUtil.SetActive(soldMark, item.Sold);
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(() => onBuy());
            buyButton.interactable = !item.Sold && gold >= item.Price;
        }
    }
}
