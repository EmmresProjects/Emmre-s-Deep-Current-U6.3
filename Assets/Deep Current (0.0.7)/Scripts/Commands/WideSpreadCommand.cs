namespace DeepCurrent
{
    // COMMAND PATTERN: widen the bolt spread. PlayerShooting reads the timer when it fires.
    // PlayerPowerups is the receiver of the command.
    public class WideSpreadCommand : ICommand
    {
        readonly PlayerPowerups powerups;
        readonly float seconds;
        readonly IAnnouncer announcer;

        public WideSpreadCommand(PlayerPowerups powerups, float seconds, IAnnouncer announcer)
        {
            this.powerups = powerups;
            this.seconds = seconds;
            this.announcer = announcer;
        }

        public void Execute()
        {
            powerups.ActivateSpread(seconds);
            announcer?.Announce("WIDE SPREAD");
        }
    }
}
