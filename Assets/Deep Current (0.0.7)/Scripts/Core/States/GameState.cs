namespace DeepCurrent
{
    // STATE PATTERN: the base of every game state.
    // The game is always in exactly one state, and that state decides what a key press,
    // a frame update, or a lost window means.
    // Enter runs once when the state starts, Exit runs once when it ends.
    public abstract class GameState
    {
        public virtual void Enter(GameStateMachine machine) { }
        public virtual void Exit(GameStateMachine machine) { }
        public virtual void Tick(GameStateMachine machine, float deltaTime) { }

        // Pause key pressed.
        public virtual void OnPauseRequested(GameStateMachine machine) { }

        // Enter key pressed.
        public virtual void OnStartRequested(GameStateMachine machine) { }

        // The window lost focus.
        public virtual void OnFocusLost(GameStateMachine machine) { }
    }
}
