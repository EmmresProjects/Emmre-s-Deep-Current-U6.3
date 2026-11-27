using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Aim and fire, and nothing else.
    //  The mouse sets the angle, a held button fires on the cooldown, and rapid/wide come from PlayerPowerups.
    //  HTML: cooldown .16 (.085 rapid), bolt 640 u/s, spread .18 rad, muzzle offset 24, plus drag from the diver's own velocity.
    public class PlayerShooting : MonoBehaviour
    {
        GameSettings settings;
        BoltSpawner bolts;
        EnemySpawner enemies;
        PlayerController diver;

        float cooldown;

        public float Aim { get; private set; } = -Mathf.PI * 0.5f;

        void Awake()
        {
            diver = GetComponent<PlayerController>();
        }

        public void Configure(GameSettings gameSettings, BoltSpawner boltSpawner, EnemySpawner enemySpawner)
        {
            settings = gameSettings;
            bolts = boltSpawner;
            enemies = enemySpawner;
        }

        public void ResetShooting()
        {
            Aim = -Mathf.PI * 0.5f;
            cooldown = 0f;
        }

        public void Tick(float deltaTime, float clock, bool live)
        {
            if (cooldown > 0f) cooldown -= deltaTime;

            InputBridge input = InputBridge.Instance;
            if (!live || input == null || CameraFitter.Instance == null) return;

            Vector3 pointer = CameraFitter.Instance.ScreenToWorld(input.MouseScreenPos);
            Vector2 spot = diver != null ? diver.Pos : Vector2.zero;
            Aim = Mathf.Atan2(pointer.y - spot.y, pointer.x - spot.x);

            bool firing = input.KeyFireHeld || (input.MouseHeld && !input.PointerOverUI());
            if (!firing || cooldown > 0f) return;

            Fire();
        }

        void Fire()
        {
            if (bolts == null || settings == null) return;

            bool rapid = diver != null && diver.Powerups != null && diver.Powerups.RapidActive;
            bool wide = diver != null && diver.Powerups != null && diver.Powerups.SpreadActive;

            cooldown = rapid ? settings.rapidCooldown : settings.fireCooldown;

            int shots = wide ? settings.spreadBoltCount : 1;
            Vector2 spot = diver.Pos;
            Vector2 drift = diver.Velocity * settings.bulletDrag;

            for (int i = 0; i < shots; i++)
            {
                float angle = Aim + (i - (shots - 1) * 0.5f) * settings.spreadAngle;
                Vector2 direction = PlayerController.Direction(angle);
                bolts.FirePlayerBolt(spot + direction * settings.bulletMuzzleOffset,
                    direction * settings.bulletSpeed + drift, angle,
                    enemies != null ? enemies.Alive : null);
            }

            FxSpawner fx = FxSpawner.Instance;
            if (fx != null && fx.Theme != null)
                fx.Spark(spot + PlayerController.Direction(Aim) * 26f, 2, fx.Theme.muzzle, 0.4f);

            if (CameraShaker.Instance != null) CameraShaker.Instance.Shake(settings.fireShake);
            Sfx.Play(SfxId.Fire, 0.55f, 1f);
        }
    }
}
