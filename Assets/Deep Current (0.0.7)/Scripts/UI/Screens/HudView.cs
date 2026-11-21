using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DeepCurrent
{
    // The in game HUD: hull bar, score, wave, enemy count, active power line and the wave banner.
    // It only reads from the systems it was given, so it never changes a game value.
    public class HudView
    {
        const float PanelHeight = 66f;

        readonly GameObject root;
        readonly Theme theme;
        readonly GameSettings settings;
        readonly RunSession run;
        readonly IGameFlow flow;

        readonly Image hullFill;
        readonly TextMeshProUGUI scoreVal, bestVal, waveVal, enemyVal, bannerText, powerVal;

        float bannerTimer;
        bool isPaused;

        public HudView(UIManager ui, RectTransform layer, GameSettings gameSettings, RunSession session,
            IGameFlow gameFlow)
        {
            root = layer.gameObject;
            theme = ui.Theme;
            settings = gameSettings;
            run = session;
            flow = gameFlow;

            Image hullPanel = Panel(layer, "HullPanel", 250f);
            UIWidgets.SetTopLeft(hullPanel, 16f, -12f, 250f, PanelHeight);
            var hullLabel = UIWidgets.Text("Lbl", hullPanel.transform, "HULL / HEALTH",
                FontLib.ChakraBold, 18f, theme.ice);
            UIWidgets.SetTopLeft(hullLabel, 12f, -8f, 226f, 24f);

            Image barBack = UIWidgets.Img("HullBar", hullPanel.transform, UIWidgets.WhiteSprite, theme.abyss);
            UIWidgets.SetTopLeft(barBack, 12f, -40f, 226f, 14f);
            hullFill = UIWidgets.Img("HullFill", barBack.transform, UIWidgets.WhiteSprite, theme.cyan);
            UIWidgets.Stretch((RectTransform)hullFill.transform);

            Image scorePanel = Panel(layer, "ScorePanel", 200f);
            UIWidgets.SetTopLeft(scorePanel, 278f, -12f, 200f, PanelHeight);
            scoreVal = UIWidgets.Text("Score", scorePanel.transform, "SCORE 0", FontLib.ChakraBold, 23f, theme.ice);
            UIWidgets.SetTopLeft(scoreVal, 12f, -8f, 176f, 29f);
            bestVal = UIWidgets.Text("Best", scorePanel.transform, "BEST 0", FontLib.Chakra, 17f, theme.ice);
            UIWidgets.SetTopLeft(bestVal, 12f, -38f, 176f, 24f);

            Image wavePanel = Panel(layer, "WavePanel", 230f);
            UIWidgets.SetTopLeft(wavePanel, 490f, -12f, 230f, PanelHeight);
            waveVal = UIWidgets.Text("Wave", wavePanel.transform, "WAVE 1", FontLib.ChakraBold, 23f, theme.ice);
            UIWidgets.SetTopLeft(waveVal, 12f, -8f, 206f, 29f);
            enemyVal = UIWidgets.Text("Enemies", wavePanel.transform, "ENEMIES 0", FontLib.Chakra, 17f, theme.ice);
            UIWidgets.SetTopLeft(enemyVal, 12f, -38f, 206f, 24f);

            var pauseButton = new UIBuilder()
                .Panel("PauseBtn", layer, ui.Ghost)
                .Kicker("PAUSE", 20f)
                .Sized(116f, 56f)
                .FinishButton(() => flow.TogglePause());
            UIWidgets.SetTopLeft(pauseButton, 732f, -12f, 116f, 56f);

            powerVal = UIWidgets.Text("Powers", layer, "", FontLib.ChakraBold, 20f, theme.amber);
            UIWidgets.SetTopLeft(powerVal, 16f, -84f, 560f, 26f);

            bannerText = UIWidgets.Text("Banner", layer, "", FontLib.ChakraBold, 26f, theme.ice,
                TextAlignmentOptions.Center);
            var bannerRect = (RectTransform)bannerText.transform;
            bannerRect.anchorMin = bannerRect.anchorMax = new Vector2(0.5f, 1f);
            bannerRect.pivot = new Vector2(0.5f, 1f);
            bannerRect.anchoredPosition = new Vector2(0f, -92f);
            bannerRect.sizeDelta = new Vector2(900f, 42f);
        }

        Image Panel(RectTransform parent, string name, float width)
        {
            Image panel = UIWidgets.Img(name, parent, UIWidgets.WhiteSprite, theme.panel);
            ((RectTransform)panel.transform).sizeDelta = new Vector2(width, PanelHeight);
            return panel;
        }

        public void Show(bool isOn) => root.SetActive(isOn);

        public void Banner(string text)
        {
            bannerText.text = text;
            bannerTimer = settings != null ? settings.waveAnnounceTime : 2f;
        }

        public void ClearBanner()
        {
            bannerText.text = "";
            bannerTimer = 0f;
        }

        // The pause card tells the HUD to hold the banner while the game is frozen.
        public void SetPaused(bool paused)
        {
            isPaused = paused;
        }

        public void Refresh(float deltaTime)
        {
            if (!root.activeSelf) return;

            PlayerController player = run.Player;
            scoreVal.text = "SCORE " + run.Scores.Score.ToString("N0");
            bestVal.text = "BEST " + run.Scores.Best.ToString("N0");
            waveVal.text = "WAVE " + Mathf.Max(1, run.Waves.WaveNum);
            enemyVal.text = "ENEMIES " + run.Enemies.Count;
            powerVal.text = player != null && player.Powerups != null ? player.Powerups.StatusLine() : "";

            float hullPercent = HullPercent(player);
            ((RectTransform)hullFill.transform).anchorMax = new Vector2(hullPercent, 1f);
            hullFill.color = hullPercent < 0.3f ? theme.coral : theme.cyan;

            // The banner stays up while the game is paused and runs out while the game moves.
            if (isPaused) return;

            bannerTimer -= deltaTime;
            if (bannerTimer <= 0f) bannerText.text = "";
        }

        float HullPercent(PlayerController player)
        {
            if (player == null || settings == null || settings.playerMaxHp <= 0f) return 1f;

            return Mathf.Clamp01(player.Hp / settings.playerMaxHp);
        }
    }
}
