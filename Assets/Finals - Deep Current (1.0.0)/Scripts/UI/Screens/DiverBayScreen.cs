using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // Things to remember:
    //  THE DIVER BAY (new feature).
    //  Same dossier language as every other card: DSV-07 tab, amber strip, coral heading.
    //  Left is the live preview, right is the hull registry and the paint locker.
    //  Cards and swatches are built once and re-dressed, never rebuilt, so scrolling a selection never allocates.
    public class DiverBayScreen : IDiverBayView
    {
        public event Action<int, int> SelectionChanged;
        public event Action<int, int> ApplyRequested;
        public event Action ResetRequested;
        public event Action Closed;

        const float HullCardWidth = 178f;
        const float HullCardHeight = 96f;
        const float HullGap = 12f;
        const float PaintSwatch = 44f;
        const float PaintGap = 20f;

        GameObject layer;
        Image preview;
        TextMeshProUGUI previewName;
        TextMeshProUGUI previewPaint;
        TextMeshProUGUI sharedNote;
        TextMeshProUGUI footer;

        Image[] hullFaces;
        TextMeshProUGUI[] hullNames;
        Image[] hullFrames;
        Image[] paintSwatches;
        Image[] paintFrames;

        int hull = -1;
        int paint = -1;

        public GameObject Root { get { return layer; } }
        public int SelectedHull { get { return hull; } }
        public int SelectedPaint { get { return paint; } }
        public string PreviewName { get { return previewName != null ? previewName.text : string.Empty; } }

        public void Build(Transform parent, DiverWardrobe wardrobe)
        {
            RectTransform card;
            layer = Dossier.Screen(parent, "DiverBayScreen", 1060f, 640f, out card);
            Dossier.Tab(card, "DSV-07 // DIVER BAY");

            TextMeshProUGUI kicker = Dossier.Kicker(card, "HULL REGISTRY & PAINT LOCKER");
            Dossier.At(kicker, 40f, -34f, 800f, 20f);

            TextMeshProUGUI head = Dossier.Text("H", card, "DIVER BAY", FontLib.Bungee, 44f,
                Dossier.Theme.coral);
            Dossier.At(head, 36f, -56f, 500f, 56f);

            // ---- Preview.
            Image frame = Dossier.Image("Preview", card, UiSprites.Panel, Theme.Hex(0x020C12, 0.75f), true);
            Dossier.At(frame, 40f, -140f, 380f, 320f);

            Image frameBorder = Dossier.Image("PreviewBorder", frame.transform, UiSprites.PanelBorder,
                Theme.Hex(0x3DF2CF, 0.28f), true);
            Dossier.Stretch((RectTransform)frameBorder.transform);

            preview = Dossier.Image("Hull", frame.transform, null, Color.white);
            preview.preserveAspect = true;
            RectTransform previewRect = (RectTransform)preview.transform;
            previewRect.anchorMin = new Vector2(0.5f, 0.5f);
            previewRect.anchorMax = new Vector2(0.5f, 0.5f);
            previewRect.pivot = new Vector2(0.5f, 0.5f);
            previewRect.anchoredPosition = new Vector2(0f, 24f);
            previewRect.sizeDelta = new Vector2(260f, 190f);

            previewName = Dossier.Text("PreviewName", frame.transform, "CLASSIC", FontLib.Bungee, 24f,
                Dossier.Theme.iceBright, TextAlignmentOptions.Center);
            RectTransform nameRect = (RectTransform)previewName.transform;
            nameRect.anchorMin = new Vector2(0f, 0f);
            nameRect.anchorMax = new Vector2(1f, 0f);
            nameRect.pivot = new Vector2(0.5f, 0f);
            nameRect.anchoredPosition = new Vector2(0f, 52f);
            nameRect.sizeDelta = new Vector2(-24f, 26f);

            previewPaint = Dossier.Text("PreviewPaint", frame.transform, "PAINT \u00B7 REEF", FontLib.ChakraBold, 12f,
                Theme.Hex(0x7DF5DD, 0.8f), TextAlignmentOptions.Center);
            previewPaint.characterSpacing = 18f;
            RectTransform paintRect = (RectTransform)previewPaint.transform;
            paintRect.anchorMin = new Vector2(0f, 0f);
            paintRect.anchorMax = new Vector2(1f, 0f);
            paintRect.pivot = new Vector2(0.5f, 0f);
            paintRect.anchoredPosition = new Vector2(0f, 28f);
            paintRect.sizeDelta = new Vector2(-24f, 18f);

            // ---- Hull registry.
            Dossier.ColumnHead(card, "HULL REGISTRY", 450f);

            hullFaces = new Image[6];
            hullNames = new TextMeshProUGUI[6];
            hullFrames = new Image[6];

            for (int i = 0; i < 6; i++)
            {
                int index = i;
                float x = 450f + (i % 3) * (HullCardWidth + HullGap);
                float y = -166f - (i / 3) * (HullCardHeight + HullGap);

                Image tile = Dossier.Image("Hull" + i, card, UiSprites.Panel, Theme.Hex(0x3DF2CF, 0.05f), true);
                Dossier.At(tile, x, y, HullCardWidth, HullCardHeight);
                tile.raycastTarget = true;

                Image border = Dossier.Image("Border", tile.transform, UiSprites.PanelBorder,
                    Theme.Hex(0x3DF2CF, 0.22f), true);
                Dossier.Stretch((RectTransform)border.transform);
                hullFrames[i] = border;

                hullFaces[i] = Dossier.Image("Face", tile.transform, null, Color.white);
                hullFaces[i].preserveAspect = true;
                RectTransform faceRect = (RectTransform)hullFaces[i].transform;
                faceRect.anchorMin = new Vector2(0.5f, 1f);
                faceRect.anchorMax = new Vector2(0.5f, 1f);
                faceRect.pivot = new Vector2(0.5f, 1f);
                faceRect.anchoredPosition = new Vector2(0f, -10f);
                faceRect.sizeDelta = new Vector2(120f, 58f);

                hullNames[i] = Dossier.Text("Name", tile.transform, "-", FontLib.ChakraBold, 14f,
                    Dossier.Theme.ice, TextAlignmentOptions.Center);
                RectTransform labelRect = (RectTransform)hullNames[i].transform;
                labelRect.anchorMin = new Vector2(0f, 0f);
                labelRect.anchorMax = new Vector2(1f, 0f);
                labelRect.pivot = new Vector2(0.5f, 0f);
                labelRect.anchoredPosition = new Vector2(0f, 8f);
                labelRect.sizeDelta = new Vector2(-12f, 20f);

                Button pick = tile.gameObject.AddComponent<Button>();
                pick.targetGraphic = tile;
                ColorBlock colors = pick.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = new Color(1.1f, 1.1f, 1.1f, 1f);
                colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
                colors.fadeDuration = 0.1f;
                pick.colors = colors;
                pick.onClick.AddListener(() =>
                {
                    hull = index;
                    RaiseSelection();
                });

                // The card lifts and its frame warms, but its face keeps the paint colour it is previewing, so the feel gets a style that never recolours.
                var cardStyle = new ButtonStyle
                {
                    Face = tile.color,
                    Hover = tile.color,
                    Pressed = tile.color,
                    Ink = Dossier.Theme.amber,
                    Glow = Dossier.Theme.cyan,
                    GlowAlpha = 0f,
                    Filled = true
                };
                ButtonFeel cardFeel = tile.gameObject.AddComponent<ButtonFeel>();
                cardFeel.Configure((RectTransform)tile.transform, tile, border, null, cardStyle);

                tile.gameObject.SetActive(i < 3);
            }

            // ---- Paint locker.
            TextMeshProUGUI paintHead = Dossier.Text("PaintHead", card, "PAINT LOCKER", FontLib.ChakraBold, 13f,
                Theme.Hex(0x7DF5DD, 0.8f));
            paintHead.characterSpacing = 20f;
            Dossier.At(paintHead, 450f, -382f, 320f, 18f);

            paintSwatches = new Image[6];
            paintFrames = new Image[6];

            for (int i = 0; i < 6; i++)
            {
                int index = i;
                float x = 452f + i * (PaintSwatch + PaintGap);

                Image swatch = Dossier.Image("Paint" + i, card, UiSprites.White, Color.white);
                Dossier.At(swatch, x, -410f, PaintSwatch, PaintSwatch);
                swatch.raycastTarget = true;
                paintSwatches[i] = swatch;

                Image border = Dossier.Image("Border", swatch.transform, UiSprites.ButtonBorder,
                    Theme.Hex(0x3DF2CF, 0.35f), true);
                Dossier.Stretch((RectTransform)border.transform);
                paintFrames[i] = border;

                Button pick = swatch.gameObject.AddComponent<Button>();
                pick.targetGraphic = swatch;
                ColorBlock colors = pick.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
                colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
                colors.fadeDuration = 0.1f;
                pick.colors = colors;
                pick.onClick.AddListener(() =>
                {
                    paint = index;
                    RaiseSelection();
                });

                var swatchStyle = new ButtonStyle
                {
                    Face = Color.clear,
                    Hover = Color.clear,
                    Pressed = Color.clear,
                    Ink = Dossier.Theme.cyan,
                    Glow = Dossier.Theme.cyan,
                    GlowAlpha = 0f,
                    Filled = false
                };
                ButtonFeel swatchFeel = swatch.gameObject.AddComponent<ButtonFeel>();
                swatchFeel.Configure((RectTransform)swatch.transform, null, border, null, swatchStyle);

                swatch.gameObject.SetActive(i < 3);
            }

            // ---- Actions.
            Button apply = Dossier.Button("ApplyBtn", card, ">> APPLY & DIVE",
                ButtonStyle.Primary(Dossier.Theme), 19f, () => RaiseApply());
            Dossier.At(apply, 40f, -494f, 300f, 52f);

            Button back = Dossier.Button("BackBtn", card, "BACK", ButtonStyle.Ghost(Dossier.Theme), 18f,
                () => RaiseClosed());
            Dossier.At(back, 356f, -494f, 180f, 52f);

            Button reset = Dossier.Button("ResetBtn", card, "RESET", ButtonStyle.Ghost(Dossier.Theme), 18f,
                () => { if (ResetRequested != null) ResetRequested(); });
            Dossier.At(reset, 552f, -494f, 180f, 52f);

            sharedNote = Dossier.Text("Shared", card, string.Empty, FontLib.Chakra, 12f,
                Theme.Hex(0xD9F6F0, 0.5f));
            Dossier.At(sharedNote, 40f, -560f, 700f, 40f);

            footer = Dossier.Text("Foot", card, BuildInfo.Footer, FontLib.Chakra, 11f,
                Theme.Hex(0xD9F6F0, 0.3f));
            footer.characterSpacing = 20f;
            Dossier.At(footer, 40f, -600f, 900f, 18f);
        }

        void RaiseSelection()
        {
            if (SelectionChanged != null) SelectionChanged(hull, paint);
        }

        void RaiseApply()
        {
            if (ApplyRequested != null) ApplyRequested(hull, paint);
        }

        void RaiseClosed()
        {
            if (Closed != null) Closed();
        }

        public void Show(DiverBayModel bayModel)
        {
            if (bayModel == null) return;

            hull = Mathf.Clamp(bayModel.HullIndex, 0, Mathf.Max(0, bayModel.HullCount - 1));
            paint = Mathf.Clamp(bayModel.PaintIndex, 0, Mathf.Max(0, bayModel.PaintCount - 1));

            if (layer != null) layer.SetActive(true);
            if (preview == null) return;

            preview.sprite = bayModel.SelectedSprite;
            preview.color = bayModel.SelectedTint;
            previewName.text = bayModel.SelectedHullName;
            previewPaint.text = "PAINT \u00B7 " + bayModel.SelectedPaintName;

            for (int i = 0; i < hullFaces.Length; i++)
            {
                bool exists = i < bayModel.HullCount;
                hullFaces[i].transform.parent.gameObject.SetActive(exists);
                if (!exists) continue;

                hullFaces[i].sprite = bayModel.HullSprites[i];
                hullFaces[i].color = bayModel.PaintTints[paint];
                hullNames[i].text = bayModel.HullNames[i];
                hullNames[i].color = i == hull ? Dossier.Theme.amber : Dossier.Theme.ice;
                hullFrames[i].color = i == hull
                    ? Dossier.Theme.amber
                    : Theme.Hex(0x3DF2CF, 0.22f);
            }

            for (int i = 0; i < paintSwatches.Length; i++)
            {
                bool exists = i < bayModel.PaintCount;
                paintSwatches[i].gameObject.SetActive(exists);
                if (!exists) continue;

                paintSwatches[i].color = bayModel.PaintTints[i];
                paintFrames[i].color = i == paint
                    ? Dossier.Theme.amber
                    : Theme.Hex(0x3DF2CF, 0.35f);
            }

            if (sharedNote != null)
            {
                sharedNote.text = bayModel.HullCount + " hull classes \u00B7 one shared mesh each, built on first " +
                    "use \u00B7 the paint is the only thing that changes per dive.";
            }
        }

        public void Hide()
        {
            if (layer != null) layer.SetActive(false);
        }
    }
}
