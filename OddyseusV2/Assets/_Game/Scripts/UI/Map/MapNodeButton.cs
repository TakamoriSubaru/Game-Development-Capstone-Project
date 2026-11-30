using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    public enum NodeState { Locked, Reachable, Current, Visited }

    // One island on the map. Make it a prefab (a Button with an Image).
    public class MapNodeButton : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image icon;
        [Tooltip("Optional small text under the icon")]
        [SerializeField] TMP_Text label;
        [Tooltip("Shown on the island the crew stands on")]
        [SerializeField] GameObject currentMark;
        [Tooltip("Shown on islands you can sail to next")]
        [SerializeField] GameObject reachableMark;

        Action onClick;
        NodeState state;

        void Awake()
        {
            button.onClick.AddListener(() => { if (onClick != null && state == NodeState.Reachable) onClick(); });
        }

        public void Setup(Sprite sprite, string text, NodeState s, Action clicked)
        {
            state = s;
            onClick = clicked;
            UIUtil.SetSprite(icon, sprite);
            UIUtil.SetText(label, text);
            UIUtil.SetActive(currentMark, s == NodeState.Current);
            UIUtil.SetActive(reachableMark, s == NodeState.Reachable);
            button.interactable = s == NodeState.Reachable;
            if (icon != null)
            {
                var c = icon.color;
                c.a = s == NodeState.Locked ? 0.55f : (s == NodeState.Visited ? 0.4f : 1f);
                icon.color = c;
            }
            transform.localScale = Vector3.one;
        }

        // Reachable islands pulse a little so the player sees where to click.
        void Update()
        {
            if (state != NodeState.Reachable) return;
            float s = 1f + 0.06f * Mathf.Sin(Time.unscaledTime * 4f);
            transform.localScale = new Vector3(s, s, 1f);
        }
    }
}
