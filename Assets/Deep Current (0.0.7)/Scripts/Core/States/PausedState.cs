using UnityEngine;

namespace DeepCurrent
{
    // STATE: Paused. Time stops and the pause card is shown over the field.
    // Resuming goes back to the same PlayingState object that was paused,
    // so the run keeps its exact timers.
    public class PausedState : GameState
    {
        readonly PlayingState resumeTo;
        readonly UIManager ui;

        public PausedState(PlayingState pausedState, UIManager uiManager)
        {
            resumeTo = pausedState;
            ui = uiManager;
        }

        public override void Enter(GameStateMachine machine)
        {
            Time.timeScale = 0f;
            ui.ShowPause(true);
        }

        public override void Exit(GameStateMachine machine)
        {
            Time.timeScale = 1f;
            ui.ShowPause(false);
        }

        public override void OnPauseRequested(GameStateMachine machine)
        {
            machine.Resume(resumeTo);
        }
    }
}
