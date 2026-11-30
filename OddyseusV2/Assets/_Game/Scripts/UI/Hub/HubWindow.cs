using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Story Mode: a window. Hover = a bird appears on the sill. Click = the bird flies out through the window.
    public class HubWindow : HubObject
    {
        [Header("Bird")]
        [Tooltip("Image of the bird (child of the window). Starts hidden")]
        [SerializeField] Image bird;
        [Tooltip("2 or more sprites for the wing flap. Optional")]
        [SerializeField] Sprite[] birdFrames;
        [Tooltip("Where the bird flies to (an empty RectTransform outside the window)")]
        [SerializeField] RectTransform flyTarget;
        [SerializeField] float flyDuration = 0.9f;
        [SerializeField] float flapSpeed = 8f;   // frames per second

        Vector3 birdHome;
        Coroutine flapRoutine;

        protected override void Awake()
        {
            base.Awake();
            if (bird != null)
            {
                birdHome = bird.rectTransform.position;
                bird.gameObject.SetActive(false);
            }
        }

        protected override void OnHover()
        {
            if (bird == null) return;
            bird.rectTransform.position = birdHome;
            bird.gameObject.SetActive(true);
            StartFlap(flapSpeed * 0.5f);
        }

        protected override void OnUnhover()
        {
            StopFlap();
            if (bird != null) bird.gameObject.SetActive(false);
        }

        public override IEnumerator PlayPress()
        {
            if (bird == null || flyTarget == null) yield break;
            bird.gameObject.SetActive(true);
            StartFlap(flapSpeed);
            Vector3 from = bird.rectTransform.position, to = flyTarget.position;
            Vector3 scale = bird.rectTransform.localScale;
            yield return Tween(flyDuration, t =>
            {
                float e = EaseIn(t);
                // a small upward arc while flying out
                bird.rectTransform.position = Vector3.Lerp(from, to, e) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 60f;
                bird.rectTransform.localScale = scale * Mathf.Lerp(1f, 1.8f, e);
            });
            StopFlap();
        }

        void StartFlap(float fps)
        {
            StopFlap();
            if (birdFrames != null && birdFrames.Length > 1) flapRoutine = StartCoroutine(Flap(fps));
        }

        void StopFlap()
        {
            if (flapRoutine != null) StopCoroutine(flapRoutine);
            flapRoutine = null;
        }

        IEnumerator Flap(float fps)
        {
            int i = 0;
            while (true)
            {
                bird.sprite = birdFrames[i % birdFrames.Length];
                i++;
                yield return new WaitForSecondsRealtime(1f / Mathf.Max(1f, fps));
            }
        }
    }
}
