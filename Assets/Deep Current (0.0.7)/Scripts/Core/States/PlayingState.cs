namespace DeepCurrent
{
    // STATE: Playing. Waves run, enemies move and the diver can shoot.
    // The pause key or a lost window moves the game to PausedState.
    // When the hull is gone the state waits for the death delay, then moves to OverState.
    public class PlayingState : GameState
    {
        readonly RunSession run;
        readonly GameSettings settings;
        readonly UIManager ui;

        // True only for a brand new run. Resuming from pause reuses this same object,
        // so a resumed run must not start over.
        bool needsStart;
        float deathTimer = -1f;

        public PlayingState(RunSession Session, GameSettings gameSettings, UIManager uiManager, bool startNewRun)
        {
            run = Session;
            settings = gameSettings;
            ui = uiManager;
            needsStart = startNewRun;
        }

        public override void Enter(GameStateMachine machine)
        {
            if (!needsStart) return;

            needsStart = false;
            run.Begin();
        }

        public override void Tick(GameStateMachine machine, float deltaTime)
        {
            if (!run.Player.Dead)
            {
                run.Waves.Update(deltaTime, run.Enemies.Count);
                return;
            }

            if (deathTimer < 0f) deathTimer = settings.deathDelay;
            deathTimer -= deltaTime;
            if (deathTimer <= 0f) machine.GameOver();
        }

        public override void OnPauseRequested(GameStateMachine machine)
        {
            machine.Resume(new PausedState(this, ui));
        }

        public override void OnFocusLost(GameStateMachine machine)
        {
            machine.Resume(new PausedState(this, ui));
        }
    }
}
