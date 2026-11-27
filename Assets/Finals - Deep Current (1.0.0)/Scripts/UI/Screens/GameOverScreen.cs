using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // Things to remember:
    //  The telemetry card: NEW RECORD badge, SIGNAL LOST, the four stat boxes, RE-DIVE and X EXIT, and the ENTER hint the over state listens for.
    //  The verdict line changes with the run: a record haul, or the depth the hull gave out at.
    public class GameOverScreen
    {
        GameObject layer;
        GameObject recordBadge;
        TextMeshProUGUI verdict;
        TextMeshProUGUI finalScore;
        TextMeshProUGUI finalWave;
        TextMeshProUGUI finalKills;
        TextMeshProUGUI finalDepth;
        TextMeshProUGUI telemetry;

        public GameObject Root { get { return layer; } }
        public bool RecordShown { get { return recordBadge != null && recordBadge.activeSelf; } }
        public string VerdictText { get { return verdict != null ? verdict.text : string.Empty; } }
        public string ScoreText { get { return finalScore != null ? finalScore.text : string.Empty; } }
        public string DepthText { get { return finalDepth != null ? finalDepth.text : string.Empty; } }

        public void Build(Transform parent, System.Action again, System.Action toTitle)
        {
            RectTransform card;
            layer = Dossier.Screen(parent, "OverScreen", 720f, 560f, out card);

            TextMeshProUGUI kicker = Dossier.Kicker(card, "TELEMETRY RECOVERED");
            Dossier.At(kicker, 40f, -34f, 500f, 20f);

            Image badge = Dossier.Image("RecordBadge", card, UiSprites.Button, Dossier.Theme.amber, true);
            Dossier.At(badge, 40f, -60f, 200f, 34f);
            recordBadge = badge.gameObject;

            TextMeshProUGUI badgeText = Dossier.Text("BadgeTxt", badge.transform, "NEW RECORD",
                FontLib.Bungee, 14f, Dossier.Theme.onAmber, TextAlignmentOptions.Center);
            Dossier.Stretch((RectTransform)badgeText.transform);

            TextMeshProUGUI head = Dossier.Text("H", card, "SIGNAL LOST", FontLib.Bungee, 54f,
                Dossier.Theme.coral);
            Dossier.At(head, 36f, -100f, 640f, 66f);

            verdict = Dossier.Text("OverLine", card, "The trench keeps what it takes.", FontLib.Chakra, 16f,
                Theme.Hex(0xD9F6F0, 0.8f));
            Dossier.At(verdict, 40f, -178f, 640f, 44f);

            string[] labels = { "SALVAGE", "WAVE", "KILLS", "DEPTH" };
            for (int i = 0; i < labels.Length; i++)
            {
                Image stat = Dossier.Image("Stat" + i, card, UiSprites.Panel, Theme.Hex(0x020C12, 0.7f), true);
                Dossier.At(stat, 40f + i * 162f, -234f, 150f, 84f);

                Image border = Dossier.Image("SBorder", stat.transform, UiSprites.PanelBorder,
                    Theme.Hex(0x3DF2CF, 0.22f), true);
                Dossier.Stretch((RectTransform)border.transform);

                TextMeshProUGUI label = Dossier.Text("L", stat.transform, labels[i], FontLib.ChakraBold, 11f,
                    Theme.Hex(0x7DF5DD, 0.75f));
                label.characterSpacing = 20f;
                Dossier.At(label, 14f, -12f, 130f, 16f);

                TextMeshProUGUI value = Dossier.Text("V", stat.transform, "0", FontLib.Bungee, 22f,
                    Dossier.Theme.iceBright);
                Dossier.At(value, 14f, -34f, 130f, 34f);

                if (i == 0) finalScore = value;
                else if (i == 1) finalWave = value;
                else if (i == 2) finalKills = value;
                else finalDepth = value;
            }

            Button reDive = Dossier.Button("AgainBtn", card, ">> RE-DIVE", ButtonStyle.Primary(Dossier.Theme),
                20f, again);
            Dossier.At(reDive, 40f, -352f, 260f, 54f);

            Button exit = Dossier.Button("ExitBtn", card, "X EXIT", ButtonStyle.Exit(Dossier.Theme), 18f, toTitle);
            Dossier.At(exit, 318f, -352f, 180f, 54f);

            TextMeshProUGUI foot = Dossier.Text("Foot", card, "PRESS  ENTER  TO DIVE AGAIN",
                FontLib.ChakraBold, 12f, Theme.Hex(0xD9F6F0, 0.45f));
            foot.characterSpacing = 22f;
            Dossier.At(foot, 40f, -432f, 500f, 18f);

            telemetry = Dossier.Text("Telemetry", card, string.Empty, FontLib.Chakra, 12f,
                Theme.Hex(0xD9F6F0, 0.35f));
            telemetry.characterSpacing = 12f;
            Dossier.At(telemetry, 40f, -458f, 640f, 20f);
        }

        public void Show(int score, int wave, int kills, int depth, int best, bool isRecord, string summary)
        {
            if (layer != null) layer.SetActive(true);

            if (finalScore != null) finalScore.text = score.ToString("N0");
            if (finalWave != null) finalWave.text = wave.ToString();
            if (finalKills != null) finalKills.text = kills.ToString();
            if (finalDepth != null) finalDepth.text = depth.ToString("N0") + " M";
            if (recordBadge != null) recordBadge.SetActive(isRecord);
            if (telemetry != null) telemetry.text = summary;

            if (verdict != null)
            {
                verdict.text = isRecord
                    ? "A record haul dragged back from the dark. The trench will remember you."
                    : "Hull breach at " + depth.ToString("N0") + " m. Beacon silent.";
            }
        }

        public void Hide()
        {
            if (layer != null) layer.SetActive(false);
        }
    }
}
