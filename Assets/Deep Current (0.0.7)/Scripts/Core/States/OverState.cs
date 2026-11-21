namespace DeepCurrent
{
    // STATE: Game Over. Shows the final tally and saves a new best score when one was earned.
    // Enter key or the RETRY button starts a fresh run.
    public class OverState : GameState
    {
        readonly RunSession run;
        readonly UIManager ui;

        public OverState(RunSession session, UIManager uiManager)
        {
            run = session;
            ui = uiManager;
        }

        public override void Enter(GameStateMachine machine)
        {
            bool isRecord = run.Scores.SaveIfRecord();
            ui.ShowGameOver(run.Scores.Score, run.Waves.WaveNum,
                run.Scores.Kills, run.Scores.Best, isRecord);
        }

        public override void OnStartRequested(GameStateMachine machine)
        {
            machine.StartRun();
        }
    }
}
