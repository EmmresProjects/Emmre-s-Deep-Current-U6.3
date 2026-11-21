namespace DeepCurrent
{
    // COMMAND PATTERN (invoker): runs whatever command it is given.
    // It does not care which command it holds or what that command does.
    public class CommandInvoker
    {
        public void Execute(ICommand command)
        {
            if (command == null) return;

            command.Execute();
        }
    }
}
