using System;
using System.Collections.Generic;
using Oddyseus.Core;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Dungeon Hub > Maps: the maps of each floor. Click a map to see its enemies, its boss and its relic.
    // Not met / not found yet = black silhouette and "???". Squares come from the CodexEntry prefab.
    public class MapsPanel : Panel
    {
        [Header("Floors")]
        [Tooltip("One button per floor, in order (Floor 1 to Floor 4)")]
        [SerializeField] Button[] floorTabs;
        [Tooltip("Optional: shown on the active floor tab (same order as the tabs)")]
        [SerializeField] GameObject[] tabMarks;
        [SerializeField] TMP_Text floorNameText;

        [Header("Map list")]
        [SerializeField] Transform mapListParent;
        [SerializeField] CodexEntry mapEntryPrefab;

        [Header("Selected map")]
        [SerializeField] Image mapArt;
        [SerializeField] TMP_Text mapNameText;
        [SerializeField] TMP_Text mapInfoText;
        [Tooltip("Where the enemy squares go (a Horizontal or Grid Layout Group)")]
        [SerializeField] Transform enemiesParent;
        [Tooltip("Where the boss square goes")]
        [SerializeField] Transform bossParent;
        [Tooltip("Where the relic square goes")]
        [SerializeField] Transform relicParent;
        [Tooltip("Optional: a smaller square prefab for enemies / boss / relic (empty = Map Entry Prefab)")]
        [SerializeField] CodexEntry smallEntryPrefab;
        [Tooltip("Optional: a line about the enemy, boss or relic you clicked")]
        [SerializeField] TMP_Text entryInfoText;

        [SerializeField] Button closeButton;

        Action onClose;
        bool wired;
        int floor = 1;
        int packId;

        public void Show(Action close)
        {
            onClose = close;
            if (!wired)
            {
                wired = true;
                closeButton.onClick.AddListener(() => { UIUtil.Click(); if (onClose != null) onClose(); });
                for (int i = 0; i < floorTabs.Length; i++)
                {
                    int f = i + 1;
                    floorTabs[i].onClick.AddListener(() => { UIUtil.Click(); SetFloor(f); });
                }
            }
            var run = SaveSystem.HasSave ? GameManager.Instance.Run : null;
            SetFloor(run != null ? Mathf.Clamp(run.Floor, 1, 4) : 1);
            Open();
        }

        void SetFloor(int f)
        {
            floor = f;
            var packs = PackCatalog.ForFloor(floor);
            packId = packs.Count > 0 ? packs[0].Id : 0;
            if (tabMarks != null)
                for (int i = 0; i < tabMarks.Length; i++) UIUtil.SetActive(tabMarks[i], i + 1 == floor);
            UIUtil.SetText(floorNameText, "Floor " + floor + "\n<size=70%>" + PackCatalog.FloorName(floor) + "</size>");
            Rebuild();
        }

        void Rebuild()
        {
            var meta = SaveSystem.Meta;
            var cfg = GameManager.Instance.Config;

            UIUtil.ClearChildren(mapListParent);
            foreach (var p in PackCatalog.ForFloor(floor))
            {
                int id = p.Id;
                Instantiate(mapEntryPrefab, mapListParent)
                    .Bind(cfg.PackArt(id), p.Name, meta.SeenPacks.Contains(id), id == packId, () => { packId = id; Rebuild(); });
            }
            ShowMap();
        }

        void ShowMap()
        {
            var meta = SaveSystem.Meta;
            var cfg = GameManager.Instance.Config;
            var pack = PackCatalog.Get(packId);
            UIUtil.ClearChildren(enemiesParent);
            UIUtil.ClearChildren(bossParent);
            UIUtil.ClearChildren(relicParent);
            UIUtil.SetText(entryInfoText, "");
            if (pack == null) return;

            bool seen = meta.SeenPacks.Contains(pack.Id);
            UIUtil.SetSprite(mapArt, cfg.PackArt(pack.Id));
            if (mapArt != null) mapArt.color = seen ? Color.white : Color.black;
            UIUtil.SetText(mapNameText, seen ? pack.Name : "???");
            UIUtil.SetText(mapInfoText, seen
                ? pack.Description + "\n<i>" + PackCatalog.EnvName(pack.Env) + (meta.BeatenPacks.Contains(pack.Id) ? " · Conquered" : "") + "</i>"
                : "Uncharted waters.");

            var small = smallEntryPrefab != null ? smallEntryPrefab : mapEntryPrefab;

            // enemies that live in this map's environment
            foreach (var e in EnemyCatalog.ForEnv(pack.Env))
            {
                bool met = meta.SeenEnemies.Contains(e.Id);
                var d = e;
                Instantiate(small, enemiesParent).Bind(cfg.Portrait(e.Id), e.Name, met, false,
                    () => UIUtil.SetText(entryInfoText, met ? d.Name + ": " + (string.IsNullOrEmpty(d.Bio) ? d.Title : d.Bio) : "Not yet met."));
            }

            // the boss
            string bossId = "boss_" + pack.Id;
            bool bossMet = meta.SeenEnemies.Contains(bossId);
            Instantiate(small, bossParent).Bind(cfg.Portrait(bossId), pack.Boss, bossMet, false,
                () => UIUtil.SetText(entryInfoText, bossMet ? pack.Boss + ": rules " + pack.Name + "." : "Something waits at the end of this map."));

            // the relic its boss drops
            var relic = ItemCatalog.ForPack(pack.Id);
            if (relic != null)
            {
                bool found = meta.SeenItems.Contains(relic.Id);
                Instantiate(small, relicParent).Bind(cfg.ItemIcon(relic.Id), relic.Name, found, false,
                    () => UIUtil.SetText(entryInfoText, found ? relic.Name + ": " + relic.Description : "Its keeper still holds it."));
            }
        }
    }
}
