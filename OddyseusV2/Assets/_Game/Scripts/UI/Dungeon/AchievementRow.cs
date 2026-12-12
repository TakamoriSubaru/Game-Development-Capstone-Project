using System;
using Oddyseus.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One row in the Achievements list. Make it a prefab.
    public class AchievementRow : MonoBehaviour
    {
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text goalText;
        [SerializeField] TMP_Text rewardText;
        [Tooltip("Shown when the achievement is done (a tick, a laurel...)")]
        [SerializeField] GameObject doneMark;
        [Tooltip("Optional: a dark cover shown while it is not done")]
        [SerializeField] GameObject lockedCover;
        [Tooltip("Optional: 'Use title' button, shown on done achievements that give a title")]
        [SerializeField] Button useTitleButton;

        public void Bind(AchievementDef a, bool done, bool titleInUse, Action useTitle)
        {
            bool secret = a.Hidden && !done;
            UIUtil.SetText(nameText, secret ? "???" : a.Name);
            UIUtil.SetText(goalText, secret ? (string.IsNullOrEmpty(a.Tease) ? "???" : "<i>" + a.Tease + "</i>") : a.Goal);
            UIUtil.SetText(rewardText, secret ? "Reward: ???" : "Reward: " + a.Reward.Label);
            UIUtil.SetActive(doneMark, done);
            UIUtil.SetActive(lockedCover, !done);
            if (useTitleButton == null) return;
            bool canUse = done && a.Reward.Kind == RewardKind.Title;
            useTitleButton.gameObject.SetActive(canUse);
            useTitleButton.onClick.RemoveAllListeners();
            if (!canUse) return;
            useTitleButton.interactable = !titleInUse;
            UIUtil.SetButtonText(useTitleButton, titleInUse ? "In use" : "Use title");
            useTitleButton.onClick.AddListener(() => { UIUtil.Click(); useTitle(); });
        }
    }
}
