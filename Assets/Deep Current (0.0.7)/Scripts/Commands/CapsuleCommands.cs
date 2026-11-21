namespace DeepCurrent
{
    // Simple factory: hands out the command that matches a capsule kind.
    // Callers never write "new" for a command themselves.
    public static class CapsuleCommands
    {
        public static ICommand Create(CapsuleKind kind, PlayerController player, PlayerPowerups powerups,
            GameSettings settings, IAnnouncer announcer)
        {
            switch (kind)
            {
                case CapsuleKind.Shield:
                    return new ShieldCommand(powerups, settings.shieldDuration, announcer);
                case CapsuleKind.Rapid:
                    return new RapidFireCommand(powerups, settings.rapidDuration, announcer);
                case CapsuleKind.Spread:
                    return new WideSpreadCommand(powerups, settings.spreadDuration, announcer);
                default:
                    return new RepairHullCommand(player, settings.repairAmount, announcer);
            }
        }
    }
}
