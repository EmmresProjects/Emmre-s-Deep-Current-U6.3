using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // Things to remember:
    //  The title dossier, geometry and copy unchanged from the HTML build: the DSV-07 tab, the amber strip, the DEEP*CURRENT* logo, the tag line, DIVE plus the three dossiers, the best-salvage chip, the controls table, and the version footer.
    //  The one addition is the DIVER BAY call to action under the controls, because the bay is the new feature and the title is where you would look for it.
    public class TitleScreen : ITitleView
    {
        public event Action DiveRequested;
        public event Action BayRequested;
        public event Action BriefingRequested;
        public event Action SettingsRequested;
        public event Action AboutRequested;
        public event Action QuitRequested;

        GameObject layer;
        TextMeshProUGUI bestChip;

        public GameObject Root { get { return layer; } }
        public string BestChipText { get { return bestChip != null ? bestChip.text : string.Empty; } }

        public void Build(Transform parent)
        {
            RectTransform card;
            layer = Dossier.Screen(parent, "TitleScreen", 1060f, 640f, out card);
            Dossier.Tab(card, "DSV-07 // \u201CMANTIS\u201D");

            TextMeshProUGUI kicker = Dossier.Kicker(card, "HYDRONAULT COMBAT PROTOCOL // SECTOR 9 TRENCH");
            Dossier.At(kicker, 40f, -34f, 800f, 20f);

            TextMeshProUGUI logo = Dossier.Text("Logo", card, "DEEP<color=#3DF2CF>CURRENT</color>",
                FontLib.Bungee, 76f, Dossier.Theme.iceBright);
            Dossier.At(logo, 36f, -56f, 900f, 92f);

            TextMeshProUGUI tag = Dossier.Text("Tag", card,
                "The salvage beacon died at <color=#FFC24B>3,000 m</color>. Something down here ate it. " +
                "Pilot the last submersible into the trench, burn through the abyssal swarm, and keep your " +
                "hull in one piece. <color=#FFC24B>Every wave dives deeper.</color>",
                FontLib.Chakra, 17f, Theme.Hex(0xD9F6F0, 0.8f));
            tag.lineSpacing = 8f;
            Dossier.At(tag, 40f, -160f, 560f, 150f);

            RectTransform buttons = Dossier.Rect("BtnRow", card);
            Dossier.At(buttons, 40f, -320f, 560f, 130f);

            GridLayoutGroup grid = buttons.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(258f, 52f);
            grid.spacing = new Vector2(14f, 14f);

            Dossier.Button("DiveBtn", buttons, ">> DIVE", ButtonStyle.Primary(Dossier.Theme), 22f,
                () => Raise(DiveRequested));
            Dossier.Button("BriefBtn", buttons, "BRIEFING", ButtonStyle.Ghost(Dossier.Theme), 19f,
                () => Raise(BriefingRequested));
            Dossier.Button("SettingsBtn", buttons, "SETTINGS", ButtonStyle.Ghost(Dossier.Theme), 19f,
                () => Raise(SettingsRequested));
            Dossier.Button("AboutBtn", buttons, "ABOUT", ButtonStyle.Ghost(Dossier.Theme), 19f,
                () => Raise(AboutRequested));

            bestChip = Dossier.Text("BestChip", card, "BEST SALVAGE   0", FontLib.ChakraBold, 14f,
                Dossier.Theme.amber);
            bestChip.characterSpacing = 18f;
            Dossier.At(bestChip, 42f, -474f, 560f, 26f);

            TextMeshProUGUI foot = Dossier.Text("Foot", card, BuildInfo.Footer, FontLib.Chakra, 11f,
                Theme.Hex(0xD9F6F0, 0.35f));
            foot.characterSpacing = 20f;
            Dossier.At(foot, 40f, -596f, 900f, 18f);

            TextMeshProUGUI controlsHead = Dossier.Text("CtlHead", card, "CONTROLS", FontLib.ChakraBold, 13f,
                Theme.Hex(0x7DF5DD, 0.8f));
            controlsHead.characterSpacing = 20f;
            Dossier.At(controlsHead, 660f, -170f, 300f, 18f);

            string[,] controls =
            {
                { "Maneuver", "W A S D / ARROWS" },
                { "Aim", "MOUSE" },
                { "Fire", "HOLD LMB / SPACE" },
                { "Pause", "P / ESC" },
                { "Mute", "M" },
                { "Dive / Re-dive", "ENTER" }
            };

            for (int i = 0; i < controls.GetLength(0); i++)
            {
                float y = -198f - i * 34f;

                TextMeshProUGUI label = Dossier.Text("CtlL" + i, card, controls[i, 0], FontLib.Chakra, 15f,
                    Theme.Hex(0xD9F6F0, 0.82f));
                Dossier.At(label, 660f, y, 170f, 22f);

                TextMeshProUGUI key = Dossier.Text("CtlR" + i, card, controls[i, 1], FontLib.ChakraBold, 13f,
                    Dossier.Theme.cyan, TextAlignmentOptions.TopRight);
                Dossier.At(key, 810f, y, 210f, 22f);

                Image line = Dossier.Line(card, Theme.Hex(0x3DF2CF, 0.16f));
                Dossier.At(line, 660f, y - 26f, 360f, 1f);
            }

            // The bay: the new feature, in the same column, in the same language.
            TextMeshProUGUI bayHead = Dossier.Text("BayHead", card, "PERSONALISE YOUR DIVE", FontLib.ChakraBold,
                13f, Theme.Hex(0x7DF5DD, 0.8f));
            bayHead.characterSpacing = 20f;
            Dossier.At(bayHead, 660f, -414f, 360f, 18f);

            Button bay = Dossier.Button("BayBtn", card, ">> DIVER BAY", ButtonStyle.Ghost(Dossier.Theme), 17f,
                () => Raise(BayRequested));
            Dossier.At(bay, 660f, -438f, 222f, 48f);

            TextMeshProUGUI bayNote = Dossier.Text("BayNote", card,
                "Six hulls, six paints. Flyweighted to one mesh per class.",
                FontLib.Chakra, 12f, Theme.Hex(0xD9F6F0, 0.45f));
            Dossier.At(bayNote, 660f, -494f, 360f, 34f);

            Button quit = Dossier.Button("QuitBtn", card, "QUIT", ButtonStyle.Exit(Dossier.Theme), 15f,
                () => Raise(QuitRequested));
            Dossier.At(quit, 896f, -438f, 124f, 48f);
        }

        static void Raise(Action action)
        {
            if (action != null) action();
        }

        public void Show(int bestSalvage)
        {
            if (layer != null) layer.SetActive(true);
            if (bestChip != null) bestChip.text = "BEST SALVAGE   " + bestSalvage.ToString("N0");
        }

        public void Hide()
        {
            if (layer != null) layer.SetActive(false);
        }
    }
}
