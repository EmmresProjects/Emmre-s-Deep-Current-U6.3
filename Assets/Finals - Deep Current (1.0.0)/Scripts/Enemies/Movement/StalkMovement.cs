using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Leviathan Shard.
    //  HTML: vx += (nx * 46 - vx) * dt, so it accelerates slowly and never stops.
    //  The threat is the volley, not the body.
    public sealed class StalkMovement : IMovementStrategy
    {
        const float Speed = 46f;

        public Vector2 ComputeVelocity(in MovementContext context)
        {
            Vector2 wanted = context.ToPlayer * Speed;
            return context.Velocity + (wanted - context.Velocity) * context.DeltaTime;
        }
    }
}
