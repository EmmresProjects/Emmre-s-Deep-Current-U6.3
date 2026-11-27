using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Everything both kinds of bolt do: travel, fade out at the arena rim, and come back to a pool.
    //  Whoever fired it decides what it can hit (OnStep), which is why the same class serves the diver's dart and the spitter's ink.
    public abstract class Projectile : MonoBehaviour
    {
        protected Vector2 Velocity { get; private set; }
        protected float LifeLeft { get; private set; }
        protected float Radius { get; private set; }
        protected BoltFlyweight Look { get; private set; }

        SpriteRenderer skin;
        bool live;

        protected virtual float ExitMargin { get { return 60f; } }

        public bool Flying { get { return live; } }
        public Vector2 Position { get { return transform.localPosition; } }

        public void Launch(in BoltShot shot)
        {
            Velocity = shot.Velocity;
            LifeLeft = shot.Life;
            Radius = shot.Radius;
            Look = shot.Look;
            live = true;

            if (skin == null) skin = GetComponent<SpriteRenderer>();
            if (Look != null) Look.Dress(skin);

            transform.localPosition = new Vector3(shot.Position.x, shot.Position.y, 0f);
            transform.localRotation = Quaternion.Euler(0f, 0f, shot.Angle * Mathf.Rad2Deg);
        }

        // Returns true when the bolt is done and should go back to its pool.
        public bool Step(float deltaTime, bool canHit)
        {
            if (!live) return true;

            Vector2 spot = (Vector2)transform.localPosition + Velocity * deltaTime;
            LifeLeft -= deltaTime;

            bool done = LifeLeft <= 0f || IsOutside(spot);
            if (!done && canHit) done = OnStep(spot);

            transform.localPosition = new Vector3(spot.x, spot.y, 0f);
            if (done) live = false;
            return done;
        }

        protected abstract bool OnStep(Vector2 position);

        // A bolt dies on its lifetime or on the rim, exactly as in the HTML loop.
        bool IsOutside(Vector2 spot)
        {
            return spot.x < -HalfWidth - ExitMargin || spot.x > HalfWidth + ExitMargin
                || spot.y < -HalfHeight - ExitMargin || spot.y > HalfHeight + ExitMargin;
        }

        static float HalfWidth
        {
            get { return CameraFitter.Instance != null ? CameraFitter.Instance.Bounds.Half.x : 720f; }
        }

        static float HalfHeight
        {
            get { return CameraFitter.Instance != null ? CameraFitter.Instance.Bounds.Half.y : 405f; }
        }

        protected bool Touches(Vector2 spot, Vector2 target, float targetRadius)
        {
            float reach = targetRadius + Radius;
            return (spot - target).sqrMagnitude < reach * reach;
        }
    }
}
