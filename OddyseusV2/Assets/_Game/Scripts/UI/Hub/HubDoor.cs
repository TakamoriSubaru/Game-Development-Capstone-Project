using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Exit: a door. Hover = opens a little. Click = opens fully.
    public class HubDoor : HubObject
    {
        [Tooltip("Door slightly open (hover)")]
        [SerializeField] Sprite ajarSprite;
        [Tooltip("Door fully open (click)")]
        [SerializeField] Sprite openSprite;
        [Tooltip("Optional: light behind the door, shown when it opens fully")]
        [SerializeField] GameObject lightBehind;

        protected override void Awake()
        {
            base.Awake();
            if (lightBehind != null) lightBehind.SetActive(false);
        }

        protected override void OnHover() { if (image != null && ajarSprite != null) image.sprite = ajarSprite; }

        public override IEnumerator PlayPress()
        {
            if (image != null && openSprite != null) image.sprite = openSprite;
            if (lightBehind != null) lightBehind.SetActive(true);
            yield return new WaitForSecondsRealtime(0.5f);
        }
    }
}
