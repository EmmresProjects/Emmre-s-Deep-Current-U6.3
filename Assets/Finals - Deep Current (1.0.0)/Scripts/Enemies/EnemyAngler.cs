namespace DeepCurrent
{
    // Things to remember:
    //  Angler Drone.
    //  It homes with a strafe wobble (PursueMovement) and turns to face whichever way it is chasing, so it never swims sideways.
    public sealed class EnemyAngler : Enemy
    {
        public override EnemyKind Kind { get { return EnemyKind.Angler; } }
    }
}
