namespace DeepCurrent
{
    // Things to remember:
    //  "S SHIELD" capsule: six seconds of untouchable hull.
    public sealed class ShieldCommand : ICommand
    {
        readonly PlayerController diver;
        readonly float seconds;
        readonly System.Action<string, UnityEngine.Color> announce;

        public ShieldCommand(PlayerController player, float duration, System.Action<string, UnityEngine.Color> announcer)
        {
            diver = player;
            seconds = duration;
            announce = announcer;
        }

        public void Execute()
        {
            if (diver == null || diver.Powerups == null) return;

            diver.Powerups.ActivateShield(seconds);
            if (announce != null) announce("SHIELD ONLINE", Theme.Hex(0x5AF0FF));
        }
    }
}
