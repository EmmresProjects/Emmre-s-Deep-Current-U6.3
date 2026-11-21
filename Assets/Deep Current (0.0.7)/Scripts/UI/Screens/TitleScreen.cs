using System;
using UnityEngine;
using TMPro;

namespace DeepCurrent
{
    // The start screen. It draws the title card, the controls, the best score,
    // and the three buttons that lead into the game.
    // The buttons only raise events. TitlePresenter holds the flow and decides what each one means.
    public class TitleScreen : ITitleView
    {
        readonly GameObject root;
        readonly TextMeshProUGUI bestLine;

        public event Action DiveRequested;
        public event Action CustomizeRequested;
        public event Action QuitRequested;

        public TitleScreen(UIManager ui, RectTransform layer)
        {
            root = layer.gameObject;
            Theme theme = ui.Theme;

            UIWidgets.Dimmer(layer);
            RectTransform card = UIWidgets.Dossier(layer, theme.panel, 760f, 520f);

            var logo = UIWidgets.Text("Logo", card, "DEEP CURRENT", FontLib.Bungee, 50f, theme.cyan);
            UIWidgets.SetTopLeft(logo, 30f, -26f, 700f, 68f);

            var tag = UIWidgets.Text("Tag", card,
                "v" + BuildInfo.Version + " - Pick a hull and a paint in Diver Bay.",
                FontLib.Chakra, 22f, theme.ice);
            UIWidgets.SetTopLeft(tag, 34f, -108f, 692f, 32f);

            var controls = UIWidgets.Text("Controls", card,
                "Move: WASD / Arrow keys\nAim: Mouse\nShoot: Left click / Space / J\nPause: P / Esc\nStart or retry: Enter",
                FontLib.Chakra, 24f, theme.ice);
            UIWidgets.SetTopLeft(controls, 34f, -152f, 692f, 158f);

            var dive = new UIBuilder().Panel("DiveBtn", card, ui.Primary)
                .Kicker("DIVE", 24f).Sized(220f, 58f)
                .FinishButton(() => DiveRequested?.Invoke());
            UIWidgets.SetTopLeft(dive, 34f, -330f, 220f, 58f);

            var diverBay = new UIBuilder().Panel("CustomizeBtn", card, ui.Ghost)
                .Kicker("DIVER BAY", 24f).Sized(250f, 58f)
                .FinishButton(() => CustomizeRequested?.Invoke());
            UIWidgets.SetTopLeft(diverBay, 272f, -330f, 250f, 58f);

            var quit = new UIBuilder().Panel("QuitBtn", card, ui.Exit)
                .Kicker("QUIT", 24f).Sized(180f, 58f)
                .FinishButton(() => QuitRequested?.Invoke());
            UIWidgets.SetTopLeft(quit, 540f, -330f, 180f, 58f);

            bestLine = UIWidgets.Text("BestChip", card, "BEST SCORE 0", FontLib.ChakraBold, 22f, theme.amber);
            UIWidgets.SetTopLeft(bestLine, 34f, -452f, 692f, 32f);
        }

        public void Show(int bestScore)
        {
            root.SetActive(true);
            bestLine.text = "BEST SCORE " + bestScore.ToString("N0");
        }

        public void Hide() => root.SetActive(false);
    }
}
