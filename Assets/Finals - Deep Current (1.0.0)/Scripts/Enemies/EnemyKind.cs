namespace DeepCurrent
{
    // Things to remember:
    //  The four abyssal hostiles, in the order the HTML build listed them.
    //  The enemy catalog is keyed by this, the wave builder picks from it, and the telegraph, the flyweight factory and the score table all agree on it.
    public enum EnemyKind
    {
        Jelly = 0,      // Drift Mine.
        Angler = 1,     // Angler Drone.
        Spitter = 2,    // Ink Spitter.
        Elite = 3       // Leviathan Shard.
    }
}
