using System;
using Oddyseus.Core;
using Oddyseus.Data;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Shown when the run is won (ending) or lost.
    public class RunEndPanel : Panel
    {
        [SerializeField] TMP_Text titleText;
        [SerializeField] TMP_Text bodyText;
        [SerializeField] TMP_Text statsText;
        [Tooltip("What happened to each hero (one line each)")]
        [SerializeField] TMP_Text epilogueText;
        [Tooltip("Optional: shown only the first time this ending is reached (e.g. a NEW! badge)")]
        [SerializeField] GameObject newEndingMark;
        [Tooltip("Optional: how many endings have been found")]
        [SerializeField] TMP_Text endingsFoundText;
        [SerializeField] Button menuButton;

        Action onMenu;

        void Awake()
        {
            menuButton.onClick.AddListener(() => { UIUtil.Click(); if (onMenu != null) onMenu(); });
        }

        public void Show(Run run, Action menu)
        {
            onMenu = menu;
            var ending = run.Ending;
            bool won = run.Status == RunStatus.Won;
            UIUtil.SetText(titleText, ending != null ? ending.Title : (won ? "Home" : "Lost at Sea"));

            string body = ending != null ? ending.Text : "";
            if (!won && !string.IsNullOrEmpty(run.Notice)) body = run.Notice + "\n\n" + body;
            UIUtil.SetText(bodyText, body);
            UIUtil.SetText(epilogueText, EndingCatalog.Epilogue(run));

            // The ending is saved as "found" when the player leaves this screen (GameManager.EndRun).
            bool isNew = won && ending != null && !SaveSystem.HasEnding(ending.Id);
            UIUtil.SetActive(newEndingMark, isNew);
            int found = SaveSystem.EndingsFound + (isNew ? 1 : 0);
            UIUtil.SetText(endingsFoundText, "Endings found: " + found + "/" + EndingCatalog.Collectable.Count);

            UIUtil.SetText(statsText,
                "Floor reached: " + run.Floor + "\n" +
                "Battles won: " + run.BattlesWon + "\n" +
                "Heroes alive: " + run.AliveHeroCount + "/" + run.Heroes.Count + "\n" +
                "Men left: " + run.Men + "/" + run.StartMen + "\n" +
                "Days at sea: " + run.TimeAtSea);
            Open();
        }
    }
}
