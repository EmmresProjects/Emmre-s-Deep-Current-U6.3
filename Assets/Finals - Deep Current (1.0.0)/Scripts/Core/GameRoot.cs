using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  THE ONE SCENE OBJECT.
    //  It holds the data assets and the prefabs, it owns the state machine, and it offers the flow actions (start, pause, title, quit).
    //  GameBootstrap builds every system once; after that this class only passes frames to the current state and hands the clock to the things that always run.
    //  No gameplay script calls GameRoot: each one talks to the system it needs.
    [DefaultExecutionOrder(-50)]
    public class GameRoot : Singleton<GameRoot>, IGameFlow
    {
        [Header("Data assets (optional, defaults are the shipped values)")]
        public GameSettings settings;
        public Theme theme;

        [Header("Prefabs (auto-loaded from Resources when empty)")]
        public GameObject playerPrefab;
        public GameObject bulletPrefab;
        public GameObject enemyBulletPrefab;
        public GameObject jellyPrefab;
        public GameObject anglerPrefab;
        public GameObject spitterPrefab;
        public GameObject elitePrefab;

        GameStateMachine states;
        DeepBackground background;
        ScreenOverlay overlay;
        FxSpawner fx;
        CameraShaker shaker;

        public GameState State { get { return states != null ? states.Current : null; } }
        public string StateName { get { return states != null ? states.StateName : "None"; } }
        public RunSession Run { get; private set; }
        public UIRoot Ui { get { return UIRoot.Instance; } }
        public DeepBackground Background { get { return background; } }
        public ScreenOverlay Overlay { get { return overlay; } }
        public FxSpawner Fx { get { return fx; } }
        public CameraShaker Shaker { get { return shaker; } }
        public float WallTime { get; private set; }
        public bool IsPlaying { get { return states != null && states.StateName == "PlayingState"; } }

        protected override void Awake()
        {
            base.Awake();

            Application.targetFrameRate = -1;
            QualitySettings.vSyncCount = 1;

            if (settings == null)
            {
                settings = Resources.Load<GameSettings>("Data/GameSettings");
                if (settings == null) settings = GameSettings.CreateDefault();
            }

            if (theme == null)
            {
                theme = Resources.Load<Theme>("Data/Theme");
                if (theme == null) theme = Theme.CreateDefault();
            }
        }

        void Start()
        {
            var bootstrap = new GameBootstrap(this);
            states = bootstrap.Build(out background, out overlay, out fx, out shaker);
            Run = bootstrap.Session;

            ReturnToTitle();
        }

        void Update()
        {
            float deltaTime = SimTime.Delta;
            WallTime += deltaTime;

            if (states != null) states.Tick(deltaTime);

            Vector2 diverSpot = Run != null && Run.Player != null ? Run.Player.Pos : Vector2.zero;
            if (background != null) background.Tick(deltaTime, WallTime, diverSpot, Run != null && Run.Player != null && !Run.Player.Dead);
            if (fx != null) fx.Tick(deltaTime, WallTime);
            if (overlay != null) overlay.Tick(deltaTime, WallTime);
            if (shaker != null) shaker.Tick(deltaTime);

            if (UIRoot.Instance != null) UIRoot.Instance.Tick(SimTime.Unscaled);
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && states != null) states.OnFocusLost();
        }

        public void StartRun() { if (states != null) states.StartRun(); }
        public void TogglePause() { if (states != null) states.TogglePause(); }
        public void ReturnToTitle() { if (states != null) states.ReturnToTitle(); }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
