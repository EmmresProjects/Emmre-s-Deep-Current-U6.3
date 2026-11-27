namespace DeepCurrent
{
    // Things to remember:
    //  STATE: the dossier is up, the trench drifts behind it, and the diver is out of the water.
    //  ENTER dives, exactly like the HTML title screen.
    public sealed class TitleState : GameState
    {
        readonly RunSession run;
        readonly UIRoot ui;
        readonly DeepBackground background;

        public TitleState(RunSession session, UIRoot uiRoot, DeepBackground deepBackground)
        {
            run = session;
            ui = uiRoot;
            background = deepBackground;
        }

        public override void Enter(GameStateMachine machine)
        {
            if (background != null) background.SetTitleMode(true);
            if (run != null) run.Clear();

            ui.ShowTitle(run != null ? run.Scores.Best : 0);
        }

        public override void OnStartRequested(GameStateMachine machine)
        {
            machine.StartRun();
        }

        // On the title card the pause key backs out of an open dossier (the Diver Bay), and does nothing at all once the card is clean again.
        public override void OnPauseRequested(GameStateMachine machine)
        {
            ui.CloseBay();
        }
    }
}
