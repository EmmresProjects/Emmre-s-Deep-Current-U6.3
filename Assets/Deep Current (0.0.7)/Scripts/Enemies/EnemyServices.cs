namespace DeepCurrent
{
    // The systems one enemy works with while it is alive, handed over every time it leaves the pool.
    // Handing them over on spawn keeps the pooled objects free of stale references.
    public readonly struct EnemyServices
    {
        public readonly PlayerController Player;
        public readonly BoltSpawner Bolts;
        public readonly GameSettings Settings;
        public readonly IEnemyRewards Rewards;

        public EnemyServices(PlayerController player, BoltSpawner bolts, GameSettings settings,
            IEnemyRewards rewards)
        {
            Player = player;
            Bolts = bolts;
            Settings = settings;
            Rewards = rewards;
        }
    }
}
