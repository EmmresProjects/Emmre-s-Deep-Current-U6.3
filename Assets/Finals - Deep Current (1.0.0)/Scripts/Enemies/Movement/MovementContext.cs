using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Everything a movement rule is allowed to read, handed over by value.
    //  A rule is stateless: the previous velocity travels in, the new one travels out.
    public readonly struct MovementContext
    {
        public readonly Vector2 Position;
        public readonly Vector2 ToPlayer;     // Normalised direction to the diver.
        public readonly float Distance;
        public readonly float Time;           // Wall clock, seconds.
        public readonly float DeltaTime;
        public readonly Vector2 Velocity;     // Velocity from the previous frame.
        public readonly ArenaBounds Arena;
        public readonly int Wave;
        public readonly float BodyRadius;

        public MovementContext(Vector2 position, Vector2 toPlayer, float distance, float time, float deltaTime,
            Vector2 velocity, ArenaBounds arena, int wave, float bodyRadius)
        {
            Position = position;
            ToPlayer = toPlayer;
            Distance = distance;
            Time = time;
            DeltaTime = deltaTime;
            Velocity = velocity;
            Arena = arena;
            Wave = wave;
            BodyRadius = bodyRadius;
        }

        // The wall band the spitter uses to decide it has been cornered.
        public bool NearEdge { get { return Arena.IsNearEdge(Position, 75f); } }
    }
}
