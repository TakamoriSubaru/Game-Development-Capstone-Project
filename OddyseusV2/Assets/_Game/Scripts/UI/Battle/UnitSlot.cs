using System;
using System.Collections;
using Oddyseus.Core;
using Oddyseus.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One hero or enemy on the battle screen. Place 4 for heroes and 5 for enemies in the scene.
    // Slots without a unit hide themselves.
    public class UnitSlot : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image portrait;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text hpText;
        [Tooltip("Image with Image Type = Filled")]
        [SerializeField] Image hpFill;
        [SerializeField] TMP_Text statusText;
        [Tooltip("Text that pops up for damage / heal numbers")]
        [SerializeField] TMP_Text popupText;
        [Tooltip("Shown while this unit is taking its turn")]
        [SerializeField] GameObject turnMark;
        [Tooltip("Shown when this unit can be clicked as a target")]
        [SerializeField] GameObject targetMark;
        [Tooltip("Optional. Shown on an enemy that has cornered a sailor (Standoff): kill it before the round ends")]
        [SerializeField] GameObject standoffMark;
        [Tooltip("Optional. Fades the slot when the unit has fallen")]
        [SerializeField] CanvasGroup canvasGroup;

        public Unit Unit { get; private set; }
        Action<UnitSlot> onClick;
        bool targetable;
        Coroutine popupRoutine;

        void Awake()
        {
            if (button != null) button.onClick.AddListener(() => { if (targetable && onClick != null) onClick(this); });
            UIUtil.SetActive(popupText != null ? popupText.gameObject : null, false);
        }

        public void Bind(Unit unit, Action<UnitSlot> clicked)
        {
            Unit = unit;
            onClick = clicked;
            gameObject.SetActive(unit != null);
            if (unit == null) return;
            UIUtil.SetSprite(portrait, GameManager.Instance.Config.Portrait(unit.Id));
            UIUtil.SetText(nameText, unit.Name);
            SetTargetable(false);
            SetTurn(false);
            Refresh();
        }

        public void Refresh()
        {
            if (Unit == null) return;
            // Heroes show exact HP; enemies only show how hurt they look.
            UIUtil.SetText(hpText, Unit.IsEnemy ? Unit.Condition : Unit.Hp + "/" + Unit.MaxHp);
            UIUtil.SetFill(hpFill, (float)Unit.Hp / Unit.MaxHp);
            UIUtil.SetText(statusText, Unit.Alive ? Unit.StatusLine : "Fallen");
            if (canvasGroup != null) canvasGroup.alpha = Unit.Alive ? 1f : 0.35f;
            UIUtil.SetActive(standoffMark, Unit.InStandoff && Unit.Alive);
        }

        public void SetTurn(bool on) { UIUtil.SetActive(turnMark, on); }

        public void SetTargetable(bool on)
        {
            targetable = on && Unit != null && Unit.Alive;
            UIUtil.SetActive(targetMark, targetable);
            if (button != null) button.interactable = targetable;
        }

        public void Popup(string text, Color color)
        {
            if (popupText == null || !gameObject.activeInHierarchy) return;
            if (popupRoutine != null) StopCoroutine(popupRoutine);
            popupRoutine = StartCoroutine(PopupRoutine(text, color));
        }

        IEnumerator PopupRoutine(string text, Color color)
        {
            popupText.gameObject.SetActive(true);
            popupText.text = text;
            var rt = popupText.rectTransform;
            Vector2 start = rt.anchoredPosition;
            float t = 0f;
            while (t < 0.9f)
            {
                t += Time.deltaTime;
                rt.anchoredPosition = start + new Vector2(0f, 40f * t);
                popupText.color = new Color(color.r, color.g, color.b, 1f - Mathf.Clamp01((t - 0.5f) / 0.4f));
                yield return null;
            }
            rt.anchoredPosition = start;
            popupText.gameObject.SetActive(false);
            popupRoutine = null;
        }
    }
}
