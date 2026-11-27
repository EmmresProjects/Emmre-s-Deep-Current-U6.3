namespace DeepCurrent
{
    // Things to remember:
    //  STATE: the dive is frozen on the card.
    //  It keeps the live state so RESUME can put the very same object back, which is why a pause never costs a wave.
    public sealed class PausedState : GameState
    {
        readonly RunSession run;
        readonly GameSettings settings;
        readonly UIRoot ui;
        readonly PlayingState parked;

        public PausedState(RunSession session, GameSettings gameSettings, UIRoot uiRoot, PlayingState liveState)
        {
            run = session;
            settings = gameSettings;
            ui = uiRoot;
            parked = liveState;
        }

        public override void Enter(GameStateMachine machine)
        {
            // The world is frozen by the engine itself: with the clock at zero the warning rings stop counting, so a pause can never open a contact behind the card.
            UnityEngine.Time.timeScale = 0f;
            ui.ShowPause(true);
        }

        public override void Exit(GameStateMachine machine)
        {
            UnityEngine.Time.timeScale = 1f;
            ui.ShowPause(false);
        }

        public override void OnPauseRequested(GameStateMachine machine)
        {
            machine.Resume(parked != null ? (GameState)parked
                : new PlayingState(run, settings, ui, false, null));
        }
    }
}
