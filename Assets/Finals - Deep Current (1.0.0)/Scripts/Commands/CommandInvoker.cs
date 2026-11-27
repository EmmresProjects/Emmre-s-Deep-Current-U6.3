using System.Collections.Generic;

namespace DeepCurrent
{
    // Things to remember:
    //  COMMAND (invoker): runs whatever it is handed and keeps the last few for the log, which is how the pause card can show what the diver just picked up.
    public sealed class CommandInvoker
    {
        readonly List<ICommand> history = new List<ICommand>();
        const int HistoryLimit = 8;

        public int Executed { get; private set; }
        public IReadOnlyList<ICommand> History { get { return history; } }

        public void Execute(ICommand command)
        {
            if (command == null) return;

            command.Execute();
            Executed++;

            history.Add(command);
            if (history.Count > HistoryLimit) history.RemoveAt(0);
        }
    }
}
