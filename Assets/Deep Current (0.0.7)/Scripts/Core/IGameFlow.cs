namespace DeepCurrent
{
    // The four flow actions that a menu button is allowed to ask for.
    // Screens hold this contract, so they never need to know how the game is built.
    public interface IGameFlow
    {
        void StartRun();
        void TogglePause();
        void ReturnToTitle();
        void QuitGame();
    }
}
