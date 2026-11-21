namespace DeepCurrent
{
    // STRATEGY PATTERN: the common contract of every movement behavior.
    // A movement is an interchangeable object, so any enemy can use any strategy,
    // and an enemy can even swap strategies in the middle of a wave.
    // A strategy only works out a velocity. It never moves the enemy itself.
    public interface IMovementStrategy
    {
        UnityEngine.Vector2 ComputeVelocity(in MovementContext ctx);
    }
}
