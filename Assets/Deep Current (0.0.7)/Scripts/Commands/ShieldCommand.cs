namespace DeepCurrent
{
    // COMMAND PATTERN: sonar shield, so bolts and bodies bounce off for a while.
    // PlayerPowerups is the receiver of the command.
    public class ShieldCommand : ICommand
    {
        readonly PlayerPowerups powerups;
        readonly float seconds;
        readonly IAnnouncer announcer;

        public ShieldCommand(PlayerPowerups powerups, float seconds, IAnnouncer announcer)
        {
            this.powerups = powerups;
            this.seconds = seconds;
            this.announcer = announcer;
        }

        public void Execute()
        {
            powerups.ActivateShield(seconds);
            announcer?.Announce("SHIELD ONLINE");
        }
    }
}
