namespace DeepCurrent
{
    // Things to remember:
    //  "+ HULL" capsule: welds 35 integrity back on and says so over the diver.
    public sealed class RepairHullCommand : ICommand
    {
        readonly PlayerController diver;
        readonly float amount;
        readonly System.Action<string, UnityEngine.Color> announce;

        public RepairHullCommand(PlayerController player, float repairAmount,
            System.Action<string, UnityEngine.Color> announcer)
        {
            diver = player;
            amount = repairAmount;
            announce = announcer;
        }

        public void Execute()
        {
            if (diver == null) return;

            diver.Heal(amount);
            if (announce != null) announce("+" + (int)amount + " HULL", Theme.Hex(0x9DFF8A));
        }
    }
}
