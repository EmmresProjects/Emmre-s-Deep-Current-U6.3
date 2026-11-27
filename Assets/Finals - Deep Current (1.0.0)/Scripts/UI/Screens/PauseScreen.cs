using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // Things to remember:
    //  The pause card: RESUME, RESTART, SETTINGS, sound, exit to title, quit.
    //  Resume is the primary because the HTML page made it the primary, and the two exits are coral because leaving is the one thing that costs you the dive.
    public class PauseScreen
    {
        GameObject layer;
        TextMeshProUGUI soundLabel;

        public GameObject Root { get { return layer; } }
        public string SoundText { get { return soundLabel != null ? soundLabel.text : string.Empty; } }

        public void Build(Transform parent, System.Action resume, System.Action restart,
            System.Action settings, System.Action toggleSound, System.Action toTitle, System.Action quit)
        {
            RectTransform card;
            layer = Dossier.Screen(parent, "PauseScreen", 620f, 420f, out card);

            TextMeshProUGUI kicker = Dossier.Kicker(card, "DSV-07 STATUS");
            Dossier.At(kicker, 40f, -34f, 400f, 20f);

            TextMeshProUGUI head = Dossier.Text("H", card, "SYSTEMS <color=#3DF2CF>HELD</color>",
                FontLib.Bungee, 46f, Dossier.Theme.iceBright);
            Dossier.At(head, 36f, -58f, 540f, 60f);

            TextMeshProUGUI tag = Dossier.Text("Tag", card, "Reactor idle. The trench waits for no one.",
                FontLib.Chakra, 16f, Theme.Hex(0xD9F6F0, 0.8f));
            Dossier.At(tag, 40f, -128f, 520f, 26f);

            RectTransform buttons = Dossier.Rect("Btns", card);
            Dossier.At(buttons, 40f, -180f, 540f, 190f);

            GridLayoutGroup grid = buttons.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(258f, 52f);
            grid.spacing = new Vector2(14f, 14f);

            Dossier.Button("ResumeBtn", buttons, "RESUME", ButtonStyle.Primary(Dossier.Theme), 19f, resume);
            Dossier.Button("RestartBtn", buttons, "RESTART", ButtonStyle.Ghost(Dossier.Theme), 18f, restart);
            Dossier.Button("SettingsBtn", buttons, "SETTINGS", ButtonStyle.Ghost(Dossier.Theme), 18f, settings);

            Button sound = Dossier.Button("MuteBtn", buttons, "SOUND: ON", ButtonStyle.Ghost(Dossier.Theme),
                18f, toggleSound);
            soundLabel = sound.GetComponentInChildren<TextMeshProUGUI>();

            Dossier.Button("ExitBtn", buttons, "X EXIT TO TITLE", ButtonStyle.Exit(Dossier.Theme), 15f, toTitle);
            Dossier.Button("QuitBtn", buttons, "QUIT GAME", ButtonStyle.Exit(Dossier.Theme), 15f, quit);
        }

        public void Refresh(bool muted)
        {
            if (soundLabel != null) soundLabel.text = muted ? "SOUND: OFF" : "SOUND: ON";
        }

        public void Show(bool isOn)
        {
            if (layer != null) layer.SetActive(isOn);
        }
    }
}
