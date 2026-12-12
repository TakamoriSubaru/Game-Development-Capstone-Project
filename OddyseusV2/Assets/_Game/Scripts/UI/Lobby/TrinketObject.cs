using Oddyseus.Game;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // One hidden keepsake in the Lobby room. It does not stand out: it should look like part of the room
    // (a toy on a windowsill, a stick by the hearth...). Unlike the other room objects it does NOT highlight on hover.
    // Only careful players notice it: every now and then it gives a very faint sparkle (set Sparkle Every to 0,0 to turn that off).
    // It only exists once its Story chapter is cleared. Pressing it makes the Lobby hero say something
    // (LobbyScreen), and pressing all 4 in story order calls the secret hero.
    //   Chapter 1 Wooden Horse, 2 Olive Stake, 3 Bag of Winds, 4 Trident Shard.
    // Put it on a small UI Image (Raycast Target ON) inside the Hub view, placed somewhere in the scenery.
    public class TrinketObject : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Tooltip("Story chapter that gives this keepsake: 1 to 4")]
        [SerializeField] int chapter = 1;
        [Tooltip("The keepsake picture (usually the Image on this object). Uses GameConfig > Trinkets if that has art")]
        [SerializeField] Image image;
        [Tooltip("Soft glow Image behind it. Invisible until hovered or sparkling")]
        [SerializeField] Image glow;

        [Header("Hint (keep it subtle)")]
        [Tooltip("Seconds between faint sparkles (random between these two). 0 = never sparkle")]
        [SerializeField] Vector2 sparkleEvery = new Vector2(12f, 25f);
        [Tooltip("How strong a sparkle is (0..1 of the glow's alpha)")]
        [SerializeField] float sparkleStrength = 0.35f;
        [SerializeField] float sparkleTime = 0.8f;
        [Tooltip("Glow strength while the mouse is over it (0 = no hint at all)")]
        [SerializeField] float hoverStrength = 0f;
        [SerializeField] float hoverScale = 1f;
        [Tooltip("Played when it is pressed (empty = the normal click)")]
        [SerializeField] AudioClip pressSound;

        public int Chapter { get { return chapter; } }
        public System.Action<TrinketObject> Clicked;

        Vector3 baseScale;
        float glowAlpha = 1f;
        float shown;          // current glow 0..1
        bool hovered;
        float nextSparkle;
        float sparkleLeft;

        void Awake()
        {
            if (image == null) image = GetComponent<Image>();
            baseScale = transform.localScale;
            if (glow != null) { glowAlpha = glow.color.a; glow.raycastTarget = false; SetGlow(0f); }
            PlanSparkle();
        }

        // Shows the keepsake only if its chapter is cleared.
        public void Refresh()
        {
            bool owned = SaveSystem.Meta.HasTrinket(chapter);
            gameObject.SetActive(owned);
            if (!owned) return;
            var art = GameManager.Instance.Config.Trinket(chapter);
            if (art != null && image != null) image.sprite = art;
        }

        void PlanSparkle()
        {
            nextSparkle = sparkleEvery.y <= 0f ? float.MaxValue : Random.Range(sparkleEvery.x, sparkleEvery.y);
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            nextSparkle -= dt;
            if (nextSparkle <= 0f) { sparkleLeft = sparkleTime; PlanSparkle(); }

            float target = 0f;
            if (sparkleLeft > 0f)
            {
                sparkleLeft -= dt;
                target = Mathf.Sin(Mathf.Clamp01(1f - sparkleLeft / sparkleTime) * Mathf.PI) * sparkleStrength;
            }
            if (hovered) target = hoverStrength;

            shown = Mathf.Lerp(shown, target, Mathf.Clamp01(dt * 6f));
            SetGlow(shown);
        }

        void SetGlow(float k)
        {
            if (glow == null) return;
            var c = glow.color;
            c.a = glowAlpha * k;
            glow.color = c;
        }

        public void OnPointerEnter(PointerEventData e) { hovered = true; transform.localScale = baseScale * hoverScale; }
        public void OnPointerExit(PointerEventData e) { hovered = false; transform.localScale = baseScale; }
        public void OnPointerClick(PointerEventData e)
        {
            if (pressSound != null) GameManager.Instance.Audio.PlaySfx(pressSound);
            else UIUtil.Click();
            if (Clicked != null) Clicked(this);
        }
    }
}
