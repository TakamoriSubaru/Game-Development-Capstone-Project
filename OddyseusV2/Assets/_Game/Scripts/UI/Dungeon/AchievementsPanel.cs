using System;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Dungeon Hub > Achievements: every Dungeon achievement and its reward (hero, skin or title).
    // Hidden achievements show "???" until done. Rows come from the AchievementRow prefab.
    public class AchievementsPanel : Panel
    {
        [Tooltip("Content object of a Scroll View (with a Vertical Layout Group + Content Size Fitter)")]
        [SerializeField] Transform listParent;
        [SerializeField] AchievementRow rowPrefab;
        [Tooltip("Optional: e.g. 4 / 14")]
        [SerializeField] TMP_Text progressText;
        [SerializeField] Button closeButton;

        Action onClose;
        bool wired;

        public void Show(Action close)
        {
            onClose = close;
            if (!wired)
            {
                wired = true;
                closeButton.onClick.AddListener(() => { UIUtil.Click(); if (onClose != null) onClose(); });
            }
            Rebuild();
            Open();
        }

        void Rebuild()
        {
            var meta = SaveSystem.Meta;
            UIUtil.ClearChildren(listParent);
            int done = 0;
            // finished ones first, then the rest in catalog order
            foreach (bool wantDone in new[] { true, false })
                foreach (var a in AchievementCatalog.All)
                {
                    bool isDone = meta.HasAchievement(a.Id);
                    if (isDone != wantDone) continue;
                    if (isDone) done++;
                    var row = Instantiate(rowPrefab, listParent);
                    string title = a.Reward.Id;
                    row.Bind(a, isDone, meta.Title == title, () =>
                    {
                        meta.Title = title;
                        SaveSystem.SaveMeta();
                        Rebuild();
                    });
                }
            UIUtil.SetText(progressText, done + " / " + AchievementCatalog.All.Count);
        }
    }
}
