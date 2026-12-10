using System;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Dungeon Hub > Armory: every relic and every god's blessing.
    // Found ones show their picture and a vague description (the player learns the rest by using them).
    // Not found yet = black silhouette and "???". Grid squares come from the CodexEntry prefab.
    public class ArmoryPanel : Panel
    {
        [Header("Tabs")]
        [SerializeField] Button relicsTab;
        [SerializeField] Button blessingsTab;
        [Tooltip("Optional: shown on the active tab (one mark per tab, same order: relics, blessings)")]
        [SerializeField] GameObject[] tabMarks;

        [Header("Grid")]
        [Tooltip("Content object with a Grid Layout Group (inside a Scroll View)")]
        [SerializeField] Transform gridParent;
        [SerializeField] CodexEntry entryPrefab;
        [Tooltip("Optional: e.g. Found 3 / 28")]
        [SerializeField] TMP_Text countText;

        [Header("Detail (right side)")]
        [SerializeField] Image detailIcon;
        [SerializeField] TMP_Text detailName;
        [SerializeField] TMP_Text detailText;

        [SerializeField] Button closeButton;

        Action onClose;
        bool wired;
        bool blessings;
        string selected = "";

        public void Show(Action close)
        {
            onClose = close;
            if (!wired)
            {
                wired = true;
                closeButton.onClick.AddListener(() => { UIUtil.Click(); if (onClose != null) onClose(); });
                relicsTab.onClick.AddListener(() => { UIUtil.Click(); SetTab(false); });
                blessingsTab.onClick.AddListener(() => { UIUtil.Click(); SetTab(true); });
            }
            SetTab(false);
            Open();
        }

        void SetTab(bool showBlessings)
        {
            blessings = showBlessings;
            selected = "";
            if (tabMarks != null)
                for (int i = 0; i < tabMarks.Length; i++) UIUtil.SetActive(tabMarks[i], (i == 1) == blessings);
            Rebuild();
        }

        void Rebuild()
        {
            var meta = SaveSystem.Meta;
            var cfg = GameManager.Instance.Config;
            UIUtil.ClearChildren(gridParent);
            int found = 0, total = 0;

            if (!blessings)
            {
                foreach (var e in ItemCatalog.Equipment)
                {
                    total++;
                    bool seen = meta.SeenItems.Contains(e.Id);
                    if (seen) found++;
                    string id = e.Id;
                    Instantiate(entryPrefab, gridParent).Bind(cfg.ItemIcon(id), e.Name, seen, id == selected, () => Select(id));
                }
            }
            else
            {
                foreach (var b in ItemCatalog.Blessings)
                {
                    total++;
                    bool seen = meta.SeenBlessings.Contains(b.Id);
                    if (seen) found++;
                    string id = b.Id;
                    Instantiate(entryPrefab, gridParent).Bind(cfg.ItemIcon(id), b.God, seen, id == selected, () => Select(id));
                }
            }
            UIUtil.SetText(countText, "Found " + found + " / " + total);
            ShowDetail();
        }

        void Select(string id)
        {
            selected = id;
            Rebuild();
        }

        void ShowDetail()
        {
            var meta = SaveSystem.Meta;
            var cfg = GameManager.Instance.Config;
            if (selected.Length == 0)
            {
                UIUtil.SetSprite(detailIcon, null);
                UIUtil.SetText(detailName, blessings ? "Blessings" : "Relics");
                UIUtil.SetText(detailText, blessings ? "Gifts of the gods. Each can be used once." : "Treasures found on the voyage.");
                return;
            }

            string name, text;
            bool seen;
            if (!blessings)
            {
                var e = ItemCatalog.GetEquipment(selected);
                seen = meta.SeenItems.Contains(selected);
                name = e.Name;
                text = e.Description + "\n\n<i>" + (e.PackId > 0 ? "Taken from a ruler of the sea." : "Sold by wandering merchants.") + "</i>";
            }
            else
            {
                var b = ItemCatalog.GetBlessing(selected);
                seen = meta.SeenBlessings.Contains(selected);
                name = b.God;
                text = b.Description;
            }
            UIUtil.SetSprite(detailIcon, cfg.ItemIcon(selected));
            if (detailIcon != null) detailIcon.color = seen ? Color.white : Color.black;
            UIUtil.SetText(detailName, seen ? name : "???");
            UIUtil.SetText(detailText, seen ? text : "Not yet found.");
        }
    }
}
