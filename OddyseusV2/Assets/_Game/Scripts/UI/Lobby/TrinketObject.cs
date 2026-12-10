using Oddyseus.Game;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One golden trinket in the Lobby room. Hidden until its Story chapter is cleared, then it glows.
    // Pressing it makes the Lobby hero say something about it (LobbyScreen does that).
    //   Chapter 1 Wooden Horse, 2 Olive Stake, 3 Bag of Winds, 4 Trident Shard.
    // Put it on a UI Image (Raycast Target ON) inside the Hub view.
    public class TrinketObject : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Tooltip("Story chapter that gives this trinket: 1 to 4")]
        [SerializeField] int chapter = 1;
        [Tooltip("The trinket picture (usually the Image on this object). Uses GameConfig > Trinkets if that has art")]
        [SerializeField] Image image;
        [Tooltip("A soft glow Image behind the trinket. It pulses")]
        [SerializeField] Image glow;
        [SerializeField] float pulseSpeed = 2f;
        [SerializeField] float hoverScale = 1.1f;

        public int Chapter { get { return chapter; } }
        public System.Action<TrinketObject> Clicked;

        Vector3 baseScale;
        float glowAlpha = 1f;

        void Awake()
        {
            if (image == null) image = GetComponent<Image>();
            baseScale = transform.localScale;
            if (glow != null) { glowAlpha = glow.color.a; glow.raycastTarget = false; }
        }

        // Shows the trinket only if its chapter is cleared.
        public void Refresh()
        {
            bool owned = SaveSystem.Meta.HasTrinket(chapter);
            gameObject.SetActive(owned);
            if (!owned) return;
            var art = GameManager.Instance.Config.Trinket(chapter);
            if (art != null && image != null) image.sprite = art;
        }

        void Update()
        {
            if (glow == null) return;
            var c = glow.color;
            c.a = glowAlpha * (0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * pulseSpeed));
            glow.color = c;
        }

        public void OnPointerEnter(PointerEventData e) { transform.localScale = baseScale * hoverScale; }
        public void OnPointerExit(PointerEventData e) { transform.localScale = baseScale; }
        public void OnPointerClick(PointerEventData e) { if (Clicked != null) Clicked(this); }
    }
}
