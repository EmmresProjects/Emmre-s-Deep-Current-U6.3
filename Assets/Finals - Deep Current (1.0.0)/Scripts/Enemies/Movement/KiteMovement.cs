using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Ink Spitter.
    //  HTML: it wants to keep 300 units of water between you and it, and it gives up on that when it is pinned to a wall.
    //  It leans with 110 units of thrust and a 70 unit strafe at 0.9 rad/s, eased in with 1 - exp(-3 dt).
    public sealed class KiteMovement : IMovementStrategy
    {
        const float PreferredRange = 300f;
        const float Thrust = 110f;
        const float StrafeThrust = 70f;
        const float StrafeRate = 0.9f;
        const float Response = 3f;

        readonly float phase;

        public KiteMovement(float enemyPhase)
        {
            phase = enemyPhase;
        }

        public Vector2 ComputeVelocity(in MovementContext context)
        {
            bool cornered = context.NearEdge;
            float want = (context.Distance > PreferredRange || cornered) ? 1f : -1f;
            float k = 1f - Mathf.Exp(-Response * context.DeltaTime);

            Vector2 across = new Vector2(-context.ToPlayer.y, context.ToPlayer.x);
            float strafe = Mathf.Sin(context.Time * StrafeRate + phase) * StrafeRate;

            Vector2 wanted = context.ToPlayer * (Thrust * want) + across * (StrafeThrust * strafe);
            return context.Velocity + (wanted - context.Velocity) * k;
        }
    }
}
