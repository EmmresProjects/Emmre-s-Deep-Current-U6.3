using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  DSV-07 "Mantis".
    //  The whole of updatePlayer(), fire() and damagePlayer() from the HTML build lives across three files now: this one owns where the diver is and what hurts it, PlayerShooting owns aim and fire, PlayerPowerups owns the timers.
    //  It reports hull changes to a HullSubject (observer) instead of calling the HUD, the audio and the camera itself, so nothing here knows the UI exists.
    public class PlayerController : MonoBehaviour
    {
        const float ExhaustSpeed = 60f;         // Bubbles start once the diver is moving.
        const float ExhaustChance = 22f;        // Up to 22 bubbles a second.
        const float BlinkRate = 20f;
        const float ShieldSpin = 2.4f;

        GameSettings settings;
        HullSubject hull;
        FxSpawner fx;

        SpriteRenderer body;
        SpriteRenderer shieldRing;

        Vector2 velocity;
        float iFrameClock;
        Color paint = Color.white;      // The bay choice, the one per-player part of the look.

        public float Hp { get; private set; }
        public float Iframes { get { return iFrameClock; } }
        public bool Dead { get; private set; }
        public Vector2 Pos { get; private set; }
        public Vector2 Velocity { get { return velocity; } }
        public float Radius { get { return settings != null ? settings.playerRadius : 15f; } }
        public float Aim { get { return Shooting != null ? Shooting.Aim : -Mathf.PI * 0.5f; } }
        public float HullPercent { get { return settings != null ? Mathf.Clamp01(Hp / settings.playerMaxHp) : 1f; } }

        public PlayerShooting Shooting { get; private set; }
        public PlayerPowerups Powerups { get; private set; }

        void Awake()
        {
            body = GetComponent<SpriteRenderer>();
            Transform ring = transform.Find("Shield");
            if (ring != null) shieldRing = ring.GetComponent<SpriteRenderer>();

            Powerups = GetComponent<PlayerPowerups>();
            if (Powerups == null) Powerups = gameObject.AddComponent<PlayerPowerups>();

            Shooting = GetComponent<PlayerShooting>();
            if (Shooting == null) Shooting = gameObject.AddComponent<PlayerShooting>();
        }

        public void Configure(GameSettings gameSettings, HullSubject hullSubject, FxSpawner effects)
        {
            settings = gameSettings;
            hull = hullSubject;
            fx = effects;
        }

        public void ResetPlayer()
        {
            Pos = Vector2.zero;
            velocity = Vector2.zero;
            Hp = settings != null ? settings.playerMaxHp : 100f;
            iFrameClock = 0f;
            Dead = false;

            Powerups.ResetPowerups();
            Shooting.ResetShooting();

            if (body != null)
            {
                body.enabled = true;
                body.color = paint;
            }
            if (shieldRing != null) shieldRing.enabled = false;

            ApplyTransform();
        }

        // One frame of the diver. live is false on the title, the pause card and after death.
        public void Tick(float deltaTime, float clock, bool live)
        {
            if (iFrameClock > 0f) iFrameClock -= deltaTime;
            Powerups.Tick(deltaTime);

            Vector2 thrust = Vector2.zero;
            if (!Dead && live && InputBridge.Instance != null)
            {
                thrust = InputBridge.Instance.MoveAxis;
                if (thrust.sqrMagnitude > 1f) thrust = thrust.normalized;
            }

            float ease = 1f - Mathf.Exp(-(settings != null ? settings.playerAccel : 8f) * deltaTime);
            float topSpeed = settings != null ? settings.playerMaxSpeed : 330f;

            velocity.x += (thrust.x * topSpeed - velocity.x) * ease;
            velocity.y += (thrust.y * topSpeed - velocity.y) * ease;
            Pos += velocity * deltaTime;

            float padding = settings != null ? settings.arenaPadding : 20f;
            ArenaBounds arena = CameraFitter.Instance != null ? CameraFitter.Instance.Bounds : new ArenaBounds(720f, 405f);
            Pos = arena.Clamp(Pos, new Vector2(padding, padding));

            if (live && !Dead)
            {
                Shooting.Tick(deltaTime, clock, live);
                Exhaust(deltaTime);
            }

            ApplyTransform();
            Paint(clock);
        }

        void Exhaust(float deltaTime)
        {
            if (fx == null || velocity.magnitude <= ExhaustSpeed) return;
            if (Random.value > deltaTime * ExhaustChance) return;

            fx.Bubble(Pos - Direction(Shooting.Aim) * 18f);
        }

        void ApplyTransform()
        {
            transform.localPosition = new Vector3(Pos.x, Pos.y, 0f);
            transform.localRotation = Quaternion.Euler(0f, 0f, Shooting.Aim * Mathf.Rad2Deg);
        }

        // I-frame blink and the shield ring, both timed off the wall clock exactly as before.
        // The blink fades the paint that the bay picked, never a hard white, or the hull would
        // go back to the default colour on the first frame of every dive.
        void Paint(float clock)
        {
            if (body != null && !Dead)
            {
                bool blink = iFrameClock > 0f && Mathf.FloorToInt(clock * BlinkRate) % 2 == 0;
                body.color = blink ? new Color(paint.r, paint.g, paint.b, 0.35f) : paint;
            }

            if (shieldRing == null) return;

            bool shielded = Powerups != null && Powerups.ShieldActive && !Dead;
            shieldRing.enabled = shielded;
            if (!shielded) return;

            shieldRing.transform.localRotation = Quaternion.Euler(0f, 0f, clock * ShieldSpin * Mathf.Rad2Deg);
            shieldRing.color = new Color(0.353f, 0.941f, 1f, 0.5f + 0.3f * Mathf.Sin(clock * 6f));
        }

        public static Vector2 Direction(float angle)
        {
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }

        // The damagePlayer() path: a live shield eats the hit, i-frames eat the rest.
        public void Damage(float amount)
        {
            if (Dead || iFrameClock > 0f) return;

            if (Powerups != null && Powerups.ShieldActive)
            {
                iFrameClock = 0.15f;
                if (hull != null) hull.Report(HullEventKind.Absorbed, amount, HullPercent);
                return;
            }

            Hp -= amount;
            iFrameClock = settings != null ? settings.iframeTime : 0.9f;
            if (Hp <= 0f) Hp = 0f;

            // The killing blow still lands: flash, sting and knock play before the burst, which is the order damagePlayer() used in the HTML build.
            if (hull != null) hull.Report(HullEventKind.Damaged, amount, HullPercent);

            if (Hp <= 0f) Kill();
        }

        public void Heal(float amount)
        {
            float top = settings != null ? settings.playerMaxHp : 100f;
            Hp = Mathf.Min(top, Hp + amount);
            if (hull != null) hull.Report(HullEventKind.Healed, amount, HullPercent);
        }

        public void AddImpulse(Vector2 impulse)
        {
            velocity += impulse;
        }

        void Kill()
        {
            Dead = true;
            if (body != null) body.enabled = false;
            if (shieldRing != null) shieldRing.enabled = false;
            if (hull != null) hull.Report(HullEventKind.Died, 0f, 0f);
        }

        // Swaps the hull art without touching anything else, so the bay can re-dress a diver.
        public void ApplyLook(HullFlyweight look, Color paintColor)
        {
            if (look == null || body == null) return;

            paint = paintColor;
            look.Dress(body, paint);
        }

        // Puts the diver somewhere without any of the usual knock-on effects.
        // Used by the dive reset and by the headless check, never by combat.
        public void Reposition(Vector2 spot)
        {
            Pos = spot;
            transform.localPosition = new Vector3(spot.x, spot.y, 0f);
            velocity = Vector2.zero;
        }

        public void Show(bool isOn)
        {
            gameObject.SetActive(isOn);
            if (isOn) return;

            transform.localPosition = Vector3.zero;
            if (body != null) body.enabled = true;
        }
    }
}
