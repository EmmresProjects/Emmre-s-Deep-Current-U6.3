using UnityEngine;

namespace DeepCurrent
{
    // The one time data of a shot: where it starts, where it goes, how long it lives,
    // which shared look it draws, and which pool takes it back.
    // Everything here changes per shot, so none of it belongs in a flyweight.
    public readonly struct BoltShot
    {
        public readonly Vector2 Position;
        public readonly Vector2 Velocity;
        public readonly float Life;
        public readonly BoltFlyweight Look;
        public readonly ObjectPool Pool;

        public BoltShot(Vector2 position, Vector2 velocity, float life, BoltFlyweight look, ObjectPool pool)
        {
            Position = position;
            Velocity = velocity;
            Life = life;
            Look = look;
            Pool = pool;
        }
    }
}
