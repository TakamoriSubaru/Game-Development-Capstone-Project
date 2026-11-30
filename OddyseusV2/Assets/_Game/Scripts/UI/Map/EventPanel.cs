using System;
using Oddyseus.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Event and Resource islands: a story text and up to 3 choices.
    public class EventPanel : Panel
    {
        [SerializeField] TMP_Text titleText;
        [SerializeField] TMP_Text bodyText;
        [Tooltip("Up to 3 buttons. Unused ones are hidden.")]
        [SerializeField] Button[] choiceButtons;

        Action<int> onChoice;
        bool wired;

        public void Show(EventDef ev, Action<int> chosen)
        {
            if (!wired)
            {
                wired = true;
                for (int i = 0; i < choiceButtons.Length; i++)
                {
                    int k = i;
                    choiceButtons[i].onClick.AddListener(() => Pick(k));
                }
            }
            onChoice = chosen;
            UIUtil.SetText(titleText, ev.Title);
            UIUtil.SetText(bodyText, ev.Body);
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                bool used = i < ev.Choices.Count;
                choiceButtons[i].gameObject.SetActive(used);
                if (used) UIUtil.SetButtonText(choiceButtons[i], ev.Choices[i].Text);
            }
            Open();
        }

        void Pick(int i)
        {
            UIUtil.Click();
            Hide();
            if (onChoice != null) onChoice(i);
        }
    }
}
