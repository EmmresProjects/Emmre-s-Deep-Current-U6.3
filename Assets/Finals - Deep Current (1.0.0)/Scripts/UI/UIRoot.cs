using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace DeepCurrent
{
    // Things to remember:
    //  The canvas and the whole dossier, built once in code: HUD, title, briefing, settings, about, pause, game over and the diver bay.
    //  It is a Singleton because the diver, the audio and the flow all need to say one thing to the screen ("combo", "banner", "muted") without being handed the canvas.
    //  Everything that needs more than that goes through a presenter.
    //  Screens show and hide; they never decide game flow.
    [DefaultExecutionOrder(-40)]
    public class UIRoot : Singleton<UIRoot>, IAnnouncer
    {
        Canvas canvas;
        RectTransform hudLayer;
        RectTransform screenLayer;

        public HudView Hud { get; private set; }
        public TitleScreen Title { get; private set; }
        public BriefingScreen Briefing { get; private set; }
        public SettingsScreen Settings { get; private set; }
        public AboutScreen About { get; private set; }
        public PauseScreen Pause { get; private set; }
        public GameOverScreen GameOver { get; private set; }
        public DiverBayScreen Bay { get; private set; }

        public TitlePresenter TitleFlow { get; private set; }
        public DiverBayPresenter BayFlow { get; private set; }

        public bool Built { get; private set; }
        public bool BayOpen { get { return Bay != null && Bay.Root != null && Bay.Root.activeSelf; } }
        public bool Muted { get; private set; }

        GameRoot root;
        GameSettings settings;
        DiverWardrobe wardrobe;

        public void Build(Theme theme, GameSettings gameSettings, DiverWardrobe diverWardrobe, GameRoot gameRoot)
        {
            if (Built) return;
            Built = true;

            settings = gameSettings;
            wardrobe = diverWardrobe;
            root = gameRoot;

            UiSprites.Load();
            Dossier.Theme = theme;

            BuildCanvas();

            Hud = new HudView();
            hudLayer = NewLayer("HUD");
            Hud.Build(hudLayer, () => TogglePause(), ToggleMute);

            screenLayer = NewLayer("Screens");

            Title = new TitleScreen();
            Title.Build(screenLayer);

            Briefing = new BriefingScreen();
            Briefing.Build(screenLayer, () => ShowBriefing(false));

            Settings = new SettingsScreen();
            Settings.Build(screenLayer, () => ShowSettings(false), ToggleMute);

            About = new AboutScreen();
            About.Build(screenLayer, () => ShowAbout(false));

            Pause = new PauseScreen();
            Pause.Build(screenLayer,
                () => { if (root != null) root.TogglePause(); },
                () => { if (root != null) root.StartRun(); },
                () => OpenSettings(),
                ToggleMute,
                () => { if (root != null) root.ReturnToTitle(); },
                () => { if (root != null) root.QuitGame(); });

            GameOver = new GameOverScreen();
            GameOver.Build(screenLayer,
                () => { if (root != null) root.StartRun(); },
                () => { if (root != null) root.ReturnToTitle(); });

            Bay = new DiverBayScreen();
            Bay.Build(screenLayer, wardrobe);

            // PRESENTERS: the screens raise events, these decide what they mean.
            TitleFlow = new TitlePresenter(Title, root, null,
                () => OpenBay(), () => ShowBriefing(true), () => OpenSettings(), () => ShowAbout(true));

            BayFlow = new DiverBayPresenter(Bay, wardrobe, root);

            // Back leaves the bay; the card that sent us there comes back on top of nothing.
            Bay.Closed += CloseBay;

            HideAll();
        }

        void BuildCanvas()
        {
            GameObject host = new GameObject("Canvas", typeof(RectTransform));
            host.transform.SetParent(transform, false);

            canvas = host.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = host.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600f, 900f);
            scaler.matchWidthOrHeight = 0.5f;

            host.AddComponent<GraphicRaycaster>();

            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var eventHost = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
                eventHost.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                eventHost.AddComponent<StandaloneInputModule>();
#endif
            }
        }

        RectTransform NewLayer(string name)
        {
            RectTransform layer = Dossier.Rect(name, canvas.transform);
            return Dossier.Stretch(layer);
        }

        void HideAll()
        {
            Title.Hide();
            Briefing.Show(false);
            Settings.Show(false);
            About.Show(false);
            Pause.Show(false);
            GameOver.Hide();
            Bay.Hide();
            Hud.Show(false);
        }

        // ---- Run wiring.
        public void BindRun(RunSession session)
        {
            Hud.Bind(session);
            if (TitleFlow != null) TitleFlow.Bind(session != null ? session.Scores : null);
        }

        public void Tick(float deltaTime)
        {
            Hud.Tick(deltaTime);
        }

        // ---- Flow API (called by states and by GameRoot).
        public void ShowTitle(int best)
        {
            HideAll();
            Hud.Show(false);
            SetCritical(false);
            Title.Show(best);
        }

        public void ShowGameplay()
        {
            HideAll();
            Hud.Show(true);
        }

        public void ShowPause(bool isOn)
        {
            Pause.Show(isOn);
            if (isOn) Pause.Refresh(Muted);
        }

        public void ShowGameOver(int score, int wave, int kills, int depth, int best, bool record, string summary)
        {
            Hud.Show(false);
            SetCritical(false);
            GameOver.Show(score, wave, kills, depth, best, record, summary);
        }

        public void HideHud()
        {
            Hud.Show(false);
        }

        public void Banner(string text)
        {
            Hud.Banner(text, settings != null ? settings.bannerSeconds : 2.3f);
        }

        public void ComboPop(int count)
        {
            Hud.ComboPop(count);
        }

        public void ComboHide()
        {
            Hud.ClearCombo();
        }

        public void SetCritical(bool isOn)
        {
            ScreenOverlay overlay = root != null ? root.Overlay : null;
            if (overlay != null) overlay.SetCritical(isOn);
        }

        // ---- Audio, mirrored on every surface that shows a sound state.
        void ToggleMute()
        {
            if (AudioDirector.Instance != null)
            {
                AudioDirector.Instance.ToggleMute();
                return;
            }

            SetMuted(!Muted);
        }

        public void SetMuted(bool muted)
        {
            Muted = muted;
            Hud.SetMuted(muted);
            Settings.Refresh(muted);
            Pause.Refresh(muted);
        }

        // ---- Players that open a screen instead of a dive.
        void OpenSettings()
        {
            Settings.Refresh(Muted);
            Settings.Show(true);
        }

        void ShowSettings(bool isOn)
        {
            Settings.Show(isOn);
        }

        void ShowBriefing(bool isOn)
        {
            Briefing.Show(isOn);
        }

        void ShowAbout(bool isOn)
        {
            About.Show(isOn);
        }

        void OpenBay()
        {
            Title.Hide();
            BayFlow.Show();
        }

        // Called by the bay's BACK button and by P / ESC while it is open.
        public void CloseBay()
        {
            if (!BayOpen) return;

            BayFlow.Hide();
            TitleFlow.Show();
        }

        void TogglePause()
        {
            if (root != null) root.TogglePause();
        }
    }
}
