using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // Things to remember:
    //  THE DOSSIER KIT.
    //  Every screen in the game is built from these calls, and every call comes straight from the HTML build's UIFactory: cut-corner panels, a dim backdrop, an amber strip, a right-aligned tab, kicker labels, and the three button styles.
    //  Nothing here knows what a screen is for, which is why a new screen is a new file and not a change to this one.
    public static class Dossier
    {
        public static Theme Theme { get; set; }

        public static RectTransform Rect(string name, Transform parent)
        {
            var host = new GameObject(name, typeof(RectTransform));
            RectTransform rect = (RectTransform)host.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        public static RectTransform Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        public static Image Image(string name, Transform parent, Sprite sprite, Color color, bool sliced = false)
        {
            RectTransform rect = Rect(name, parent);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            if (sliced && sprite != null) image.type = UnityEngine.UI.Image.Type.Sliced;
            image.raycastTarget = false;
            return image;
        }

        public static TextMeshProUGUI Text(string name, Transform parent, string text, TMP_FontAsset font,
            float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.TopLeft)
        {
            RectTransform rect = Rect(name, parent);
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.font = font;
            label.fontSize = size;
            label.color = color;
            label.alignment = align;
            label.raycastTarget = false;
            label.textWrappingMode = TextWrappingModes.Normal;
            return label;
        }

        // Top-left anchored box, the way every label in the HTML dossier is placed.
        public static void At(Component component, float x, float y, float width, float height)
        {
            RectTransform rect = (RectTransform)component.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }

        // Bottom-left anchored box, for the depth rail.
        public static void AtBottom(Component component, float x, float y, float width, float height)
        {
            RectTransform rect = (RectTransform)component.transform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 0f);
            rect.pivot = new Vector2(0f, 0f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }

        public static Image Panel(string name, Transform parent, Color fill, Color border, bool sliced = true)
        {
            Image panel = Image(name, parent, UiSprites.Panel, fill, sliced);
            if (border.a > 0.001f)
            {
                Image frame = Image("Border", panel.transform, UiSprites.PanelBorder, border, sliced);
                Stretch((RectTransform)frame.transform);
            }
            return panel;
        }

        public static TextMeshProUGUI Kicker(Transform parent, string text)
        {
            TextMeshProUGUI kicker = Text("Kicker", parent, text, FontLib.ChakraBold, 13f, Theme.cyan);
            kicker.characterSpacing = 26f;
            return kicker;
        }

        public static TextMeshProUGUI Tab(RectTransform card, string text)
        {
            TextMeshProUGUI tab = Text("Tab", card, text, FontLib.ChakraBold, 12f,
                Theme.Hex(0xFFC24B, 0.85f), TextAlignmentOptions.TopRight);
            tab.characterSpacing = 28f;

            RectTransform rect = (RectTransform)tab.transform;
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-26f, -16f);
            rect.sizeDelta = new Vector2(420f, 18f);
            return tab;
        }

        public static TextMeshProUGUI ColumnHead(RectTransform card, string text, float x)
        {
            TextMeshProUGUI head = Text("ColumnHead", card, text, FontLib.ChakraBold, 13f,
                Theme.Hex(0x7DF5DD, 0.8f));
            head.characterSpacing = 20f;
            At(head, x, -134f, 320f, 18f);
            return head;
        }

        // A full-screen layer: dim backdrop, dossier card, amber strip.
        // Returns the card.
        public static GameObject Screen(Transform parent, string name, float width, float height,
            out RectTransform card)
        {
            RectTransform layer = Rect(name, parent);
            Stretch(layer);

            Image dim = layer.gameObject.AddComponent<Image>();
            dim.sprite = UiSprites.White;
            dim.color = new Color(0.004f, 0.024f, 0.04f, 0.78f);
            dim.raycastTarget = true;

            Image dossier = Image("Dossier", layer, UiSprites.Panel, Theme.Hex(0x04161E, 0.97f), true);
            dossier.raycastTarget = true;

            card = (RectTransform)dossier.transform;
            card.anchorMin = new Vector2(0.5f, 0.5f);
            card.anchorMax = new Vector2(0.5f, 0.5f);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.anchoredPosition = Vector2.zero;
            card.sizeDelta = new Vector2(width, height);

            Image frame = Image("Border", card, UiSprites.PanelBorder, Theme.Hex(0x3DF2CF, 0.35f), true);
            Stretch((RectTransform)frame.transform);

            Image strip = Image("Strip", card, UiSprites.White, Theme.amber);
            At(strip, 24f, 0f, 120f, 5f);

            return layer.gameObject;
        }

        // A button is a layout slot with a Visual inside it: the layout group owns the slot, the hover and press feel owns the Visual, and the two never fight over anchoredPosition.
        // Glow, face, outline and label are all children of that Visual, so the halo can sit behind the face instead of washing over it.
        public static Button Button(string name, Transform parent, string label, ButtonStyle style,
            float fontSize, System.Action onClick, TMP_FontAsset font = null)
        {
            RectTransform rect = Rect(name, parent);

            RectTransform visual = Rect("Visual", rect);
            Stretch(visual);

            Image glow = Image("Glow", visual, UiSprites.Glow,
                new Color(style.Glow.r, style.Glow.g, style.Glow.b, 0f));
            Stretch((RectTransform)glow.transform);
            SetOffsets(glow, -16f, -14f, 16f, 14f);

            Color faceColor = style.Filled
                ? style.Face
                : new Color(style.Face.r, style.Face.g, style.Face.b, 0.001f);

            Image face = Image("Face", visual, UiSprites.Button, faceColor, true);
            Stretch((RectTransform)face.transform);
            face.raycastTarget = true;

            Image outline = null;
            if (!style.Filled)
            {
                outline = Image("Outline", visual, UiSprites.ButtonBorder,
                    new Color(style.Ink.r, style.Ink.g, style.Ink.b, 0.55f), true);
                Stretch((RectTransform)outline.transform);
            }

            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = face;

            // The colour work is ButtonFeel's job, so the Selectable tint stays flat white.
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Color.white;
            colors.pressedColor = Color.white;
            colors.selectedColor = Color.white;
            colors.fadeDuration = 0.1f;
            button.colors = colors;
            if (onClick != null) button.onClick.AddListener(() => onClick());

            // Space is fire, so a clicked button must never keep keyboard focus.
            button.onClick.AddListener(() =>
            {
                var eventSystem = UnityEngine.EventSystems.EventSystem.current;
                if (eventSystem != null) eventSystem.SetSelectedGameObject(null);
            });

            TextMeshProUGUI text = Text("Label", visual, label, font != null ? font : FontLib.Bungee,
                fontSize, style.Ink, TextAlignmentOptions.Center);
            Stretch((RectTransform)text.transform);
            text.characterSpacing = 4f;

            ButtonFeel feel = rect.gameObject.AddComponent<ButtonFeel>();
            feel.Configure(visual, face, outline, glow, style);

            return button;
        }

        // A one-pixel rule, used between control rows.
        // Stretch with an outward margin, used for a halo that has to bleed past its button.
        public static void SetOffsets(Component component, float left, float bottom, float right, float top)
        {
            RectTransform rect = (RectTransform)component.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(right, top);
        }

        public static Image Line(Transform parent, Color color)
        {
            return Image("Line", parent, UiSprites.White, color);
        }

        public static void Fixed(Component component, float width, float height)
        {
            LayoutElement layout = component.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = width;
            layout.minWidth = width;
            layout.preferredHeight = height;
            layout.minHeight = height;
        }
    }
}
