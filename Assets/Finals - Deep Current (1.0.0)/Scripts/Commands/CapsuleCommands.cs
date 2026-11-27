namespace DeepCurrent
{
    // Things to remember:
    //  COMMAND (factory): turns a capsule kind into the object that does the work.
    //  Adding a fifth capsule means adding a command and one line here; the capsule, the spawner and the diver stay untouched.
    public static class CapsuleCommands
    {
        public static ICommand Create(CapsuleKind kind, PlayerController diver, GameSettings settings,
            System.Action<string, UnityEngine.Color> announce)
        {
            switch (kind)
            {
                case CapsuleKind.Shield:
                    return new ShieldCommand(diver, settings.shieldDuration, announce);

                case CapsuleKind.Rapid:
                    return new RapidFireCommand(diver, settings.rapidDuration, announce);

                case CapsuleKind.Wide:
                    return new WideSpreadCommand(diver, settings.spreadDuration, announce);

                default:
                    return new RepairHullCommand(diver, settings.repairAmount, announce);
            }
        }
    }
}
