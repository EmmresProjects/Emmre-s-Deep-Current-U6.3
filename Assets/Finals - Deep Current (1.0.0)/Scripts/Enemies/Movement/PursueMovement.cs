using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Angler Drone.
    //  HTML: sp = min(150 + wave * 8, 260), k = 1 - exp(-2.6 dt), and a strafe of sin(t * 2 + phase) * 40 pushed across the chase direction.
    public sealed class PursueMovement : IMovementStrategy
    {
        const float BaseSpeed = 150f;
        const float SpeedPerWave = 8f;
        const float MaxSpeed = 260f;
        const float Response = 2.6f;
        const float StrafeAmount = 40f;
        const float StrafeRate = 2f;
        const float StrafeShare = 0.4f;

        readonly float phase;

        public PursueMovement(float enemyPhase)
        {
            phase = enemyPhase;
        }

        public Vector2 ComputeVelocity(in MovementContext context)
        {
            float speed = Mathf.Min(BaseSpeed + context.Wave * SpeedPerWave, MaxSpeed);
            float k = 1f - Mathf.Exp(-Response * context.DeltaTime);

            float strafe = Mathf.Sin(context.Time * StrafeRate + phase) * StrafeAmount;
            Vector2 across = new Vector2(-context.ToPlayer.y, context.ToPlayer.x);

            Vector2 wanted = context.ToPlayer * speed + across * (strafe * StrafeShare);
            return context.Velocity + (wanted - context.Velocity) * k;
        }
    }
}
