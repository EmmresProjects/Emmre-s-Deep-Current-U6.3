namespace DeepCurrent
{
    // Things to remember:
    //  STATE: a dive is live.
    //  Waves run, the depth climbs, everything moves.
    //  The pause key parks this very object in PausedState, so resuming carries on the dive instead of starting another one.
    //  The frame order is the HTML order: waves and depth, the diver, the contacts, the bolts, the pickups, then the death clock.
    public sealed class PlayingState : GameState
    {
        readonly RunSession run;
        readonly GameSettings settings;
        readonly UIRoot ui;
        readonly DeepBackground background;

        bool needsStart;
        float deathTimer = -1f;

        public bool Live { get { return !run.PlayerDead; } }
        public float DeathTimer { get { return deathTimer; } }

        public PlayingState(RunSession session, GameSettings gameSettings, UIRoot uiRoot, bool startNewRun,
            DeepBackground deepBackground)
        {
            run = session;
            settings = gameSettings;
            ui = uiRoot;
            background = deepBackground;
            needsStart = startNewRun;
        }

        public override void Enter(GameStateMachine machine)
        {
            if (background != null) background.SetTitleMode(false);
            ui.ShowGameplay();

            if (!needsStart) return;

            needsStart = false;
            run.Begin();
            run.Waves.StartWave(1);
        }

        public override void Tick(GameStateMachine machine, float deltaTime)
        {
            bool live = !run.PlayerDead;
            float clock = UnityEngine.Time.time;

            run.Player.Tick(deltaTime, clock, live);
            run.Enemies.Tick(deltaTime);
            run.Bolts.Tick(deltaTime, live);
            run.Capsules.Tick(deltaTime, clock, live);
            run.Tick(deltaTime, live);

            if (live)
            {
                deathTimer = -1f;
                return;
            }

            if (deathTimer < 0f) deathTimer = settings.deathDelay;
            deathTimer -= deltaTime;
            if (deathTimer > 0f) return;

            run.Scores.SaveIfRecord();
            machine.GameOver();
        }

        public override void OnPauseRequested(GameStateMachine machine)
        {
            machine.Pause(this);
        }

        public override void OnFocusLost(GameStateMachine machine)
        {
            machine.Pause(this);
        }
    }
}
