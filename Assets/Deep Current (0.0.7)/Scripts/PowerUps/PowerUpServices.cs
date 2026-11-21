namespace DeepCurrent
{
    // The systems a salvage capsule needs when the diver picks it up.
    // The spawner hands this over once, so each capsule holds no lookup of its own.
    public readonly struct PowerUpServices
    {
        public readonly PlayerController Player;
        public readonly CommandInvoker Commands;
        public readonly GameSettings Settings;
        public readonly IAnnouncer Announcer;

        public PowerUpServices(PlayerController player, CommandInvoker commands, GameSettings settings,
            IAnnouncer announcer)
        {
            Player = player;
            Commands = commands;
            Settings = settings;
            Announcer = announcer;
        }
    }
}
