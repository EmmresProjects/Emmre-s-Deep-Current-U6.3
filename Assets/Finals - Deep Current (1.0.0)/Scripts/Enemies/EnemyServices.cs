namespace DeepCurrent
{
    // Things to remember:
    //  The systems one enemy is allowed to talk to, handed over once by the spawner.
    //  An enemy never looks a system up: if it needs something new it grows a field here.
    public sealed class EnemyServices
    {
        public readonly PlayerController Player;
        public readonly BoltSpawner Bolts;
        public readonly GameSettings Settings;
        public readonly IEnemyRewards Rewards;
        public readonly FxSpawner Fx;

        public EnemyServices(PlayerController player, BoltSpawner bolts, GameSettings settings,
            IEnemyRewards rewards, FxSpawner fx)
        {
            Player = player;
            Bolts = bolts;
            Settings = settings;
            Rewards = rewards;
            Fx = fx;
        }
    }
}
