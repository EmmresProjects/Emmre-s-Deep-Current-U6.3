using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  One shot in flight: where it started, how fast, how long it lives, which look it wears and which pool it goes back to.
    //  Plain data, so a bolt never has to ask who fired it.
    public readonly struct BoltShot
    {
        public readonly Vector2 Position;
        public readonly Vector2 Velocity;
        public readonly float Life;
        public readonly float Radius;
        public readonly BoltFlyweight Look;

        public BoltShot(Vector2 position, Vector2 velocity, float life, float radius, BoltFlyweight look)
        {
            Position = position;
            Velocity = velocity;
            Life = life;
            Radius = radius;
            Look = look;
        }

        public float Angle { get { return Mathf.Atan2(Velocity.y, Velocity.x); } }
    }
}
