using Oddyseus.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Swaps art to match the player's time of day (morning / afternoon / night).
    // Put it on any Image in the Lobby (the background, the loom, the window...) and drag in its 3 sprites.
    // Also, or instead, it can switch whole objects on and off: e.g. lit lamps and the moon only at night.
    // Empty sprite slots keep the image's current sprite.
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
        [SerializeField] float recheckEvery = 60f;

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
            first = false;
            shown = p;

            var s = p == DayPeriod.Morning ? morning : p == DayPeriod.Afternoon ? afternoon : night;
            if (image != null && s != null) image.sprite = s;

            SetAll(onlyMorning, p == DayPeriod.Morning);
            SetAll(onlyAfternoon, p == DayPeriod.Afternoon);
            SetAll(onlyNight, p == DayPeriod.Night);
        }

        static void SetAll(GameObject[] list, bool on)
        {
            if (list == null) return;
            foreach (var g in list) if (g != null) g.SetActive(on);
        }
    }
}
