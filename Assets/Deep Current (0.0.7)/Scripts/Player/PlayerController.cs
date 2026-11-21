using UnityEngine;

namespace DeepCurrent
{
    // Movement, health and death only.
    // Aiming and firing sit in PlayerShooting, the power up timers sit in PlayerPowerups,
    // and the hull look is applied by DiverWardrobe.
    [DefaultExecutionOrder(-10)]
    public class PlayerController : MonoBehaviour
    {
        public float Hp { get; private set; }
        public float Iframes { get; private set; }
        public bool Dead { get; private set; }
        public Vector2 Pos { get; private set; }
        public Vector2 Velocity { get; private set; }

        public PlayerPowerups Powerups { get; private set; }
        public PlayerShooting Shooting { get; private set; }

        GameSettings settings;
        SpriteRenderer body;

        void Awake()
        {
            body = GetComponent<SpriteRenderer>();
            Shooting = GetComponent<PlayerShooting>();
            Powerups = GetComponent<PlayerPowerups>();
        }

        public void Configure(GameSettings gameSettings)
        {
            settings = gameSettings;
        }

        public void ResetPlayer()
        {
            Pos = Vector2.zero;
            Velocity = Vector2.zero;
            Hp = settings != null ? settings.playerMaxHp : 100f;
            Iframes = 0f;
            Dead = false;

            if (body != null) body.enabled = true;
            transform.localPosition = new Vector3(Pos.x, Pos.y, 0f);

            if (Shooting != null) Shooting.ResetShooting();
            if (Powerups != null) Powerups.ResetPowerups();
        }

        void Update()
        {
            if (settings == null) return;

            float dt = SimTime.Delta;
            Iframes = Mathf.Max(0f, Iframes - dt);

            Vector2 target = ReadMoveInput();

            // Smooth acceleration toward the wanted speed. The exp keeps it the same on any frame rate.
            float blend = 1f - Mathf.Exp(-settings.playerAccel * dt);
            Velocity += (target * settings.playerMaxSpeed - Velocity) * blend;

            // Stay inside what the camera sees.
            Vector2 padding = new Vector2(settings.arenaPadding, settings.arenaPadding);
            Pos = CameraFitter.Instance.Bounds.Clamp(Pos + Velocity * dt, padding);
            transform.localPosition = new Vector3(Pos.x, Pos.y, 0f);
        }

        // The wanted direction from the input, normalized. Zero when the diver cannot move.
        Vector2 ReadMoveInput()
        {
            if (Dead) return Vector2.zero;

            Vector2 target = InputBridge.Instance.MoveAxis;
            if (target.sqrMagnitude > 1f) target.Normalize();
            return target;
        }

        // Hurts the diver. A hit during invincibility frames or under the shield is ignored.
        public void Damage(float amount)
        {
            if (Dead || Iframes > 0f) return;
            if (Powerups != null && Powerups.ShieldActive) return;

            Hp = Mathf.Max(0f, Hp - amount);
            Iframes = settings != null ? settings.iframeTime : 0.9f;

            if (Hp > 0f) return;

            Dead = true;
            if (body != null) body.enabled = false;
        }

        // Welds hull back on. The cap is the max hull from the settings asset.
        public void Heal(float amount)
        {
            if (Dead) return;

            float maxHp = settings != null ? settings.playerMaxHp : 100f;
            Hp = Mathf.Min(maxHp, Hp + amount);
        }

        public void AddImpulse(Vector2 impulse)
        {
            Velocity += impulse;
        }

        // Called by DiverWardrobe when the saved look or a new look is applied.
        // The hull is the shared flyweight and the paint is this diver's own tint.
        public void ApplyLook(HullFlyweight hull, Color paint)
        {
            if (hull == null)
            {
                if (body != null) body.color = paint;
                return;
            }

            hull.Dress(body, paint);
            transform.localScale = Vector3.one * hull.Scale;
        }
    }
}
