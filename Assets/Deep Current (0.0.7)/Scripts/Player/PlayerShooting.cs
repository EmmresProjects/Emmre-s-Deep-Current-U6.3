using UnityEngine;

namespace DeepCurrent
{
    // Aiming and firing only.
    // The bolt look and the bolt object come from BoltSpawner, and the targets come from EnemySpawner,
    // so this script holds no shooting rules of its own.
    public class PlayerShooting : MonoBehaviour
    {
        const float MuzzleOffset = 24f;
        const float MomentumShare = 0.3f;

        public float Aim { get; private set; } = -Mathf.PI * 0.5f;

        GameSettings settings;
        BoltSpawner bolts;
        EnemySpawner enemies;
        PlayerController player;
        float fireCooldown;

        void Awake()
        {
            player = GetComponent<PlayerController>();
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
            fireCooldown = 0f;
            transform.localRotation = Quaternion.Euler(0f, 0f, Aim * Mathf.Rad2Deg);
        }

        void Update()
        {
            float dt = SimTime.Delta;

            // Time is frozen while the game is paused, so the trigger waits as well.
            if (dt <= 0f || player == null || player.Dead || settings == null) return;

            fireCooldown -= dt;

            InputBridge input = InputBridge.Instance;
            Vector3 mouseWorld = CameraFitter.Instance.ScreenToWorld(input.MouseScreenPos);
            Aim = Mathf.Atan2(mouseWorld.y - player.Pos.y, mouseWorld.x - player.Pos.x);
            transform.localRotation = Quaternion.Euler(0f, 0f, Aim * Mathf.Rad2Deg);

            bool firing = input.KeyFireHeld || (input.MouseHeld && !input.PointerOverUI());
            if (firing && fireCooldown <= 0f) Fire();
        }

        void Fire()
        {
            PlayerPowerups powerups = player.Powerups;
            bool rapid = powerups != null && powerups.RapidActive;
            bool spread = powerups != null && powerups.SpreadActive;

            fireCooldown = rapid ? settings.rapidCooldown : settings.fireCooldown;

            // Rapid fire shortens the cooldown. Wide spread fires several bolts in one shot.
            int shots = spread ? settings.spreadBoltCount : 1;
            for (int i = 0; i < shots; i++)
            {
                float angle = Aim + (i - (shots - 1) * 0.5f) * settings.spreadAngle;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                bolts.FirePlayerBolt(
                    player.Pos + direction * MuzzleOffset,
                    direction * settings.bulletSpeed + player.Velocity * MomentumShare,
                    angle,
                    enemies.Alive);
            }
        }
    }
}
