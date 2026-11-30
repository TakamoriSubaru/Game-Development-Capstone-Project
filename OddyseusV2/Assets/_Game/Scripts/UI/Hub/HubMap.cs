using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Dungeon Mode: a map on a table. Hover = a red circle is drawn around an island.
    // Click = a knife flies in and sticks in the circle.
    public class HubMap : HubObject
    {
        [Header("Red circle")]
        [Tooltip("Image of the red circle. Set Image Type = Filled, Fill Method = Radial 360")]
        [SerializeField] Image circle;
        [SerializeField] float drawTime = 0.35f;

        [Header("Knife")]
        [Tooltip("Image of the knife. Starts hidden")]
        [SerializeField] RectTransform knife;
        [Tooltip("Where the knife is thrown from (an empty RectTransform, e.g. off the edge of the screen)")]
        [SerializeField] RectTransform knifeStart;
        [SerializeField] float throwTime = 0.22f;
        [Tooltip("Rotation of the knife when it sticks (degrees)")]
        [SerializeField] float stuckAngle = -35f;

        Coroutine drawRoutine;

        protected override void Awake()
        {
            base.Awake();
            if (circle != null) circle.fillAmount = 0f;
            if (knife != null) knife.gameObject.SetActive(false);
        }

        protected override void OnHover() { Draw(1f); }
        protected override void OnUnhover() { Draw(0f); }

        void Draw(float target)
        {
            if (circle == null) return;
            if (drawRoutine != null) StopCoroutine(drawRoutine);
            float from = circle.fillAmount;
            drawRoutine = StartCoroutine(Tween(drawTime * Mathf.Abs(target - from), t => circle.fillAmount = Mathf.Lerp(from, target, t)));
        }

        public override IEnumerator PlayPress()
        {
            if (circle != null) circle.fillAmount = 1f;
            if (knife == null) yield break;

            Vector3 to = circle != null ? circle.rectTransform.position : transform.position;
            Vector3 from = knifeStart != null ? knifeStart.position : to + new Vector3(-800f, 400f, 0f);
            knife.gameObject.SetActive(true);
            knife.position = from;

            // fly in while spinning, end at the stuck angle
            yield return Tween(throwTime, t =>
            {
                knife.position = Vector3.Lerp(from, to, EaseOut(t));
                knife.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(stuckAngle + 720f, stuckAngle, EaseOut(t)));
            });

            // a short wobble after the hit
            yield return Tween(0.25f, t =>
                knife.localRotation = Quaternion.Euler(0f, 0f, stuckAngle + Mathf.Sin(t * Mathf.PI * 6f) * 6f * (1f - t)));
            yield return new WaitForSecondsRealtime(0.15f);
        }
    }
}
