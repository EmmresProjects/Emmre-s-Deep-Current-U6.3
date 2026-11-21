using UnityEngine;

namespace DeepCurrent
{
    // One floating salvage capsule dropped by a kill.
    // It drifts toward the diver when close, blinks before it expires, and goes back to the pool on pickup.
    // On pickup it asks CapsuleCommands for the right command and lets the invoker run it.
    public class SalvageCapsule : MonoBehaviour
    {
        // The last seconds of life, and how fast the capsule blinks during them.
        const float BlinkFrom = 3f;
        const float BlinkRate = 8f;
        const float MinBlinkOn = 0.5f;

        CapsuleKind kind;
        SpriteRenderer body;
        ObjectPool home;
        PowerUpServices services;
        float lifeLeft;
        float pulse;

        void Awake()
        {
            body = GetComponent<SpriteRenderer>();
        }

        // Called by CapsuleSpawner right after the capsule leaves the pool.
        public void Setup(CapsuleKind capsuleKind, Sprite sprite, float lifeTime, ObjectPool owner,
            PowerUpServices powerUpServices)
        {
            kind = capsuleKind;
            lifeLeft = lifeTime;
            pulse = Random.Range(0f, Mathf.PI * 2f);
            home = owner;
            services = powerUpServices;

            if (sprite != null) body.sprite = sprite;
            body.color = Color.white;
            transform.localScale = Vector3.one;
        }

        void Update()
        {
            float dt = SimTime.Delta;

            lifeLeft -= dt;
            if (lifeLeft <= 0f)
            {
                home.Release(gameObject);
                return;
            }

            pulse += dt;
            float breath = 1f + Mathf.Sin(pulse * 2.4f) * 0.08f;
            transform.localScale = new Vector3(breath, breath, 1f);

            MoveAndCollect(dt);
            BlinkWhenExpiring();
        }

        // Drifts toward the diver inside the magnet range, and is collected inside the touch range.
        void MoveAndCollect(float deltaTime)
        {
            PlayerController player = services.Player;
            if (player == null || player.Dead || services.Settings == null) return;

            GameSettings settings = services.Settings;
            Vector3 position = transform.localPosition;
            Vector2 toDiver = player.Pos - (Vector2)position;
            float distanceSq = toDiver.sqrMagnitude;

            if (distanceSq < settings.capsuleCollectRange * settings.capsuleCollectRange)
            {
                Collect();
                return;
            }

            bool inRange = distanceSq < settings.capsuleMagnetRange * settings.capsuleMagnetRange;
            if (!inRange || distanceSq <= 0.0001f) return;

            position += (Vector3)(toDiver.normalized * (settings.capsuleMagnetSpeed * deltaTime));
            transform.localPosition = position;
        }

        void BlinkWhenExpiring()
        {
            if (lifeLeft > BlinkFrom)
            {
                body.color = Color.white;
                return;
            }

            float alpha = Mathf.FloorToInt(lifeLeft * BlinkRate) % 2 == 0 ? 1f : MinBlinkOn;
            body.color = new Color(1f, 1f, 1f, alpha);
        }

        // COMMAND PATTERN (client): picks the command for this capsule kind and hands it to the invoker.
        void Collect()
        {
            ICommand command = CapsuleCommands.Create(kind, services.Player, services.Player.Powerups,
                services.Settings, services.Announcer);
            services.Commands.Execute(command);
            home.Release(gameObject);
        }
    }
}
