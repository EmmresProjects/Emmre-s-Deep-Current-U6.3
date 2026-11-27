namespace DeepCurrent
{
    // Things to remember:
    //  What a salvage pickup is allowed to touch: the diver, the command invoker that applies its effect, the numbers, and the announcer that writes over the diver.
    public sealed class PowerUpServices
    {
        public readonly PlayerController Player;
        public readonly CommandInvoker Commands;
        public readonly GameSettings Settings;
        public readonly FxSpawner Fx;

        public PowerUpServices(PlayerController player, CommandInvoker commands, GameSettings settings, FxSpawner fx)
        {
            Player = player;
            Commands = commands;
            Settings = settings;
            Fx = fx;
        }

        // A capsule's effect, announced in the world where it was picked up.
        public void Announce(string text, UnityEngine.Color color, UnityEngine.Vector2 spot)
        {
            if (Fx != null) Fx.Text(spot + new UnityEngine.Vector2(0f, 20f), text, color);
        }
    }
}
