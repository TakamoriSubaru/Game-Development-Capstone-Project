using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Oddyseus.Game
{
    // The screen transition: a gust of petals and laurel leaves sweeps across the screen,
    // a soft warm-white glow covers it, the scene/screen changes, then the petals fly on and the glow fades.
    // Created automatically by GameManager: you never add it to a scene.
    // Art: put petal / leaf sprites in GameConfig > Transition Petals (Niksen). Without them it draws simple petals itself.
    // Use: GameManager.Instance.Transition.Play(() => { ...change screen... });
    public class ScreenTransition : MonoBehaviour
    {
        public float coverTime = 0.55f;
        public float revealTime = 0.6f;
        public int petalCount = 90;

        public bool Busy { get; private set; }

        class Petal
        {
            public RectTransform rt;
            public Image img;
            public float start, speed, offset, sway, phase, spin, angle;
        }

        static readonly Color[] colors =
        {
            new Color(1f, 0.80f, 0.70f),    // peach
            new Color(1f, 0.72f, 0.76f),    // blush
            new Color(1f, 0.95f, 0.86f),    // cream
            new Color(0.56f, 0.70f, 0.45f), // laurel green
            new Color(0.95f, 0.80f, 0.45f), // gold
        };

        static readonly Vector2 dir = new Vector2(0.94f, 0.34f);   // bottom-left -> top-right
        static readonly Vector2 perp = new Vector2(-0.34f, 0.94f);

        GameObject root;
        Image glow;
        readonly List<Petal> petals = new List<Petal>();
        Sprite fallbackPetal;

        void Awake()
        {
            root = new GameObject("TransitionCanvas");
            root.transform.SetParent(transform, false);
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();

            glow = NewImage("Glow", root.transform);
            var g = glow.rectTransform;
            g.anchorMin = Vector2.zero; g.anchorMax = Vector2.one;
            g.offsetMin = Vector2.zero; g.offsetMax = Vector2.zero;
            glow.color = new Color(1f, 0.98f, 0.93f, 0f);
            glow.raycastTarget = true;   // blocks clicks while the transition plays

            fallbackPetal = MakePetalSprite();
            for (int i = 0; i < petalCount; i++)
            {
                var img = NewImage("Petal", root.transform);
                img.raycastTarget = false;
                petals.Add(new Petal { rt = img.rectTransform, img = img });
            }
            root.SetActive(false);
        }

        // Covers the screen, calls midpoint (change the screen or load a scene), then uncovers.
        // sceneLoad = true: waits for the new scene before uncovering.
        public bool Play(Action midpoint, bool sceneLoad = false)
        {
            if (Busy) return false;
            StartCoroutine(Run(midpoint, sceneLoad));
            return true;
        }

        IEnumerator Run(Action midpoint, bool sceneLoad)
        {
            Busy = true;
            root.SetActive(true);
            SetupPetals();
            var gm = GameManager.Instance;
            if (gm.Config.transitionSfx != null) gm.Audio.PlaySfx(gm.Config.transitionSfx);

            float t = 0f;
            while (t < coverTime)
            {
                t += Time.unscaledDeltaTime;
                MovePetals(t);
                SetGlow(Smooth(Mathf.Clamp01((t / coverTime - 0.3f) / 0.7f)));
                yield return null;
            }
            SetGlow(1f);

            bool loaded = !sceneLoad;
            UnityEngine.Events.UnityAction<Scene, LoadSceneMode> onLoaded = (s, m) => loaded = true;
            if (sceneLoad) SceneManager.sceneLoaded += onLoaded;
            if (midpoint != null) midpoint();
            while (!loaded) yield return null;
            if (sceneLoad) SceneManager.sceneLoaded -= onLoaded;
            yield return null;   // let the new screen run its Start()

            float r = 0f;
            while (r < revealTime)
            {
                r += Time.unscaledDeltaTime;
                MovePetals(coverTime + r);
                SetGlow(1f - Smooth(r / revealTime));
                yield return null;
            }
            root.SetActive(false);
            Busy = false;
        }

        void SetupPetals()
        {
            var sprites = GameManager.Instance.Config.transitionPetals;
            bool art = sprites != null && sprites.Count > 0;
            foreach (var p in petals)
            {
                p.start = -1300f - UnityEngine.Random.value * 1400f;
                p.speed = 2200f + UnityEngine.Random.value * 1000f;
                p.offset = UnityEngine.Random.Range(-1250f, 1250f);
                p.sway = UnityEngine.Random.Range(20f, 70f);
                p.phase = UnityEngine.Random.value * 6.28f;
                p.spin = UnityEngine.Random.Range(-360f, 360f);
                p.angle = UnityEngine.Random.value * 360f;
                float size = UnityEngine.Random.Range(36f, 90f);
                p.rt.sizeDelta = new Vector2(size, size * 0.62f);
                p.img.sprite = art ? sprites[UnityEngine.Random.Range(0, sprites.Count)] : fallbackPetal;
                p.img.color = art ? Color.white : colors[UnityEngine.Random.Range(0, colors.Length)];
                p.rt.SetAsLastSibling();
            }
        }

        void MovePetals(float t)
        {
            foreach (var p in petals)
            {
                float along = p.start + p.speed * t;
                float side = p.offset + Mathf.Sin(p.phase + t * 5f) * p.sway;
                p.rt.anchoredPosition = dir * along + perp * side;
                p.rt.localEulerAngles = new Vector3(0f, 0f, p.angle + p.spin * t);
            }
        }

        void SetGlow(float a)
        {
            var c = glow.color;
            c.a = a;
            glow.color = c;
        }

        static float Smooth(float x) { return x * x * (3f - 2f * x); }

        static Image NewImage(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            return go.AddComponent<Image>();
        }

        // A soft white leaf/petal shape, tinted per petal.
        static Sprite MakePetalSprite()
        {
            const int w = 64, h = 40;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float u = (x + 0.5f) / w * 2f - 1f;          // -1..1 along the petal
                    float v = (y + 0.5f) / h * 2f - 1f;          // -1..1 across
                    float width = Mathf.Sqrt(Mathf.Max(0f, 1f - u * u)) * (0.75f + 0.25f * (1f - u)); // pointed tip on the right
                    float d = width <= 0f ? 2f : Mathf.Abs(v) / width;
                    float a = Mathf.Clamp01((1f - d) * 6f);
                    float shade = 0.85f + 0.15f * (1f - Mathf.Abs(v));
                    px[y * w + x] = new Color(shade, shade, shade, a);
                }
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
