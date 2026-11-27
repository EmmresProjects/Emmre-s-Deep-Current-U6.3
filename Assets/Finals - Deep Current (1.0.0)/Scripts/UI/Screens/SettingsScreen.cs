using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // Things to remember:
    //  The config dossier: one row for the sound, the local-progress note, and APPLY & CLOSE.
    //  The toggle reads the audio director rather than keeping a flag of its own, so the HUD chip, the M key and this row always show the same state.
    public class SettingsScreen
    {
        GameObject layer;
        Button soundToggle;
        TextMeshProUGUI soundLabel;

        public GameObject Root { get { return layer; } }
        public string SoundText { get { return soundLabel != null ? soundLabel.text : string.Empty; } }

        public void Build(Transform parent, System.Action close, System.Action toggleSound)
        {
            RectTransform card;
            layer = Dossier.Screen(parent, "SettingsScreen", 720f, 420f, out card);
            Dossier.Tab(card, "DSV-07 // CONFIG");

            TextMeshProUGUI kicker = Dossier.Kicker(card, "SYSTEM PREFERENCES");
            Dossier.At(kicker, 40f, -34f, 500f, 20f);

            TextMeshProUGUI head = Dossier.Text("H", card, "SETTINGS", FontLib.Bungee, 44f,
                Dossier.Theme.coral);
            Dossier.At(head, 36f, -56f, 500f, 56f);

            Image row = Dossier.Image("Row", card, UiSprites.Panel, Theme.Hex(0x3DF2CF, 0.05f), true);
            Dossier.At(row, 40f, -150f, 640f, 96f);

            Image rowBorder = Dossier.Image("RowBorder", row.transform, UiSprites.PanelBorder,
                Theme.Hex(0x3DF2CF, 0.22f), true);
            Dossier.Stretch((RectTransform)rowBorder.transform);

            TextMeshProUGUI title = Dossier.Text("T1", row.transform, "SOUND EFFECTS", FontLib.ChakraBold, 17f,
                Dossier.Theme.amber);
            Dossier.At(title, 22f, -18f, 340f, 24f);

            TextMeshProUGUI note = Dossier.Text("T2", row.transform, "Abyssal combat audio & weapon feedback.",
                FontLib.Chakra, 13f, Theme.Hex(0xD9F6F0, 0.75f));
            Dossier.At(note, 22f, -46f, 380f, 40f);

            soundToggle = Dossier.Button("SoundToggle", row.transform, "ON", ButtonStyle.Ghost(Dossier.Theme),
                17f, toggleSound);
            RectTransform toggleRect = (RectTransform)soundToggle.transform;
            toggleRect.anchorMin = new Vector2(1f, 0.5f);
            toggleRect.anchorMax = new Vector2(1f, 0.5f);
            toggleRect.pivot = new Vector2(1f, 0.5f);
            toggleRect.anchoredPosition = new Vector2(-20f, 0f);
            toggleRect.sizeDelta = new Vector2(150f, 52f);
            soundLabel = soundToggle.GetComponentInChildren<TextMeshProUGUI>();

            TextMeshProUGUI pcNote = Dossier.Text("Note", card,
                "PC BUILD: keyboard & mouse only. Progress (best salvage) is stored locally.",
                FontLib.Chakra, 12f, Theme.Hex(0xD9F6F0, 0.5f));
            Dossier.At(pcNote, 42f, -262f, 620f, 40f);

            Button closeButton = Dossier.Button("CloseBtn", card, "APPLY & CLOSE",
                ButtonStyle.Primary(Dossier.Theme), 18f, close);
            Dossier.At(closeButton, 40f, -330f, 300f, 52f);
        }

        public void Refresh(bool muted)
        {
            if (soundLabel != null) soundLabel.text = muted ? "OFF" : "ON";
        }

        public void Show(bool isOn)
        {
            if (layer != null) layer.SetActive(isOn);
        }
    }
}
