using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  A glowing mote.
    //  It is flung out of a kill, is pulled in inside 150 units, is collected at 20 for +15 salvage, and its velocity dies off as exp(-2 dt).
    public sealed class SalvageOrb : MonoBehaviour
    {
        const string CorePath = "spr_orb_core";
        const string GlowPath = "spr_orb_glow";

        OrbField owner;

        SpriteRenderer glow;

        Vector2 velocity;
        Vector2 spot;
        float phase;

        public Vector2 Position { get { return spot; } }

        public static SalvageOrb Build(Transform parent)
        {
            var host = new GameObject("SalvageOrb");
            host.transform.SetParent(parent, false);

            var skin = host.AddComponent<SpriteRenderer>();
            skin.sprite = EnemySprites.Part(CorePath);
            skin.sortingOrder = 24;

            var glowHost = new GameObject("Glow");
            glowHost.transform.SetParent(host.transform, false);
            var halo = glowHost.AddComponent<SpriteRenderer>();
            halo.sprite = EnemySprites.Part(GlowPath);
            halo.sortingOrder = 23;
            halo.color = new Color(0.361f, 0.969f, 0.878f, 0.35f);
            glowHost.transform.localScale = Vector3.one * 2.2f;

            return host.AddComponent<SalvageOrb>();
        }

        void Awake()
        {
            Transform halo = transform.Find("Glow");
            if (halo != null) glow = halo.GetComponent<SpriteRenderer>();
        }

        public void Setup(Vector2 position, OrbField field)
        {
            owner = field;
            spot = position;
            phase = Random.Range(0f, Mathf.PI * 2f);

            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(30f, 90f);
            velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;

            transform.localPosition = new Vector3(position.x, position.y, 0f);
        }

        // Returns true when the mote is gone: collected or expired.
        public bool Tick(float deltaTime, float clock, bool live, PlayerController diver, GameSettings settings)
        {
            float magnet = settings.orbMagnetRadius;
            float collect = settings.orbCollectRadius;

            if (live && diver != null && !diver.Dead)
            {
                Vector2 delta = diver.Pos - spot;
                float distanceSq = delta.sqrMagnitude;

                if (distanceSq < magnet * magnet)
                {
                    float distance = Mathf.Max(0.0001f, Mathf.Sqrt(distanceSq));
                    velocity += delta / distance * (settings.orbMagnetAccel * deltaTime);
                }

                if (distanceSq < collect * collect)
                {
                    if (owner != null) owner.Collect(this);
                    return true;
                }
            }

            velocity *= Mathf.Exp(-settings.orbDrag * deltaTime);
            spot += velocity * deltaTime;

            transform.localPosition = new Vector3(spot.x, spot.y, 0f);
            if (glow != null)
                glow.transform.localPosition = new Vector3(0f, Mathf.Sin(clock * 3f + phase) * 2f, 0f);

            return false;
        }
    }
}
