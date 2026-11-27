using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  STRATEGY: one rule for turning "where the diver is" into "how fast I move".
    //  New behaviour means a new class here, never another branch in Enemy.
    public interface IMovementStrategy
    {
        Vector2 ComputeVelocity(in MovementContext context);
    }
}
