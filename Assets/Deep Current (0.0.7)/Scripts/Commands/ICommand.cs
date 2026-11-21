namespace DeepCurrent
{
    // COMMAND PATTERN: one stand alone object that carries everything one game action needs.
    // The code that runs the action never needs to know what the action does.
    public interface ICommand
    {
        void Execute();
    }
}
