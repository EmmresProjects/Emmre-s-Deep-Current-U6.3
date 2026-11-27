using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Drift Mine.
    //  HTML: sp = 14 + wave * 1.2, velocity eased in by dt * 1.2.
    //  It never aims, it just keeps coming, which is what makes it a mine.
    public sealed class DriftMovement : IMovementStrategy
    {
        const float BaseSpeed = 14f;
        const float SpeedPerWave = 1.2f;
        const float Ease = 1.2f;

        public Vector2 ComputeVelocity(in MovementContext context)
        {
            float speed = BaseSpeed + context.Wave * SpeedPerWave;
            Vector2 wanted = context.ToPlayer * speed;
            return context.Velocity + (wanted - context.Velocity) * (context.DeltaTime * Ease);
        }
    }
}
