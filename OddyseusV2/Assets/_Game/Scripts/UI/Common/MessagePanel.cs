using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // A pop-up with a title, a text and up to 3 buttons. Used for results, Rest Stop choice, confirmations.
    // Put this script on the panel object. The panel starts hidden (the script hides it in Awake).
    public class MessagePanel : MonoBehaviour
    {
        [SerializeField] TMP_Text titleText;
        [SerializeField] TMP_Text bodyText;
        [Tooltip("Up to 3 buttons. Unused ones are hidden.")]
        [SerializeField] Button[] buttons;

        Action[] actions;
        bool wired;

        void Awake()
        {
            Wire();
            if (actions == null) gameObject.SetActive(false);
        }

        void Wire()
        {
            if (wired) return;
            wired = true;
            for (int i = 0; i < buttons.Length; i++)
            {
                int k = i;
                buttons[i].onClick.AddListener(() => Pressed(k));
            }
        }

        public void Show(string title, string body, string[] options, Action[] callbacks)
        {
            Wire();
            actions = callbacks;
            if (titleText != null) titleText.text = title;
            if (bodyText != null) bodyText.text = body;
            for (int i = 0; i < buttons.Length; i++)
            {
                bool used = options != null && i < options.Length;
                buttons[i].gameObject.SetActive(used);
                if (used) UIUtil.SetButtonText(buttons[i], options[i]);
            }
            gameObject.SetActive(true);
            transform.SetAsLastSibling();   // draw on top of everything else
        }

        // One "Continue" button.
        public void Show(string title, string body, Action onContinue)
        {
            Show(title, body, new[] { "Continue" }, new[] { onContinue });
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        void Pressed(int i)
        {
            UIUtil.Click();
            var cb = actions != null && i < actions.Length ? actions[i] : null;
            Hide();
            if (cb != null) cb();
        }
    }
}
