using UnityEngine;
using UnityEngine.UI;

namespace DeepCurrent
{
    // Things to remember:
    //  The two full-screen washes from the HTML page: the red hit flash and the heartbeat that pulses while the hull is under 30%.
    //  Driven by hull observers, never by hand.
    public class ScreenOverlay : MonoBehaviour
    {
        Image flash;
        Image crit;

        Color flashColor = new Color(1f, 0.28f, 0.16f, 0f);
        Color critColor = new Color(1f, 0.2f, 0.12f, 0f);

        float flashTime = -1f;
        float flashSeconds = 0.38f;
        bool critical;

        public static ScreenOverlay Create(Transform parent, Sprite vignette, GameSettings gameSettings = null)
        {
            var host = new GameObject("Screen Overlay");
            host.transform.SetParent(parent, false);

            ScreenOverlay overlay = host.AddComponent<ScreenOverlay>();
            if (gameSettings != null) overlay.flashSeconds = gameSettings.hitFlashSeconds;
            overlay.Build(vignette);
            return overlay;
        }

        void Build(Sprite vignette)
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 90;

            crit = MakeLayer("CriticalHulls", vignette);
            flash = MakeLayer("HitFlash", vignette);
        }

        Image MakeLayer(string name, Sprite sprite)
        {
            var host = new GameObject(name, typeof(RectTransform));
            host.transform.SetParent(transform, false);

            Image layer = host.AddComponent<Image>();
            layer.sprite = sprite;
            layer.color = new Color(1f, 1f, 1f, 0f);
            layer.raycastTarget = false;

            RectTransform rect = layer.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return layer;
        }

        public void Flash(float strength = 1f)
        {
            flashTime = flashSeconds;
            flash.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0.5f * strength);
        }

        public void SetCritical(bool isCritical)
        {
            critical = isCritical;
            if (critical) return;

            crit.color = new Color(critColor.r, critColor.g, critColor.b, 0f);
        }

        public void Tick(float deltaTime, float clock)
        {
            if (flashTime > 0f)
            {
                flashTime -= deltaTime;
                float fade = Mathf.Clamp01(flashTime / flashSeconds);
                flash.color = new Color(flashColor.r, flashColor.g, flashColor.b, fade * 0.5f);
            }

            if (!critical) return;

            float pulse = 0.22f + 0.16f * Mathf.Sin(clock * Mathf.PI * 2f);
            crit.color = new Color(critColor.r, critColor.g, critColor.b, pulse);
        }
    }
}
