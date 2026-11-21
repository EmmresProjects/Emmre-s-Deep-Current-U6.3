namespace DeepCurrent
{
    // COMMAND PATTERN: overcharge the bolt launcher. PlayerShooting reads the timer when it fires.
    // PlayerPowerups is the receiver of the command.
    public class RapidFireCommand : ICommand
    {
        readonly PlayerPowerups powerups;
        readonly float seconds;
        readonly IAnnouncer announcer;

        public RapidFireCommand(PlayerPowerups powerups, float seconds, IAnnouncer announcer)
        {
            this.powerups = powerups;
            this.seconds = seconds;
            this.announcer = announcer;
        }

        public void Execute()
        {
            powerups.ActivateRapid(seconds);
            announcer?.Announce("RAPID FIRE");
        }
    }
}
