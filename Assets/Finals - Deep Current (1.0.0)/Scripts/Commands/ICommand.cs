namespace DeepCurrent
{
    // Things to remember:
    //  COMMAND: one thing a capsule can do, wrapped as an object.
    //  The capsule that was collected only knows it has to execute one of these.
    public interface ICommand
    {
        void Execute();
    }
}
