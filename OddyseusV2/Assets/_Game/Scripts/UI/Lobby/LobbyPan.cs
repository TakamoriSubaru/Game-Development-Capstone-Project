using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Oddyseus.UI
{
    // Lets the player look left and right along a wide room (the Lobby panorama).
    //   - hold the mouse over the left/right edge strip of the screen, or
    //   - drag anywhere on empty background, or
    //   - press the arrow buttons / keyboard arrows (A, D work too).
    // Setup: a "Viewport" (full-screen, with Rect Mask 2D) holding a "Room" object that is wider than the screen
    // (e.g. 3840 wide for a 3840x1080 background). Everything in the room (objects, keepsakes) goes inside Room.
    // Put this script on the Viewport and drag Room into the "room" slot.
    public class LobbyPan : MonoBehaviour, IDragHandler
    {
        [SerializeField] RectTransform room;
        [Tooltip("Thin invisible strips at the left/right screen edges (Image, Raycast Target ON, alpha 0). Hovering pans")]
        [SerializeField] Graphic leftEdge;
        [SerializeField] Graphic rightEdge;
        [Tooltip("Optional arrow buttons at the screen edges")]
        [SerializeField] Button leftButton;
        [SerializeField] Button rightButton;
        [Tooltip("0 = start at the left end, 0.5 = middle, 1 = right end")]
        [Range(0f, 1f)] [SerializeField] float startAt = 0f;

        [Header("Feel")]
        [SerializeField] float edgeSpeed = 1400f;
        [SerializeField] float keySpeed = 1600f;
        [Tooltip("How far one arrow-button press moves (fraction of the screen width)")]
        [SerializeField] float buttonStep = 0.5f;
        [SerializeField] float smoothing = 10f;

        RectTransform viewport;
        float target;     // room x position we are moving toward
        float minX, maxX;
        PanEdge left, right;

        // Tiny helper added to the edge strips: remembers whether the mouse is over it.
        class PanEdge : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
        {
            public bool Over;
            public void OnPointerEnter(PointerEventData e) { Over = true; }
            public void OnPointerExit(PointerEventData e) { Over = false; }
            void OnDisable() { Over = false; }
        }

        void Start()
        {
            viewport = (RectTransform)transform;
            Measure();
            target = Mathf.Lerp(maxX, minX, startAt);
            room.anchoredPosition = new Vector2(target, room.anchoredPosition.y);
            if (leftEdge != null) left = leftEdge.gameObject.AddComponent<PanEdge>();
            if (rightEdge != null) right = rightEdge.gameObject.AddComponent<PanEdge>();
            if (leftButton != null) leftButton.onClick.AddListener(() => Step(-1));
            if (rightButton != null) rightButton.onClick.AddListener(() => Step(1));
        }

        // The room is centred on the viewport: x = +extra shows its left end, x = -extra its right end.
        void Measure()
        {
            float extra = Mathf.Max(0f, (room.rect.width - viewport.rect.width) * 0.5f);
            minX = -extra;
            maxX = extra;
        }

        void Update()
        {
            Measure();
            float dt = Time.unscaledDeltaTime;
            if (left != null && left.Over) target += edgeSpeed * dt;
            if (right != null && right.Over) target -= edgeSpeed * dt;
            if (KeyLeft()) target += keySpeed * dt;
            if (KeyRight()) target -= keySpeed * dt;

            target = Mathf.Clamp(target, minX, maxX);
            var p = room.anchoredPosition;
            p.x = Mathf.Lerp(p.x, target, Mathf.Clamp01(dt * smoothing));
            room.anchoredPosition = p;

            if (leftButton != null) leftButton.gameObject.SetActive(target < maxX - 1f);
            if (rightButton != null) rightButton.gameObject.SetActive(target > minX + 1f);
        }

        static bool KeyLeft()
        {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && (k.leftArrowKey.isPressed || k.aKey.isPressed);
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A);
#else
            return false;
#endif
        }

        static bool KeyRight()
        {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && (k.rightArrowKey.isPressed || k.dKey.isPressed);
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D);
#else
            return false;
#endif
        }

        void Step(int dir)
        {
            UIUtil.Click();
            target = Mathf.Clamp(target - dir * viewport.rect.width * buttonStep, minX, maxX);
        }

        public void OnDrag(PointerEventData e)
        {
            // drag delta is in screen pixels; convert to canvas units with the canvas scale
            var canvas = GetComponentInParent<Canvas>();
            float scale = canvas != null && canvas.scaleFactor > 0f ? 1f / canvas.scaleFactor : 1f;
            target = Mathf.Clamp(target + e.delta.x * scale, minX, maxX);
        }
    }
}
