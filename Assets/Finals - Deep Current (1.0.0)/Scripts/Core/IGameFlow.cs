namespace DeepCurrent
{
    // Things to remember:
    //  The four things the outside world (a button, a hotkey, an editor menu) may ask the game to do.
    //  Everything else goes through the state machine.
    public interface IGameFlow
    {
        void StartRun();
        void TogglePause();
        void ReturnToTitle();
        void QuitGame();
    }
}
