namespace DeepCurrent
{
    // Things to remember:
    //  "R RAPID" capsule: fire rate x2.2 for seven seconds.
    public sealed class RapidFireCommand : ICommand
    {
        readonly PlayerController diver;
        readonly float seconds;
        readonly System.Action<string, UnityEngine.Color> announce;

        public RapidFireCommand(PlayerController player, float duration, System.Action<string, UnityEngine.Color> announcer)
        {
            diver = player;
            seconds = duration;
            announce = announcer;
        }

        public void Execute()
        {
            if (diver == null || diver.Powerups == null) return;

            diver.Powerups.ActivateRapid(seconds);
            if (announce != null) announce("RAPID FIRE", Theme.Hex(0xFFD166));
        }
    }
}
