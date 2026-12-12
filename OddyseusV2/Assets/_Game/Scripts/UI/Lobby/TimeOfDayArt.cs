using Oddyseus.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Swaps art to match the player's time of day (morning / afternoon / night).
    // Put it on any Image in the Lobby (the background, the loom, the window...) and drag in its 3 sprites.
    // Also, or instead, it can switch whole objects on and off: e.g. lit lamps and the moon only at night.
    // Empty sprite slots keep the image's current sprite.
    // When the period changes while the Lobby is open (12:00, 18:00, 05:00) the new art cross-fades in.
    // Put "Announce" on ONE of them (the background) to also play a sound and show a line in the caption box.
    public class TimeOfDayArt : MonoBehaviour
    {
        [Tooltip("The Image to swap (empty = the Image on this object)")]
        [SerializeField] Image image;
        [SerializeField] Sprite morning;
        [SerializeField] Sprite afternoon;
        [SerializeField] Sprite night;

        [Header("Objects shown only in one period (optional)")]
        [SerializeField] GameObject[] onlyMorning;
        [SerializeField] GameObject[] onlyAfternoon;
        [SerializeField] GameObject[] onlyNight;

        [Tooltip("Check the clock again every this many seconds (so the room changes if the player stays past 18:00)")]
        [SerializeField] float recheckEvery = 30f;
        [Tooltip("Seconds the cross-fade takes when the period changes")]
        [SerializeField] float fadeTime = 3f;

        [Header("Announce the change (use on the background only)")]
        [SerializeField] bool announce;
        [SerializeField] AudioClip changeSound;
        [SerializeField] string morningLine = "Dawn breaks over Ithaca.";
        [SerializeField] string afternoonLine = "The sun climbs high over the sea.";
        [SerializeField] string nightLine = "The sun sets over Ithaca. The lamps are lit.";

        // LobbyScreen listens to this to show the line in its caption box.
        public static System.Action<string> Announced;

        DayPeriod shown;
        float timer;
        bool first = true;

        void Awake()
        {
            if (image == null) image = GetComponent<Image>();
        }

        void OnEnable() { Apply(); }

        void Update()
        {
            timer += Time.unscaledDeltaTime;
            if (timer < recheckEvery) return;
            timer = 0f;
            if (TimeOfDay.Now != shown) Apply();
        }

        public void Apply()
        {
            var p = TimeOfDay.Now;
            if (!first && p == shown) return;
            bool animate = !first && isActiveAndEnabled && fadeTime > 0f;
            first = false;
            shown = p;

            var s = p == DayPeriod.Morning ? morning : p == DayPeriod.Afternoon ? afternoon : night;
            if (animate)
            {
                StopAllCoroutines();
                StartCoroutine(CrossFade(s, p));
                if (announce)
                {
                    if (changeSound != null) GameManager.Instance.Audio.PlaySfx(changeSound);
                    if (Announced != null) Announced(p == DayPeriod.Morning ? morningLine : p == DayPeriod.Afternoon ? afternoonLine : nightLine);
                }
                return;
            }
            if (image != null && s != null) image.sprite = s;
            SetAll(onlyMorning, p == DayPeriod.Morning);
            SetAll(onlyAfternoon, p == DayPeriod.Afternoon);
            SetAll(onlyNight, p == DayPeriod.Night);
        }

        // A copy of the image with the new sprite fades in on top, then replaces the old one.
        // Period-only objects fade in/out too (if they have an Image or Canvas Group).
        System.Collections.IEnumerator CrossFade(Sprite next, DayPeriod p)
        {
            Image top = null;
            if (image != null && next != null && next != image.sprite)
            {
                var go = new GameObject("TimeOfDayFade", typeof(RectTransform));
                go.transform.SetParent(image.transform, false);
                var rt = (RectTransform)go.transform;
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
                top = go.AddComponent<Image>();
                top.sprite = next;
                top.preserveAspect = image.preserveAspect;
                top.raycastTarget = false;
                top.color = new Color(1f, 1f, 1f, 0f);
            }

            var turningOn = new System.Collections.Generic.List<GameObject>();
            var turningOff = new System.Collections.Generic.List<GameObject>();
            Collect(onlyMorning, p == DayPeriod.Morning, turningOn, turningOff);
            Collect(onlyAfternoon, p == DayPeriod.Afternoon, turningOn, turningOff);
            Collect(onlyNight, p == DayPeriod.Night, turningOn, turningOff);
            foreach (var g in turningOn) { SetAlpha(g, 0f); g.SetActive(true); }

            float t = 0f;
            while (t < fadeTime)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / fadeTime);
                k = k * k * (3f - 2f * k);
                if (top != null) top.color = new Color(1f, 1f, 1f, k);
                foreach (var g in turningOn) SetAlpha(g, k);
                foreach (var g in turningOff) SetAlpha(g, 1f - k);
                yield return null;
            }

            if (image != null && next != null) image.sprite = next;
            if (top != null) Destroy(top.gameObject);
            foreach (var g in turningOn) SetAlpha(g, 1f);
            foreach (var g in turningOff) { g.SetActive(false); SetAlpha(g, 1f); }
        }

        static void Collect(GameObject[] list, bool on, System.Collections.Generic.List<GameObject> turningOn, System.Collections.Generic.List<GameObject> turningOff)
        {
            if (list == null) return;
            foreach (var g in list)
            {
                if (g == null) continue;
                if (on && !g.activeSelf) turningOn.Add(g);
                else if (!on && g.activeSelf) turningOff.Add(g);
            }
        }

        static void SetAlpha(GameObject g, float a)
        {
            var cg = g.GetComponent<CanvasGroup>();
            if (cg != null) { cg.alpha = a; return; }
            var gr = g.GetComponent<Graphic>();
            if (gr != null) { var c = gr.color; c.a = a; gr.color = c; }
        }

        static void SetAll(GameObject[] list, bool on)
        {
            if (list == null) return;
            foreach (var g in list) if (g != null) g.SetActive(on);
        }
    }
}
