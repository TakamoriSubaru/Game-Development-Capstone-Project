using System;
using Oddyseus.Core;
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
            UIUtil.SetText(titleText, ending != null ? ending.Title : (run.Status == RunStatus.Won ? "Home" : "Lost at Sea"));
            string body = ending != null ? ending.Text : "";
            if (run.Status == RunStatus.Lost && !string.IsNullOrEmpty(run.Notice)) body = run.Notice + "\n\n" + body;
            UIUtil.SetText(bodyText, body);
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
