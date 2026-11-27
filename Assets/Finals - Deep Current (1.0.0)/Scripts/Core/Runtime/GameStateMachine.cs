namespace DeepCurrent
{
    // Things to remember:
    //  STATE MACHINE: Title -> Playing <-> Paused -> Over -> Title.
    //  It only knows the current state; every rule about a mode lives in that mode.
    //  Requests come from the input bridge, from buttons (through GameRoot) and from focus loss.
    public sealed class GameStateMachine
    {
        readonly UIRoot ui;
        readonly RunSession run;
        readonly GameSettings settings;
        readonly InputBridge input;
        readonly DeepBackground background;

        PlayingState board;

        public GameState Current { get; private set; }
        public string StateName { get { return Current != null ? Current.GetType().Name : "None"; } }

        public GameStateMachine(UIRoot uiRoot, RunSession session, GameSettings gameSettings,
            InputBridge inputBridge, DeepBackground deepBackground)
        {
            ui = uiRoot;
            run = session;
            settings = gameSettings;
            input = inputBridge;
            background = deepBackground;
        }

        public void Tick(float deltaTime)
        {
            ReadKeys();

            if (Current != null) Current.Tick(this, deltaTime);
        }

        // The pause key, the mute key and ENTER are the same in every state, so they are read here.
        void ReadKeys()
        {
            if (input == null) return;

            if (input.MutePressed && AudioDirector.Instance != null) AudioDirector.Instance.ToggleMute();
            if (input.PausePressed) TogglePause();
            if (input.EnterPressed) OnStartRequested();
        }

        public void ChangeState(GameState next)
        {
            if (Current != null) Current.Exit(this);

            Current = next;
            if (Current != null) Current.Enter(this);
        }

        public void StartRun()
        {
            board = new PlayingState(run, settings, ui, true, background);
            ChangeState(board);
        }

        public void TogglePause()
        {
            if (Current != null) Current.OnPauseRequested(this);
        }

        public void Resume(GameState pausedState)
        {
            ChangeState(pausedState);
        }

        public void Pause(GameState liveState)
        {
            board = liveState as PlayingState;
            ChangeState(new PausedState(run, settings, ui, board));
        }

        public void ReturnToTitle()
        {
            ChangeState(new TitleState(run, ui, background));
        }

        public void GameOver()
        {
            ChangeState(new OverState(run, ui));
        }

        public void OnStartRequested()
        {
            if (Current != null) Current.OnStartRequested(this);
        }

        public void OnFocusLost()
        {
            if (Current != null) Current.OnFocusLost(this);
        }
    }
}
