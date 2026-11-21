using UnityEngine;

namespace DeepCurrent
{
    // Owns the canvas and one object per screen.
    // A screen builds itself, so this class only routes: it shows the right screen for each game state
    // and hands each screen the systems it reads.
    [DefaultExecutionOrder(-40)]
    public class UIManager : Singleton<UIManager>, IAnnouncer
    {
        public Theme Theme { get; private set; }
        public ButtonStyle Primary { get; private set; }
        public ButtonStyle Ghost { get; private set; }
        public ButtonStyle Exit { get; private set; }

        RectTransform canvasRoot;
        HudView hud;
        TitlePresenter titlePresenter;
        CustomizePresenter customizePresenter;
        PauseScreen pause;
        GameOverScreen over;

        protected override void Awake()
        {
            base.Awake();

            UIWidgets.WhiteSprite = Resources.Load<Sprite>("Sprites/UI/ui_white");
            if (UIWidgets.WhiteSprite == null)
                Debug.LogWarning("[DeepCurrent] Missing sprite: Sprites/UI/ui_white");

            canvasRoot = CanvasFactory.Create(transform);
        }

        // Called once by GameBootstrap, after every system exists.
        // The screens receive the systems they read and the flow they call, nothing else.
        public void Build(Theme theme, GameSettings settings, RunSession run, DiverWardrobe wardrobe,
            IGameFlow flow)
        {
            Theme = theme;

            Primary = new ButtonStyle(theme.amber, theme.abyss, new Color(1.12f, 1.12f, 1.12f, 1f));
            Ghost = new ButtonStyle(theme.panel, theme.ice, new Color(1.2f, 1.2f, 1.2f, 1f));
            Exit = new ButtonStyle(theme.panel, theme.coral, new Color(1.2f, 1.2f, 1.2f, 1f));

            hud = new HudView(this, NewLayer("HUD"), settings, run, flow);
            pause = new PauseScreen(this, NewLayer("PauseScreen"), flow);
            over = new GameOverScreen(this, NewLayer("OverScreen"), flow);

            var titleView = new TitleScreen(this, NewLayer("TitleScreen"));
            titlePresenter = new TitlePresenter(titleView, run.Scores, flow, ShowCustomize);

            var customizeView = new CustomizeScreen(this, NewLayer("CustomizeScreen"));
            customizePresenter = new CustomizePresenter(customizeView, wardrobe, ShowTitle);

            HideAll();
        }

        RectTransform NewLayer(string name)
        {
            return UIWidgets.Stretch(UIWidgets.Rect(name, canvasRoot));
        }

        void HideAll()
        {
            hud.Show(false);
            titlePresenter.Hide();
            customizePresenter.Hide();
            pause.Hide();
            over.Hide();
        }

        public void ShowTitle()
        {
            HideAll();
            titlePresenter.Show();
        }

        public void ShowCustomize()
        {
            HideAll();
            customizePresenter.Show();
        }

        public void ShowGameplay()
        {
            HideAll();
            hud.Show(true);
            hud.ClearBanner();
        }

        public void ShowPause(bool isOn)
        {
            pause.Show(isOn);
            hud.SetPaused(isOn);
        }

        public void ShowGameOver(int score, int wave, int kills, int best, bool isRecord)
        {
            HideAll();
            over.Show(score, wave, kills, best, isRecord);
        }

        // IAnnouncer: the wave director and the commands talk to the player this way.
        public void Announce(string text) => hud.Banner(text);

        void Update()
        {
            if (hud != null) hud.Refresh(Time.unscaledDeltaTime);
        }
    }
}
