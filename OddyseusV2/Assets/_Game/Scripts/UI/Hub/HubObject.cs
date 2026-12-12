using System.Collections;
using Oddyseus.Game;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // What a Lobby object does when pressed.
    // Dungeon / Story = go to that mode. Exit = back to Title. Almanac = open the Almanac. Table = (optional) map table view.
    public enum HubDestination { Table, Dungeon, Story, Exit, Almanac }

    // One clickable part of the Lobby room (the door, the shelf, the map table...). Put it on a UI Image (Raycast Target ON)
    // that covers that part of the background: usually a cut-out of the object drawn on its own layer.
    // Hover: the highlight object fades in (an outline / glow drawn by the artist). Click: plays its sound.
    // HubWindow, HubMap and HubDoor add their own animations.
    public class HubObject : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] protected HubDestination destination;
        [Tooltip("The object's main image (usually the Image on this same object)")]
        [SerializeField] protected Image image;
        [Tooltip("Optional: sprite shown while the mouse is over it")]
        [SerializeField] protected Sprite hoverSprite;
        [Header("Pop on hover (set the object's Pivot to bottom-centre so it grows upward)")]
        [Tooltip("How much it grows on hover (1 = not at all)")]
        [SerializeField] protected float hoverScale = 1.06f;
        [Tooltip("How far it lifts up on hover (canvas units)")]
        [SerializeField] protected float hoverLift = 10f;
        [Tooltip("Seconds the pop takes")]
        [SerializeField] protected float popTime = 0.14f;
        [Tooltip("The highlight: an outline / glow image (and a label if you like) shown while the mouse is over it. Give it a Canvas Group to make it fade")]
        [SerializeField] protected GameObject showOnHover;

        [Header("Sound")]
        [Tooltip("Played when it is pressed (empty = the normal click)")]
        [SerializeField] protected AudioClip pressSound;
        [Tooltip("Optional: played when the mouse moves onto it")]
        [SerializeField] protected AudioClip hoverSound;

        [Header("Click area")]
        [Tooltip("ON = only the visible (non-transparent) pixels can be clicked. The sprite's texture needs Read/Write turned on in its Import Settings")]
        [SerializeField] protected bool preciseClickArea;

        public HubDestination Destination { get { return destination; } }
        public bool Hovered { get; private set; }
        public System.Action<HubObject> Clicked;

        protected Sprite normalSprite;
        protected bool locked;           // true once something was pressed: no more hover changes
        Vector3 baseScale;
        Vector2 basePos;
        RectTransform rect;
        float pop;           // 0 = resting, 1 = fully popped
        Coroutine popRoutine;
        CanvasGroup highlightGroup;
        Coroutine fade;

        protected virtual void Awake()
        {
            if (image == null) image = GetComponent<Image>();
            if (image != null)
            {
                normalSprite = image.sprite;
                if (preciseClickArea) image.alphaHitTestMinimumThreshold = 0.1f;
            }
            baseScale = transform.localScale;
            rect = transform as RectTransform;
            if (rect != null) basePos = rect.anchoredPosition;
            if (showOnHover != null)
            {
                highlightGroup = showOnHover.GetComponent<CanvasGroup>();
                if (highlightGroup != null) highlightGroup.blocksRaycasts = false;
                showOnHover.SetActive(false);
            }
        }

        // Smoothly grows + lifts (on) or settles back (off), with a tiny overshoot.
        void Pop(bool on)
        {
            if (!isActiveAndEnabled) { SetPop(on ? 1f : 0f); return; }
            if (popRoutine != null) StopCoroutine(popRoutine);
            float from = pop, to = on ? 1f : 0f;
            popRoutine = StartCoroutine(Tween(popTime, t => SetPop(Mathf.LerpUnclamped(from, to, on ? EaseOutBack(t) : EaseOut(t)))));
        }

        void SetPop(float k)
        {
            pop = k;
            transform.localScale = baseScale * Mathf.LerpUnclamped(1f, hoverScale, k);
            if (rect != null) rect.anchoredPosition = basePos + new Vector2(0f, hoverLift * k);
        }

        protected static float EaseOutBack(float t)
        {
            const float c = 1.7f;
            float u = t - 1f;
            return 1f + (c + 1f) * u * u * u + c * u * u;
        }

        void ShowHighlight(bool on)
        {
            if (showOnHover == null) return;
            if (highlightGroup == null || !isActiveAndEnabled) { showOnHover.SetActive(on); return; }
            if (fade != null) StopCoroutine(fade);
            showOnHover.SetActive(true);
            float from = highlightGroup.alpha, to = on ? 1f : 0f;
            fade = StartCoroutine(Tween(0.15f, t =>
            {
                highlightGroup.alpha = Mathf.Lerp(from, to, t);
                if (t >= 1f && !on) showOnHover.SetActive(false);
            }));
        }

        public void OnPointerEnter(PointerEventData e)
        {
            if (locked) return;
            Hovered = true;
            Pop(true);
            if (hoverSprite != null && image != null) image.sprite = hoverSprite;
            ShowHighlight(true);
            if (hoverSound != null) GameManager.Instance.Audio.PlaySfx(hoverSound);
            OnHover();
        }

        public void OnPointerExit(PointerEventData e)
        {
            if (locked) return;
            Hovered = false;
            Pop(false);
            if (image != null && normalSprite != null) image.sprite = normalSprite;
            ShowHighlight(false);
            OnUnhover();
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (locked) return;
            if (pressSound != null) GameManager.Instance.Audio.PlaySfx(pressSound);
            else UIUtil.Click();
            if (Clicked != null) Clicked(this);
        }

        // Called by LobbyScreen: blocks hover changes on every object while an animation plays.
        public void SetLocked(bool on) { locked = on; }

        // Back to the normal look (after the screen changed).
        public virtual void ResetLook()
        {
            Hovered = false;
            if (popRoutine != null) { StopCoroutine(popRoutine); popRoutine = null; }
            SetPop(0f);
            if (image != null && normalSprite != null) image.sprite = normalSprite;
            if (fade != null) { StopCoroutine(fade); fade = null; }
            if (highlightGroup != null) highlightGroup.alpha = 0f;
            if (showOnHover != null) showOnHover.SetActive(false);
            OnUnhover();
        }

        protected virtual void OnHover() { }
        protected virtual void OnUnhover() { }

        // The animation after a click. LobbyScreen waits for it, then fades and changes scene.
        public virtual IEnumerator PlayPress()
        {
            if (popRoutine != null) { StopCoroutine(popRoutine); popRoutine = null; }
            yield return Tween(0.08f, t => transform.localScale = baseScale * Mathf.Lerp(hoverScale, hoverScale * 0.96f, t));
            yield return Tween(0.12f, t => transform.localScale = baseScale * Mathf.Lerp(hoverScale * 0.96f, hoverScale * 1.04f, EaseOut(t)));
        }

        // Small helper: runs step(t) with t going 0 -> 1 over the given seconds.
        protected static IEnumerator Tween(float seconds, System.Action<float> step)
        {
            float time = 0f;
            while (time < seconds)
            {
                time += Time.unscaledDeltaTime;
                step(Mathf.Clamp01(time / seconds));
                yield return null;
            }
            step(1f);
        }

        protected static float EaseOut(float t) { return 1f - (1f - t) * (1f - t); }
        protected static float EaseIn(float t) { return t * t; }
    }
}
