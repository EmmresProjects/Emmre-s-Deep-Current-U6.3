using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // Things to remember:
    //  The dossier about page: mission, what was learned, the credit card for Emmanuel (Emmre), and the two live links (studio page, support mail).
    //  The links are the shipped ones from BuildInfo, so renaming the studio happens once.
    public class AboutScreen
    {
        GameObject layer;

        public GameObject Root { get { return layer; } }

        public void Build(Transform parent, System.Action close)
        {
            RectTransform card;
            layer = Dossier.Screen(parent, "AboutScreen", 960f, 600f, out card);
            Dossier.Tab(card, "DSV-07 // DOSSIER");

            TextMeshProUGUI kicker = Dossier.Kicker(card, "PROJECT OVERVIEW & CREDITS");
            Dossier.At(kicker, 40f, -34f, 600f, 20f);

            TextMeshProUGUI head = Dossier.Text("H", card, "ABOUT", FontLib.Bungee, 44f,
                Dossier.Theme.coral);
            Dossier.At(head, 36f, -56f, 500f, 56f);

            Dossier.ColumnHead(card, "PROJECT MISSION", 40f);

            TextMeshProUGUI mission = Dossier.Text("M1b", card,
                "<b>DEEPCURRENT</b> is a personal project experimenting with control mechanics. " +
                "Originally a mobile twin-stick prototype, now converted to a native Unity PC build.",
                FontLib.Chakra, 15f, Theme.Hex(0xD9F6F0, 0.9f));
            mission.lineSpacing = 8f;
            Dossier.At(mission, 40f, -160f, 480f, 110f);

            TextMeshProUGUI learnedHead = Dossier.Text("M2h", card, "WHAT WE DID & LEARNED",
                FontLib.ChakraBold, 13f, Theme.Hex(0x7DF5DD, 0.8f));
            learnedHead.characterSpacing = 20f;
            Dossier.At(learnedHead, 40f, -280f, 400f, 18f);

            TextMeshProUGUI learned = Dossier.Text("M2b", card,
                "We tested twin-stick controls where aiming automatically fires. Clear visual hints " +
                "and responsive controls make combat feel smooth, precise and comfortable. The same " +
                "tuning carries into this PC version with mouse aim and hold-to-fire.",
                FontLib.Chakra, 15f, Theme.Hex(0xD9F6F0, 0.85f));
            learned.lineSpacing = 8f;
            Dossier.At(learned, 40f, -306f, 480f, 140f);

            Image credit = Dossier.Image("DevCard", card, UiSprites.Panel, Theme.Hex(0x3DF2CF, 0.06f), true);
            Dossier.At(credit, 570f, -134f, 350f, 130f);

            Image creditBorder = Dossier.Image("CardBorder", credit.transform, UiSprites.PanelBorder,
                Theme.Hex(0x3DF2CF, 0.25f), true);
            Dossier.Stretch((RectTransform)creditBorder.transform);

            TextMeshProUGUI createdBy = Dossier.Text("C1", credit.transform, "CREATED BY",
                FontLib.ChakraBold, 11f, Dossier.Theme.cyan);
            createdBy.characterSpacing = 26f;
            Dossier.At(createdBy, 20f, -16f, 300f, 16f);

            TextMeshProUGUI author = Dossier.Text("C2", credit.transform, "Emmanuel (Emmre)",
                FontLib.ChakraBold, 19f, Dossier.Theme.amber);
            Dossier.At(author, 20f, -40f, 300f, 26f);

            TextMeshProUGUI role = Dossier.Text("C3", credit.transform,
                "Game Design \u00B7 Touch Mechanics R&D\nUnity conversion \u00B7 DEEPCURRENT PC",
                FontLib.Chakra, 13f, Theme.Hex(0xD9F6F0, 0.75f));
            Dossier.At(role, 20f, -70f, 310f, 48f);

            TextMeshProUGUI supportHead = Dossier.Text("SH", card, "STUDIO & SUPPORT", FontLib.ChakraBold,
                13f, Theme.Hex(0x7DF5DD, 0.8f));
            supportHead.characterSpacing = 20f;
            Dossier.At(supportHead, 570f, -290f, 340f, 18f);

            Button studio = Dossier.Button("StudioBtn", card, "STUDIO PAGE", ButtonStyle.Ghost(Dossier.Theme),
                15f, () => Application.OpenURL(BuildInfo.StudioUrl));
            Dossier.At(studio, 570f, -318f, 350f, 46f);

            Button support = Dossier.Button("SupportBtn", card, "SUPPORT - " + BuildInfo.SupportMail,
                ButtonStyle.Ghost(Dossier.Theme), 13f, () => Application.OpenURL(BuildInfo.SupportUrl));
            Dossier.At(support, 570f, -372f, 350f, 46f);

            Button closeButton = Dossier.Button("CloseBtn", card, "CLOSE", ButtonStyle.Primary(Dossier.Theme),
                19f, close);
            Dossier.At(closeButton, 40f, -518f, 220f, 52f);
        }

        public void Show(bool isOn)
        {
            if (layer != null) layer.SetActive(isOn);
        }
    }
}
