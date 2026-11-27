using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // Things to remember:
    //  The HTML page's button feel, moved to Unity: hover lifts the button 2 px, warms the face colour and fades in a halo; a press drops it back down and scales it to .96, then it springs home.
    //  Every number here is the CSS transition from index.html.
    //  It only ever touches the button's Visual container, never the slot the layout group owns, so hovering can never fight a Grid or Horizontal layout.
    public class ButtonFeel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler
    {
        const float HoverLift = 2f;
        const float PressScale = 0.96f;
        const float Speed = 16f;

        RectTransform visual;
        Image face;
        Image outline;
        Image glow;
        ButtonStyle style;
        bool ready;

        Vector2 restPosition;
        Vector3 restScale = Vector3.one;
        Color restFace;
        Color hoverFace;
        Color restOutline;
        Color hoverOutline;

        bool hovered;
        bool pressed;
        float hover;      // Eased hover weight, 0 to 1.
        float press;      // Eased press weight, 0 to 1.

        public bool Hovered { get { return hovered; } }
        public bool Pressed { get { return pressed; } }
        public float HoverAmount { get { return hover; } }
        public bool IsHovered { get { return hovered; } }

        public void Configure(RectTransform visualRect, Image faceImage, Image outlineImage,
            Image glowImage, ButtonStyle buttonStyle)
        {
            visual = visualRect;
            face = faceImage;
            outline = outlineImage;
            glow = glowImage;
            style = buttonStyle;

            if (visual != null)
            {
                restPosition = visual.anchoredPosition;
                restScale = visual.localScale;
            }

            restFace = face != null ? face.color : Color.white;
            hoverFace = style.Filled
                ? style.Hover
                : new Color(style.Hover.r, style.Hover.g, style.Hover.b, 0.8f);

            restOutline = outline != null ? outline.color : Color.clear;
            hoverOutline = style.Filled
                ? Color.clear
                : new Color(style.Ink.r, style.Ink.g, style.Ink.b, 1f);


            if (glow != null) glow.color = new Color(style.Glow.r, style.Glow.g, style.Glow.b, 0f);
            ready = true;
        }

        // A screen that hides takes its hover with it.
        // Without this the button under the pointer keeps its lift, its warm face and its halo after the screen is gone, and the next screen shows a button that looks pressed.
        void OnDisable()
        {
            hovered = false;
            pressed = false;
            hover = 0f;
            press = 0f;

            if (visual != null)
            {
                visual.anchoredPosition = restPosition;
                visual.localScale = restScale;
            }

            if (face != null) face.color = restFace;
            if (outline != null) outline.color = restOutline;
            if (glow != null && ready)
                glow.color = new Color(style.Glow.r, style.Glow.g, style.Glow.b, 0f);
        }

        public void OnPointerEnter(PointerEventData eventData) { hovered = true; }
        public void OnPointerExit(PointerEventData eventData) { hovered = false; pressed = false; }
        public void OnPointerDown(PointerEventData eventData) { pressed = true; }
        public void OnPointerUp(PointerEventData eventData) { pressed = false; }

        void Update()
        {
            float k = 1f - Mathf.Exp(-Speed * SimTime.Unscaled);

            float hoverTarget = hovered ? 1f : 0f;
            float pressTarget = pressed ? 1f : 0f;

            hover += (hoverTarget - hover) * k;
            press += (pressTarget - press) * k;

            if (visual != null)
            {
                // Up on hover, straight back down while pressed, a hair of scale on the press.
                float lift = (HoverLift * hover) * (1f - press);
                visual.anchoredPosition = restPosition + new Vector2(0f, lift);

                float scale = 1f + (style.Filled ? 0.012f : 0.006f) * hover;
                scale -= (scale - PressScale) * press;
                visual.localScale = new Vector3(scale, scale, 1f);
            }

            if (face != null)
                face.color = Color.Lerp(face.color, Color.Lerp(restFace, hoverFace, hover), k);

            if (outline != null)
                outline.color = Color.Lerp(outline.color, Color.Lerp(restOutline, hoverOutline, hover), k);

            if (glow != null)
            {
                float alpha = style.GlowAlpha * (hover * (1f - 0.4f * press) + 0.25f * press);
                glow.color = new Color(style.Glow.r, style.Glow.g, style.Glow.b, alpha);
            }

        }
    }
}
