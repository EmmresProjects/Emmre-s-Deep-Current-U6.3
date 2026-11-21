namespace DeepCurrent
{
    // STATE: Title. The start screen with the best score and the way into Diver Bay.
    // Enter key or the DIVE button starts a run.
    public class TitleState : GameState
    {
        readonly RunSession run;
        readonly UIManager ui;

        public TitleState(RunSession session, UIManager uiManager)
        {
            run = session;
            ui = uiManager;
        }

        public override void Enter(GameStateMachine machine)
        {
            run.Clear();
            ui.ShowTitle();
        }

        public override void OnStartRequested(GameStateMachine machine)
        {
            machine.StartRun();
        }
    }
}
