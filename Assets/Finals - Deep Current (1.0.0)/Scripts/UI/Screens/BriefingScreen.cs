using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // Things to remember:
    //  The three-column intel dossier: threat table, capsule table, combat doctrine.
    //  Every string is the HTML copy, including the salvage values, so the briefing and the enemy flyweights can never disagree about what a Leviathan Shard is worth.
    public class BriefingScreen
    {
        GameObject layer;

        public GameObject Root { get { return layer; } }

        public void Build(Transform parent, System.Action close)
        {
            RectTransform card;
            layer = Dossier.Screen(parent, "BriefingScreen", 1100f, 620f, out card);
            Dossier.Tab(card, "DSV-07 // TRENCH INTEL");

            TextMeshProUGUI kicker = Dossier.Kicker(card, "HYDRONAULT BRIEFING & COMBAT SYSTEMS");
            Dossier.At(kicker, 40f, -34f, 800f, 20f);

            TextMeshProUGUI head = Dossier.Text("H", card, "BRIEFING", FontLib.Bungee, 44f,
                Dossier.Theme.coral);
            Dossier.At(head, 36f, -56f, 500f, 56f);

            Dossier.ColumnHead(card, "THREAT INTEL", 40f);

            string[][] threats =
            {
                new[] { "FF8A5C", "DRIFT MINE", "Proximity bloom. Do not touch.", "40" },
                new[] { "3DF2CF", "ANGLER DRONE", "Homing bite, follows the light.", "80" },
                new[] { "9DFF8A", "INK SPITTER", "Keeps range, spits hot bolts.", "120" },
                new[] { "FFC24B", "LEVIATHAN SHARD", "Radial volleys. Bring the spread.", "400" }
            };

            for (int i = 0; i < threats.Length; i++)
            {
                float y = -168f - i * 62f;

                Image dot = Dossier.Image("Dot", card, UiSprites.White,
                    Theme.Hex(int.Parse(threats[i][0], System.Globalization.NumberStyles.HexNumber)));
                Dossier.At(dot, 42f, y - 4f, 11f, 11f);
                dot.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);

                TextMeshProUGUI name = Dossier.Text("Nm", card, threats[i][1], FontLib.ChakraBold, 14f,
                    Dossier.Theme.ice);
                Dossier.At(name, 66f, y, 190f, 20f);

                TextMeshProUGUI note = Dossier.Text("Ds", card, threats[i][2], FontLib.Chakra, 13f,
                    Theme.Hex(0xD9F6F0, 0.6f));
                Dossier.At(note, 66f, y - 22f, 260f, 34f);

                TextMeshProUGUI points = Dossier.Text("Pt", card, threats[i][3], FontLib.Bungee, 14f,
                    Dossier.Theme.amber, TextAlignmentOptions.TopRight);
                Dossier.At(points, 268f, y, 60f, 20f);
            }

            Dossier.ColumnHead(card, "SALVAGE CAPSULES", 400f);

            string[][] capsules =
            {
                new[] { "+ HULL", "Welds 35 integrity back on." },
                new[] { "S SHIELD", "6s of untouchable sonar skin." },
                new[] { "R RAPID", "Fire rate \u00D72.2 for 7s." },
                new[] { "W WIDE", "Triple-bolt spread for 7s." }
            };

            for (int i = 0; i < capsules.Length; i++)
            {
                float y = -168f - i * 62f;

                Image dot = Dossier.Image("CDot", card, UiSprites.White, Dossier.Theme.amber);
                Dossier.At(dot, 402f, y - 4f, 11f, 11f);
                dot.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);

                TextMeshProUGUI name = Dossier.Text("CNm", card, capsules[i][0], FontLib.ChakraBold, 14f,
                    Dossier.Theme.ice);
                Dossier.At(name, 426f, y, 150f, 20f);

                TextMeshProUGUI note = Dossier.Text("CDs", card, capsules[i][1], FontLib.Chakra, 13f,
                    Theme.Hex(0xD9F6F0, 0.6f));
                Dossier.At(note, 426f, y - 22f, 280f, 34f);
            }

            Dossier.ColumnHead(card, "COMBAT DOCTRINE", 760f);

            string[][] tips =
            {
                new[] { "COMBO", "Chain kills within 4s, up to \u00D730 salvage." },
                new[] { "MOTES", "Glowing motes are +15 salvage. Vacuum them." },
                new[] { "TELEGRAPHS", "Dashed rings mark inbound contacts." },
                new[] { "DEPTH", "Every wave dives deeper. It only gets worse." }
            };

            for (int i = 0; i < tips.Length; i++)
            {
                float y = -168f - i * 62f;

                TextMeshProUGUI name = Dossier.Text("TNm", card, tips[i][0], FontLib.ChakraBold, 14f,
                    Dossier.Theme.cyan);
                Dossier.At(name, 762f, y, 150f, 20f);

                TextMeshProUGUI note = Dossier.Text("TDs", card, tips[i][1], FontLib.Chakra, 13f,
                    Theme.Hex(0xD9F6F0, 0.6f));
                Dossier.At(note, 762f, y - 22f, 300f, 34f);
            }

            Button closeButton = Dossier.Button("CloseBtn", card, "CLOSE", ButtonStyle.Primary(Dossier.Theme),
                19f, close);
            Dossier.At(closeButton, 40f, -540f, 220f, 52f);
        }

        public void Show(bool isOn)
        {
            if (layer != null) layer.SetActive(isOn);
        }
    }
}
