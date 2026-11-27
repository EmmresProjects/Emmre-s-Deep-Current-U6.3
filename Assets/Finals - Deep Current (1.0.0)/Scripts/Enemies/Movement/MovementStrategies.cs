namespace DeepCurrent
{
    // Things to remember:
    //  STRATEGY (factory): the one place a movement name becomes a rule object.
    //  The phase is the enemy's own, so two anglers never wobble in step.
    public static class MovementStrategies
    {
        public static IMovementStrategy Create(MovementKind kind, float phase)
        {
            switch (kind)
            {
                case MovementKind.Pursue: return new PursueMovement(phase);
                case MovementKind.Kite: return new KiteMovement(phase);
                case MovementKind.Stalk: return new StalkMovement();
                default: return new DriftMovement();
            }
        }
    }
}
