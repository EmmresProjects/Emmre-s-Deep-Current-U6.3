namespace DeepCurrent
{
    // Things to remember:
    //  "W WIDE" capsule: three bolts in a fan for seven seconds.
    public sealed class WideSpreadCommand : ICommand
    {
        readonly PlayerController diver;
        readonly float seconds;
        readonly System.Action<string, UnityEngine.Color> announce;

        public WideSpreadCommand(PlayerController player, float duration, System.Action<string, UnityEngine.Color> announcer)
        {
            diver = player;
            seconds = duration;
            announce = announcer;
        }

        public void Execute()
        {
            if (diver == null || diver.Powerups == null) return;

            diver.Powerups.ActivateSpread(seconds);
            if (announce != null) announce("WIDE SPREAD", Theme.Hex(0xFFD166));
        }
    }
}
