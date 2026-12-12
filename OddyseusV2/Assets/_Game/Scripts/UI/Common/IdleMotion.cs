using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Small looping movement to make a still picture feel alive. Put it on any UI object.
    //   Breathe : grows and shrinks a little (Argos sleeping: set Pivot to bottom-centre)
    //   Bob     : floats up and down (the model ship, dust, a hanging lamp)
    //   Sway    : rocks side to side (curtains, banners, plants, a hanging lamp; set Pivot to top-centre)
    //   Flicker : the Image's brightness wobbles irregularly (fire glow, oil lamps, candles)
    //   Drift   : slowly moves sideways and wraps around (clouds, birds far away, a ship on the sea)
    // Several can be used at once. Random Start keeps copies from moving in sync.
    public class IdleMotion : MonoBehaviour
    {
        [Header("Breathe")]
        [SerializeField] bool breathe;
        [Tooltip("0.03 = grows 3%")]
        [SerializeField] float breatheAmount = 0.03f;
        [SerializeField] float breatheSpeed = 1.2f;

        [Header("Bob")]
        [SerializeField] bool bob;
        [SerializeField] float bobHeight = 6f;
        [SerializeField] float bobSpeed = 1.5f;

        [Header("Sway")]
        [SerializeField] bool sway;
        [Tooltip("Degrees")]
        [SerializeField] float swayAngle = 2f;
        [SerializeField] float swaySpeed = 0.8f;

        [Header("Flicker (needs an Image or other Graphic)")]
        [SerializeField] bool flicker;
        [Tooltip("0.25 = brightness/alpha can drop by up to 25%")]
        [SerializeField] float flickerAmount = 0.25f;
        [SerializeField] float flickerSpeed = 8f;

        [Header("Drift")]
        [SerializeField] bool drift;
        [Tooltip("Canvas units per second (negative = to the left)")]
        [SerializeField] float driftSpeed = 15f;
        [Tooltip("How far it travels before jumping back to the start")]
        [SerializeField] float driftDistance = 800f;

        [SerializeField] bool randomStart = true;

        RectTransform rect;
        Graphic graphic;
        Vector3 baseScale;
        Vector2 basePos;
        float baseAngle;
        Color baseColor;
        float seed;
        float driftOffset;

        void Awake()
        {
            rect = transform as RectTransform;
            graphic = GetComponent<Graphic>();
            baseScale = transform.localScale;
            baseAngle = transform.localEulerAngles.z;
            if (rect != null) basePos = rect.anchoredPosition;
            if (graphic != null) baseColor = graphic.color;
            seed = randomStart ? Random.value * 100f : 0f;
            if (randomStart && drift) driftOffset = Random.value * driftDistance;
        }

        void Update()
        {
            float t = Time.unscaledTime + seed;
            float dt = Time.unscaledDeltaTime;

            if (breathe)
            {
                float k = 1f + Mathf.Sin(t * breatheSpeed * Mathf.PI) * breatheAmount;
                transform.localScale = new Vector3(baseScale.x * (1f + (k - 1f) * 0.4f), baseScale.y * k, baseScale.z);
            }

            if (sway) transform.localEulerAngles = new Vector3(0f, 0f, baseAngle + Mathf.Sin(t * swaySpeed * Mathf.PI) * swayAngle);

            if (rect != null && (bob || drift))
            {
                Vector2 p = basePos;
                if (bob) p.y += Mathf.Sin(t * bobSpeed * Mathf.PI) * bobHeight;
                if (drift)
                {
                    driftOffset += driftSpeed * dt;
                    if (Mathf.Abs(driftOffset) > driftDistance) driftOffset = 0f;
                    p.x += driftOffset;
                }
                rect.anchoredPosition = p;
            }

            if (flicker && graphic != null)
            {
                // two mixed waves = irregular, fire-like
                float n = (Mathf.Sin(t * flickerSpeed) + Mathf.Sin(t * flickerSpeed * 2.3f + 1.7f)) * 0.25f + 0.5f;
                float k = 1f - n * flickerAmount;
                graphic.color = new Color(baseColor.r * k, baseColor.g * k, baseColor.b * k, baseColor.a * (1f - n * flickerAmount * 0.5f));
            }
        }
    }
}
