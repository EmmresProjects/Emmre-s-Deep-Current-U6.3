using UnityEngine;

namespace DeepCurrent
{
    // GAME MANAGER: the one scene object that starts the game.
    // It holds the data assets and prefabs, owns the state machine,
    // and offers the flow actions (start, pause, title, quit).
    // It builds every system once in GameBootstrap, then it only passes frames to the current state.
    // Gameplay scripts never call GameRoot. Each one talks to the system it needs directly.
    [DefaultExecutionOrder(-50)]
    public class GameRoot : Singleton<GameRoot>, IGameFlow
    {
        [Header("Data assets")]
        public GameSettings settings;
        public Theme theme;
        public DiverCatalog diverCatalog;

        [Header("Prefabs")]
        public GameObject playerPrefab;
        public GameObject bulletPrefab;
        public GameObject enemyBulletPrefab;
        public GameObject jellyPrefab;
        public GameObject anglerPrefab;
        public GameObject spitterPrefab;
        public GameObject elitePrefab;
        public GameObject capsulePrefab;

        GameStateMachine states;

        // Read only view of the state machine, handy while testing in the editor.
        public GameState State => states != null ? states.Current : null;

        protected override void Awake()
        {
            base.Awake();
            Application.targetFrameRate = -1;
            QualitySettings.vSyncCount = 1;
        }

        void Start()
        {
            states = new GameBootstrap(this).Build();
            ReturnToTitle();
        }

        void Update()
        {
            if (states != null) states.Tick(SimTime.Delta);
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && states != null) states.OnFocusLost();
        }

        public void StartRun() => states.StartRun();
        public void TogglePause() => states.TogglePause();
        public void ReturnToTitle() => states.ReturnToTitle();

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
