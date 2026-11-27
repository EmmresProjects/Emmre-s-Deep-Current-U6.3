using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // Things to remember:
    //  The in-dive HUD, exactly the HTML top bar: HULL panel with its bar, SCORE with the best under it, WAVE with the live contact count, the pause and sound chips, the depth rail bottom-left, the combo counter and the wave banner.
    //  It only reads.
    //  Everything it shows it reads off the run session.
    public class HudView
    {
        const float PanelHeight = 88f;
        const float PanelGap = 16f;
        const float Inset = 16f;          // Breathing room between the text and the panel border.
        const float HullBarWidth = 218f;
        const float ChipSize = 56f;

        RunSession run;
        GameObject root;

        Image hullFill;
        TextMeshProUGUI scoreValue;
        TextMeshProUGUI bestValue;
        TextMeshProUGUI waveValue;
        TextMeshProUGUI contactValue;
        TextMeshProUGUI depthValue;
        Image depthFill;
        TextMeshProUGUI comboText;
        TextMeshProUGUI bannerText;
        TextMeshProUGUI soundLabel;

        float bannerClock = -1f;
        float bannerDuration = 2.3f;
        float comboClock = -1f;

        public GameObject Root { get { return root; } }
        public string BannerText { get { return bannerText != null ? bannerText.text : string.Empty; } }
        public string ScoreText { get { return scoreValue != null ? scoreValue.text : string.Empty; } }
        public string ComboLabel { get { return comboText != null ? comboText.text : string.Empty; } }
        public bool BannerVisible { get { return bannerText != null && bannerText.alpha > 0.01f; } }

        public void Bind(RunSession session)
        {
            run = session;
        }

        public void Build(Transform layer, System.Action togglePause, System.Action toggleSound)
        {
            root = layer.gameObject;

            RectTransform bar = Dossier.Rect("TopBar", layer);
            bar.anchorMin = new Vector2(0f, 1f);
            bar.anchorMax = new Vector2(0f, 1f);
            bar.pivot = new Vector2(0f, 1f);
            bar.anchoredPosition = new Vector2(16f, -14f);
            bar.sizeDelta = new Vector2(1240f, PanelHeight + 4f);

            HorizontalLayoutGroup row = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = PanelGap;
            row.childAlignment = TextAnchor.UpperLeft;
            row.childControlWidth = false;
            row.childControlHeight = false;
            row.childForceExpandWidth = false;
            row.childForceExpandHeight = false;

            Image hullPanel = MakePanel(bar, "HullPanel", 256f);
            TextMeshProUGUI hullLabel = Dossier.Text("Label", hullPanel.transform, "HULL",
                FontLib.ChakraBold, 13f, Theme.Hex(0x7DF5DD, 0.78f));
            hullLabel.characterSpacing = 26f;
            Dossier.At(hullLabel, Inset, -12f, 220f, 18f);

            Image hullBar = Dossier.Image("HullBar", hullPanel.transform, UiSprites.White,
                Theme.Hex(0x020A0E, 0.85f));
            Dossier.At(hullBar, Inset, -38f, HullBarWidth, 16f);

            Image hullFrame = Dossier.Image("BarBorder", hullBar.transform, UiSprites.ButtonBorder,
                Theme.Hex(0x3DF2CF, 0.35f), true);
            Dossier.Stretch((RectTransform)hullFrame.transform);

            hullFill = Dossier.Image("HullFill", hullBar.transform, UiSprites.White, Dossier.Theme.mint);
            RectTransform fill = (RectTransform)hullFill.transform;
            fill.anchorMin = new Vector2(0f, 0f);
            fill.anchorMax = new Vector2(1f, 1f);
            fill.offsetMin = new Vector2(1f, 1f);
            fill.offsetMax = new Vector2(-1f, -1f);

            Image scorePanel = MakePanel(bar, "ScorePanel", 214f);
            TextMeshProUGUI scoreLabel = Dossier.Text("Label", scorePanel.transform, "SCORE",
                FontLib.ChakraBold, 13f, Theme.Hex(0x7DF5DD, 0.78f));
            scoreLabel.characterSpacing = 26f;
            Dossier.At(scoreLabel, Inset, -12f, 200f, 18f);

            scoreValue = Dossier.Text("Score", scorePanel.transform, "0", FontLib.Bungee, 32f,
                Dossier.Theme.iceBright);
            Dossier.At(scoreValue, Inset, -28f, 182f, 40f);

            bestValue = Dossier.Text("Best", scorePanel.transform, "BEST 0", FontLib.Chakra, 12f,
                Theme.Hex(0xD9F6F0, 0.6f));
            bestValue.characterSpacing = 12f;
            Dossier.At(bestValue, Inset, -68f, 182f, 16f);

            Image wavePanel = MakePanel(bar, "WavePanel", 190f);
            TextMeshProUGUI waveLabel = Dossier.Text("Label", wavePanel.transform, "WAVE",
                FontLib.ChakraBold, 13f, Theme.Hex(0x7DF5DD, 0.78f));
            waveLabel.characterSpacing = 26f;
            Dossier.At(waveLabel, Inset, -12f, 170f, 18f);

            waveValue = Dossier.Text("Wave", wavePanel.transform, "01", FontLib.Bungee, 26f,
                Dossier.Theme.iceBright);
            Dossier.At(waveValue, Inset, -30f, 170f, 34f);

            contactValue = Dossier.Text("Contacts", wavePanel.transform, "HOSTILE 0", FontLib.Chakra, 12f,
                Theme.Hex(0xD9F6F0, 0.72f));
            contactValue.characterSpacing = 10f;
            Dossier.At(contactValue, Inset, -68f, 170f, 16f);

            Button pause = Dossier.Button("PauseButton", bar, "II", ButtonStyle.Ghost(Dossier.Theme), 18f,
                () => { if (togglePause != null) togglePause(); });
            SetChip(pause, ChipSize);

            Button sound = Dossier.Button("SoundButton", bar, "SND", ButtonStyle.Ghost(Dossier.Theme), 13f,
                () => { if (toggleSound != null) toggleSound(); });
            SetChip(sound, ChipSize);
            soundLabel = sound.GetComponentInChildren<TextMeshProUGUI>();

            RectTransform depth = Dossier.Rect("Depth", layer);
            depth.anchorMin = new Vector2(0f, 0f);
            depth.anchorMax = new Vector2(0f, 0f);
            depth.pivot = new Vector2(0f, 0f);
            depth.anchoredPosition = new Vector2(16f, 16f);
            depth.sizeDelta = new Vector2(260f, 72f);

            Image rail = Dossier.Image("Rail", depth, UiSprites.White, Theme.Hex(0x020A0E, 0.8f));
            Dossier.AtBottom(rail, 0f, 4f, 8f, 62f);

            Image railFrame = Dossier.Image("RailBorder", rail.transform, UiSprites.ButtonBorder,
                Theme.Hex(0x3DF2CF, 0.3f), true);
            Dossier.Stretch((RectTransform)railFrame.transform);

            depthFill = Dossier.Image("DepthFill", rail.transform, UiSprites.White, Dossier.Theme.cyan);
            RectTransform depthRect = (RectTransform)depthFill.transform;
            depthRect.anchorMin = new Vector2(0f, 0f);
            depthRect.anchorMax = new Vector2(1f, 0.4f);
            depthRect.offsetMin = new Vector2(1f, 1f);
            depthRect.offsetMax = new Vector2(-1f, 0f);

            TextMeshProUGUI depthLabel = Dossier.Text("DepthLabel", depth, "DEPTH", FontLib.ChakraBold, 10f,
                Theme.Hex(0x7DF5DD, 0.75f));
            depthLabel.characterSpacing = 24f;
            Dossier.AtBottom(depthLabel, 16f, 34f, 160f, 14f);

            depthValue = Dossier.Text("DepthValue", depth, "420 M", FontLib.Bungee, 16f,
                Dossier.Theme.iceBright);
            Dossier.AtBottom(depthValue, 16f, 8f, 200f, 24f);

            comboText = Dossier.Text("Combo", layer, "×2", FontLib.Bungee, 40f, Dossier.Theme.amber,
                TextAlignmentOptions.Center);
            RectTransform comboRect = (RectTransform)comboText.transform;
            comboRect.anchorMin = new Vector2(0.5f, 1f);
            comboRect.anchorMax = new Vector2(0.5f, 1f);
            comboRect.pivot = new Vector2(0.5f, 1f);
            comboRect.anchoredPosition = new Vector2(0f, -270f);
            comboRect.sizeDelta = new Vector2(600f, 60f);
            comboText.alpha = 0f;

            bannerText = Dossier.Text("Banner", layer, string.Empty, FontLib.Bungee, 38f,
                Dossier.Theme.iceBright, TextAlignmentOptions.Center);
            bannerText.characterSpacing = 18f;
            RectTransform bannerRect = (RectTransform)bannerText.transform;
            bannerRect.anchorMin = new Vector2(0.5f, 1f);
            bannerRect.anchorMax = new Vector2(0.5f, 1f);
            bannerRect.pivot = new Vector2(0.5f, 1f);
            bannerRect.anchoredPosition = new Vector2(0f, -162f);
            bannerRect.sizeDelta = new Vector2(1400f, 70f);
            bannerText.alpha = 0f;
        }

        static Image MakePanel(Transform parent, string name, float width)
        {
            Image panel = Dossier.Image(name, parent, UiSprites.Panel, Dossier.Theme.panel, true);
            RectTransform rect = (RectTransform)panel.transform;
            rect.sizeDelta = new Vector2(width, PanelHeight);
            Dossier.Fixed(panel, width, PanelHeight);

            Image frame = Dossier.Image("Border", panel.transform, UiSprites.PanelBorder,
                Theme.Hex(0x3DF2CF, 0.3f), true);
            Dossier.Stretch((RectTransform)frame.transform);
            return panel;
        }

        static void SetChip(Button button, float size)
        {
            Dossier.Fixed(button, size, size);
            ((RectTransform)button.transform).sizeDelta = new Vector2(size, size);
        }

        public void Show(bool isOn)
        {
            if (root != null) root.SetActive(isOn);
            if (!isOn) ClearCombo();
        }

        //  The banner: pop in, hold, drift out, over 2.3 s.
        public void Banner(string text, float seconds)
        {
            if (bannerText == null) return;

            bannerText.text = text;
            bannerDuration = seconds > 0f ? seconds : 2.3f;
            bannerClock = 0f;
        }

        public void ClearBanner()
        {
            if (bannerText == null) return;

            bannerClock = -1f;
            bannerText.alpha = 0f;
            bannerText.transform.localScale = Vector3.one;
        }

        public void ComboPop(int count)
        {
            if (comboText == null) return;

            comboText.text = "×" + count;
            comboText.alpha = 1f;
            comboClock = 0f;
        }

        public void ClearCombo()
        {
            if (comboText == null) return;

            comboClock = -1f;
            comboText.alpha = 0f;
            comboText.transform.localScale = Vector3.one;
        }

        public void SetMuted(bool muted)
        {
            if (soundLabel == null) return;

            soundLabel.text = muted ? "<s>SND</s>" : "SND";
            soundLabel.color = muted ? Theme.Hex(0xD9F6F0, 0.35f) : Theme.Hex(0x7DF5DD);
        }

        public void Tick(float deltaTime)
        {
            if (root == null || !root.activeSelf) return;

            AnimateBanner(deltaTime);
            AnimateCombo(deltaTime);
            if (run != null) Refresh();
        }

        void AnimateBanner(float deltaTime)
        {
            if (bannerClock < 0f || bannerText == null) return;

            bannerClock += deltaTime;
            float k = bannerClock / bannerDuration;

            float alpha;
            float scale;

            if (k < 0.14f)
            {
                float q = k / 0.14f;
                alpha = q;
                scale = Mathf.Lerp(0.82f, 1f, q);
                bannerText.characterSpacing = Mathf.Lerp(60f, 18f, q);
            }
            else if (k < 0.82f)
            {
                alpha = 1f;
                scale = 1f;
            }
            else
            {
                float q = Mathf.Clamp01((k - 0.82f) / 0.18f);
                alpha = 1f - q;
                scale = Mathf.Lerp(1f, 1.05f, q);
            }

            bannerText.alpha = alpha;
            bannerText.transform.localScale = Vector3.one * scale;

            if (k >= 1f) ClearBanner();
        }

        void AnimateCombo(float deltaTime)
        {
            if (comboClock < 0f || comboText == null) return;

            comboClock += deltaTime;
            float q = Mathf.Clamp01(comboClock / 0.3f);
            if (q >= 1f)
            {
                comboText.transform.localScale = Vector3.one;
                comboClock = -1f;
                return;
            }

            // Cubic-bezier(.2,1.6,.4,1)-ish overshoot from the HTML page.
            comboText.transform.localScale = Vector3.one * (1f + 0.7f * (1f - q) * (1f - q));
        }

        // Everything the HUD shows, once a frame.
        void Refresh()
        {
            scoreValue.text = Mathf.RoundToInt(run.Scores.Shown).ToString("N0");
            bestValue.text = "BEST " + run.Scores.Best.ToString("N0");
            waveValue.text = Mathf.Max(1, run.WaveNum).ToString("00");
            contactValue.text = "HOSTILE " + run.Contacts;
            depthValue.text = Mathf.FloorToInt(run.Depth.Meters).ToString("N0") + " M";

            float hull = run.Player != null ? run.Player.HullPercent : 1f;
            RectTransform fill = (RectTransform)hullFill.transform;
            fill.anchorMax = new Vector2(Mathf.Clamp01(hull), 1f);

            bool critical = hull < 0.3f && hull > 0f && run.Player != null && !run.Player.Dead;
            hullFill.color = critical
                ? Color.Lerp(Dossier.Theme.coral, Dossier.Theme.amber,
                    0.35f + 0.3f * (0.5f + 0.5f * Mathf.Sin(Time.time * 8f)))
                : Dossier.Theme.mint;

            float railSpan = run.Settings != null ? run.Settings.depthRailSpan : 500f;
            float depth = (run.Depth.Meters % railSpan) / railSpan;
            RectTransform railFill = (RectTransform)depthFill.transform;
            railFill.anchorMax = new Vector2(1f, Mathf.Max(0.02f, Mathf.Clamp01(depth)));
        }
    }
}
