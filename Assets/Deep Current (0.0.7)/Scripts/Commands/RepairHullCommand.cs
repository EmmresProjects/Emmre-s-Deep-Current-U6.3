using UnityEngine;

namespace DeepCurrent
{
    // COMMAND PATTERN: weld hull plating back on. PlayerController is the receiver of the command.
    public class RepairHullCommand : ICommand
    {
        readonly PlayerController player;
        readonly float amount;
        readonly IAnnouncer announcer;

        public RepairHullCommand(PlayerController player, float amount, IAnnouncer announcer)
        {
            this.player = player;
            this.amount = amount;
            this.announcer = announcer;
        }

        public void Execute()
        {
            player.Heal(amount);
            announcer?.Announce("+" + Mathf.RoundToInt(amount) + " HULL");
        }
    }
}
