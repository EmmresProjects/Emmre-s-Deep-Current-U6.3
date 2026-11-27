namespace DeepCurrent
{
    // Things to remember:
    //  STATE: the hull is gone and the telemetry card is up.
    //  ENTER dives again, which is the one key the HTML game over screen answered to.
    public sealed class OverState : GameState
    {
        readonly RunSession run;
        readonly UIRoot ui;

        public OverState(RunSession session, UIRoot uiRoot)
        {
            run = session;
            ui = uiRoot;
        }

        public override void Enter(GameStateMachine machine)
        {
            ui.HideHud();

            int depth = run.Depth.Shown;
            int best = run.Scores.Best;
            bool record = run.Scores.Score > best;

            ui.ShowGameOver(run.Scores.Score, run.Waves.WaveNum, run.Scores.Kills, depth, best, record,
                run.Telemetry.Summary());
        }

        public override void OnStartRequested(GameStateMachine machine)
        {
            machine.StartRun();
        }
    }
}
