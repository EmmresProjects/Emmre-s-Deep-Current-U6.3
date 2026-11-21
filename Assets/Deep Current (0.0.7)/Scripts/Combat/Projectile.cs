using UnityEngine;

namespace DeepCurrent
{
    // Base of every bolt. It handles straight travel, lifetime, leaving the arena,
    // and the trip back to its own pool.
    // The look and the hit size come from a shared flyweight, so a bolt only carries
    // the parts that change: its position, its speed and what it can hit.
    public abstract class Projectile : MonoBehaviour
    {
        const float DefaultExitMargin = 60f;

        protected Vector2 Velocity;
        protected float LifeLeft;
        protected float Radius = 5f;

        SpriteRenderer body;
        ObjectPool home;

        // How far outside the screen a bolt may fly before it is removed.
        protected virtual float ExitMargin => DefaultExitMargin;

        protected virtual void Awake()
        {
            body = GetComponent<SpriteRenderer>();
        }

        public void Launch(BoltShot shot)
        {
            transform.localPosition = new Vector3(shot.Position.x, shot.Position.y, 0f);
            Velocity = shot.Velocity;
            LifeLeft = shot.Life;
            Radius = shot.Look.Radius;
            home = shot.Pool;

            shot.Look.Dress(body);
            transform.localScale = Vector3.one * shot.Look.Scale;
        }

        void Update()
        {
            float dt = SimTime.Delta;
            Vector2 pos = (Vector2)transform.localPosition + Velocity * dt;
            LifeLeft -= dt;

            bool done = LifeLeft <= 0f || CameraFitter.Instance.Bounds.IsOutside(pos, ExitMargin);
            if (!done) done = OnStep(pos);

            transform.localPosition = new Vector3(pos.x, pos.y, 0f);
            if (done) home.Release(gameObject);
        }

        // Return true when this bolt should disappear this frame.
        protected abstract bool OnStep(Vector2 pos);
    }
}
