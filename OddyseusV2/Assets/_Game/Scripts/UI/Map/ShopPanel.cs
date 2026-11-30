using System;
using Oddyseus.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Shop at a Rest Stop. Rows are created from the ShopItemRow prefab inside "listParent"
    // (give listParent a Vertical Layout Group so the rows stack).
    public class ShopPanel : Panel
    {
        [SerializeField] TMP_Text goldText;
        [SerializeField] TMP_Text infoText;
        [SerializeField] Transform listParent;
        [SerializeField] ShopItemRow rowPrefab;
        [SerializeField] Button leaveButton;

        Run run;
        Action onChanged;
        Action onLeave;

        void Awake()
        {
            leaveButton.onClick.AddListener(() => { UIUtil.Click(); Hide(); if (onLeave != null) onLeave(); });
        }

        public void Show(Run r, Action changed, Action leave)
        {
            run = r;
            onChanged = changed;
            onLeave = leave;
            UIUtil.SetText(infoText, "Buy what you need. Leaving the Shop ends this Rest Stop.");
            Rebuild();
            Open();
        }

        void Rebuild()
        {
            UIUtil.SetText(goldText, "Gold " + run.Gold);
            UIUtil.ClearChildren(listParent);
            foreach (var item in run.ShopStock())
            {
                var row = Instantiate(rowPrefab, listParent);
                int slot = item.Slot;
                row.Bind(item, run.Gold, () => Buy(slot));
            }
        }

        void Buy(int slot)
        {
            UIUtil.Click();
            string msg;
            run.Buy(slot, out msg);
            UIUtil.SetText(infoText, msg);
            Rebuild();
            if (onChanged != null) onChanged();
        }
    }
}
