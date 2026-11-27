using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The HTML build shook the canvas by a decaying amount; this shakes the camera by the same curve.
    //  It is driven by an observer, so the player never calls it directly.
    public class CameraShaker : Singleton<CameraShaker>
    {
        float shake;
        Vector3 home = new Vector3(0f, 0f, -10f);

        protected override void Awake()
        {
            base.Awake();
            home = transform.position;
        }

        public float Cap = 26f;
        public float Decay = 6f;

        public void Configure(float cap, float decay)
        {
            Cap = cap;
            Decay = decay;
        }

        public void Shake(float strength)
        {
            shake = Mathf.Min(shake + strength, Cap);
        }

        public float Amount { get { return shake; } }

        public void Tick(float deltaTime)
        {
            shake *= Mathf.Exp(-Decay * deltaTime);
            if (shake < 0.05f) shake = 0f;

            Vector3 offset = shake > 0f
                ? new Vector3(Random.Range(-shake, shake), Random.Range(-shake, shake), 0f)
                : Vector3.zero;

            transform.position = home + offset;
        }

        public void Reset()
        {
            shake = 0f;
            transform.position = home;
        }
    }
}
