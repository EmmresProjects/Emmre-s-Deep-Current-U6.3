using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // Builds the hull tiles and the paint swatches inside the Diver Bay card,
    // and keeps the preview, the tile highlight and the swatch ring in step.
    // It works with plain data handed over by the presenter, so it never touches the catalog.
    public sealed class CustomizeOptionsView
    {
        const float HullGridX = 400f;
        const float HullColumnStep = 166f;
        const float HullRowStart = -150f;
        const float HullRowStep = 44f;
        const float HullTileWidth = 158f;
        const float HullTileHeight = 40f;
        const int HullColumns = 2;

        const float PaintStartX = 400f;
        const float PaintStep = 42f;
        const float SwatchSize = 34f;
        const float PaintRowY = -364f;
        const float PaintRowStep = 42f;
        const int PaintsPerRow = 7;

        readonly UIManager ui;
        readonly RectTransform card;
        readonly Image preview;
        readonly TextMeshProUGUI previewName;

        Image[] hullBackgrounds = new Image[0];
        TextMeshProUGUI[] hullLabels = new TextMeshProUGUI[0];
        Outline[] paintRings = new Outline[0];
        string[] hullNames = new string[0];
        Sprite[] hullIcons = new Sprite[0];
        Color[] paintColors = new Color[0];
        int selectedHull;
        int selectedPaint;

        public event Action<int> HullSelected;
        public event Action<int> PaintSelected;

        public CustomizeOptionsView(UIManager uiManager, RectTransform parent, Image previewImage)
        {
            ui = uiManager;
            card = parent;
            preview = previewImage;

            Theme theme = ui.Theme;

            var hullLabel = UIWidgets.Text("HullLbl", card, "HULL", FontLib.ChakraBold, 20f, theme.amber);
            UIWidgets.SetTopLeft(hullLabel, HullGridX, -124f, 300f, 26f);

            var paintLabel = UIWidgets.Text("PaintLbl", card, "PAINT", FontLib.ChakraBold, 20f, theme.amber);
            UIWidgets.SetTopLeft(paintLabel, PaintStartX, -336f, 300f, 26f);

            previewName = UIWidgets.Text("PreviewName", card, "", FontLib.ChakraBold, 22f, theme.cyan,
                TextAlignmentOptions.Center);
            UIWidgets.SetTopLeft(previewName, 34f, -356f, 290f, 30f);
        }

        public void SetOptions(string[] names, Sprite[] icons, Color[] paints)
        {
            hullNames = names ?? new string[0];
            hullIcons = icons ?? new Sprite[0];
            paintColors = paints ?? new Color[0];

            hullBackgrounds = new Image[hullNames.Length];
            hullLabels = new TextMeshProUGUI[hullNames.Length];
            paintRings = new Outline[paintColors.Length];

            for (int i = 0; i < hullNames.Length; i++)
                BuildHullTile(i);

            for (int i = 0; i < paintColors.Length; i++)
                BuildPaintSwatch(i);

            RefreshHighlight();
        }

        public void SetSelection(int hullIndex, int paintIndex)
        {
            selectedHull = hullNames.Length > 0 ? Mathf.Clamp(hullIndex, 0, hullNames.Length - 1) : 0;
            selectedPaint = paintColors.Length > 0 ? Mathf.Clamp(paintIndex, 0, paintColors.Length - 1) : 0;
            RefreshHighlight();
        }

        // Draws one prepared look. The hull sprite and the paint arrive ready to use.
        public void ShowPreview(DiverLook look)
        {
            if (look == null) return;

            preview.sprite = look.Hull.Sprite;
            preview.color = look.Paint;
            previewName.text = look.Hull.DisplayName.ToUpperInvariant();
        }

        void BuildHullTile(int index)
        {
            Theme theme = ui.Theme;
            int column = index % HullColumns;
            int row = index / HullColumns;
            float x = HullGridX + column * HullColumnStep;
            float y = HullRowStart - row * HullRowStep;

            var button = new UIBuilder().Panel("Hull" + index, card, ui.Ghost)
                .Kicker("", 16f).Sized(HullTileWidth, HullTileHeight)
                .FinishButton(() => HullSelected?.Invoke(index));
            UIWidgets.SetTopLeft(button, x, y, HullTileWidth, HullTileHeight);

            hullBackgrounds[index] = button.targetGraphic as Image;

            var icon = UIWidgets.Img("Icon", button.transform, hullIcons[index], Color.white);
            icon.preserveAspect = true;
            UIWidgets.SetTopLeft(icon, 4f, -6f, 44f, 28f);

            hullLabels[index] = UIWidgets.Text("Name", button.transform, hullNames[index],
                FontLib.ChakraBold, 14f, theme.ice);
            UIWidgets.SetTopLeft(hullLabels[index], 52f, -8f, 102f, 24f);
        }

        void BuildPaintSwatch(int index)
        {
            int row = index / PaintsPerRow;
            int column = index % PaintsPerRow;
            float x = PaintStartX + column * PaintStep;
            float y = PaintRowY - row * PaintRowStep;

            var swatch = UIWidgets.Img("Paint" + index, card, UIWidgets.WhiteSprite, paintColors[index]);
            swatch.raycastTarget = true;
            UIWidgets.SetTopLeft(swatch, x, y, SwatchSize, SwatchSize);

            var ring = swatch.gameObject.AddComponent<Outline>();
            ring.effectColor = ui.Theme.ice;
            ring.effectDistance = new Vector2(3f, 3f);
            ring.enabled = false;
            paintRings[index] = ring;

            var button = swatch.gameObject.AddComponent<Button>();
            button.targetGraphic = swatch;
            button.onClick.AddListener(() => PaintSelected?.Invoke(index));
        }

        // Marks the chosen hull tile and the chosen paint swatch.
        void RefreshHighlight()
        {
            for (int i = 0; i < hullBackgrounds.Length; i++)
            {
                bool isSelected = i == selectedHull;
                hullBackgrounds[i].color = isSelected ? ui.Theme.cyan : ui.Theme.panel;
                hullLabels[i].color = isSelected ? ui.Theme.abyss : ui.Theme.ice;
            }

            for (int i = 0; i < paintRings.Length; i++)
                paintRings[i].enabled = i == selectedPaint;
        }
    }
}
