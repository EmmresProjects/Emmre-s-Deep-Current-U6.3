namespace DeepCurrent
{
    // STATE PATTERN (context): keeps the current game state and builds the next one.
    // It watches the pause key and the start key, then passes them to the current state.
    // A state is created with the systems it needs, so it never searches for them here.
    public sealed class GameStateMachine
    {
        readonly UIManager ui;
        readonly RunSession run;
        readonly GameSettings settings;
        readonly InputBridge input;

        public GameState Current { get; private set; }

        public GameStateMachine(UIManager uiManager, RunSession session, GameSettings gameSettings,
            InputBridge inputBridge)
        {
            ui = uiManager;
            run = session;
            settings = gameSettings;
            input = inputBridge;
        }

        public void Tick(float deltaTime)
        {
            if (input != null)
            {
                if (input.PausePressed) Current?.OnPauseRequested(this);
                if (input.EnterPressed) Current?.OnStartRequested(this);
            }

            Current?.Tick(this, deltaTime);
        }

        public void ChangeState(GameState next)
        {
            Current?.Exit(this);
            Current = next;
            Current?.Enter(this);
        }

        public void StartRun() => ChangeState(new PlayingState(run, settings, ui, true));
        public void TogglePause() => Current?.OnPauseRequested(this);
        public void Resume(GameState pausedState) => ChangeState(pausedState);
        public void ReturnToTitle() => ChangeState(new TitleState(run, ui));
        public void GameOver() => ChangeState(new OverState(run, ui));
        public void OnFocusLost() => Current?.OnFocusLost(this);
    }
}
