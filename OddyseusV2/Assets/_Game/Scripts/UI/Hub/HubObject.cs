using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Table = walk to the map table (Story / Dungeon choice). Dungeon / Story = the icons on the table. Exit = back to Title.
    public enum HubDestination { Table, Dungeon, Story, Exit }

    // One clickable object in the Lobby (room or map table). Put it on a UI Image (Raycast Target ON).
    // On its own it does a small "lift" on hover. HubWindow, HubMap and HubDoor add their own animations.
    public class HubObject : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] protected HubDestination destination;
        [Tooltip("The object's main image (usually the Image on this same object)")]
        [SerializeField] protected Image image;
        [Tooltip("Optional: sprite shown while the mouse is over it")]
        [SerializeField] protected Sprite hoverSprite;
        [Tooltip("How much it grows on hover (1 = not at all)")]
        [SerializeField] protected float hoverScale = 1.03f;
        [Tooltip("Optional: shown only while the mouse is over it (a glow, a label like \"STORY\"...)")]
        [SerializeField] protected GameObject showOnHover;

        public HubDestination Destination { get { return destination; } }
        public bool Hovered { get; private set; }
        public System.Action<HubObject> Clicked;

        protected Sprite normalSprite;
        protected bool locked;           // true once something was pressed: no more hover changes
        Vector3 baseScale;

        protected virtual void Awake()
        {
            if (image == null) image = GetComponent<Image>();
            if (image != null) normalSprite = image.sprite;
            baseScale = transform.localScale;
            if (showOnHover != null) showOnHover.SetActive(false);
        }

        public void OnPointerEnter(PointerEventData e)
        {
            if (locked) return;
            Hovered = true;
            transform.localScale = baseScale * hoverScale;
            if (hoverSprite != null && image != null) image.sprite = hoverSprite;
            if (showOnHover != null) showOnHover.SetActive(true);
            OnHover();
        }

        public void OnPointerExit(PointerEventData e)
        {
            if (locked) return;
            Hovered = false;
            transform.localScale = baseScale;
            if (image != null && normalSprite != null) image.sprite = normalSprite;
            if (showOnHover != null) showOnHover.SetActive(false);
            OnUnhover();
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (locked) return;
            if (Clicked != null) Clicked(this);
        }

        // Called by LobbyScreen: blocks hover changes on every object while an animation plays.
        public void SetLocked(bool on) { locked = on; }

        // Back to the normal look (after the screen changed).
        public virtual void ResetLook()
        {
            Hovered = false;
            transform.localScale = baseScale;
            if (image != null && normalSprite != null) image.sprite = normalSprite;
            if (showOnHover != null) showOnHover.SetActive(false);
            OnUnhover();
        }

        protected virtual void OnHover() { }
        protected virtual void OnUnhover() { }

        // The animation after a click. LobbyScreen waits for it, then fades and changes scene.
        public virtual IEnumerator PlayPress()
        {
            yield return Tween(0.15f, t => transform.localScale = baseScale * Mathf.Lerp(hoverScale, hoverScale * 1.06f, t));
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
