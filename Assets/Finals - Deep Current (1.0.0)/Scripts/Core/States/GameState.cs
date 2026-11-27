namespace DeepCurrent
{
    // Things to remember:
    //  STATE: one mode the game can be in.
    //  A state may hold anything it needs, but it has to be able to hand the run back: Enter, Tick, and the three requests.
    public abstract class GameState
    {
        public virtual void Enter(GameStateMachine machine) { }
        public virtual void Exit(GameStateMachine machine) { }
        public virtual void Tick(GameStateMachine machine, float deltaTime) { }

        public virtual void OnPauseRequested(GameStateMachine machine) { }
        public virtual void OnStartRequested(GameStateMachine machine) { }
        public virtual void OnFocusLost(GameStateMachine machine) { }
    }
}
