using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The hex capsule: it bobs, tilts, drifts toward the diver inside 170 units, is collected at 24, blinks for its last three seconds, and lives 12 s.
    //  Collecting it hands a command to the invoker, so this class never knows what a shield or a repair actually does.
    public sealed class SalvageCapsule : MonoBehaviour
    {
        static readonly string[] LetterSprites =
        {
            "spr_cap_repair", "spr_cap_shield", "spr_cap_rapid", "spr_cap_wide"
        };

        CapsuleKind kind;
        Vector2 spot;
        float age;
        float life;

        SpriteRenderer shell;
        SpriteRenderer letter;

        public CapsuleKind Kind { get { return kind; } }
        public Vector2 Position { get { return spot; } }

        public static SalvageCapsule Build(Transform parent)
        {
            var host = new GameObject("SalvageCapsule");
            host.transform.SetParent(parent, false);

            var shell = host.AddComponent<SpriteRenderer>();
            shell.sprite = EnemySprites.Part("spr_capsule");
            shell.sortingOrder = 25;
            shell.color = Theme.Hex(0xFFC24B);

            var letterHost = new GameObject("Letter");
            letterHost.transform.SetParent(host.transform, false);
            var glyph = letterHost.AddComponent<SpriteRenderer>();
            glyph.sortingOrder = 26;

            return host.AddComponent<SalvageCapsule>();
        }

        void Awake()
        {
            shell = GetComponent<SpriteRenderer>();
            Transform glyph = transform.Find("Letter");
            if (glyph != null) letter = glyph.GetComponent<SpriteRenderer>();
        }

        public void Setup(Vector2 position, CapsuleKind capsuleKind, float lifeTime)
        {
            kind = capsuleKind;
            spot = position;
            age = 0f;
            life = lifeTime;

            transform.localPosition = new Vector3(position.x, position.y, 0f);
            SetVisible(true);

            if (letter != null) letter.sprite = EnemySprites.Part(LetterSprites[(int)kind]);
        }

        void SetVisible(bool isOn)
        {
            if (shell != null) shell.enabled = isOn;
            if (letter != null) letter.enabled = isOn;
        }

        // Returns true when the capsule is spent: collected or expired.
        public bool Tick(float deltaTime, float clock, bool live, PlayerController diver, GameSettings settings)
        {
            age += deltaTime;
            life -= deltaTime;
            if (life <= 0f) return true;

            if (live && diver != null && !diver.Dead)
            {
                Vector2 delta = diver.Pos - spot;
                float distanceSq = delta.sqrMagnitude;

                if (distanceSq < settings.capsuleMagnetRadius * settings.capsuleMagnetRadius)
                {
                    float distance = Mathf.Max(0.0001f, Mathf.Sqrt(distanceSq));
                    spot += delta / distance * (settings.capsuleMagnetSpeed * deltaTime);
                }

                if (distanceSq < settings.capsuleCollectRadius * settings.capsuleCollectRadius) return true;
            }

            float bob = Mathf.Sin(clock * 2f + age) * 3f;
            transform.localPosition = new Vector3(spot.x, spot.y + bob, 0f);
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(clock * 1.6f + age) * 0.2f * Mathf.Rad2Deg);

            bool blinkOut = life < settings.capsuleBlinkTime && Mathf.FloorToInt(clock * 8f) % 2 == 0;
            SetVisible(!blinkOut);

            return false;
        }
    }
}
