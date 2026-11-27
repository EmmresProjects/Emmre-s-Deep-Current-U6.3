namespace DeepCurrent
{
    // Things to remember:
    //  Drift Mine.
    //  It only creeps, it pulses, and it blooms when it reaches you: the contact damage is in the flyweight, the bloom is the reward path with byPlayer off.
    public sealed class EnemyJelly : Enemy
    {
        public override EnemyKind Kind { get { return EnemyKind.Jelly; } }
    }
}
