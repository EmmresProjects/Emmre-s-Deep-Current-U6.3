using UnityEngine;

namespace DeepCurrent
{
    // Base class for every enemy. An enemy knows its own stats, how it touches the diver, and how it looks.
    // It does not know how it moves (the Movement folder owns that), how a bolt is made (BoltSpawner does),
    // or who pays out a kill (IEnemyRewards does).
    // The numbers live on the prefab, and the rules live in the subclass.
    public abstract class Enemy : MonoBehaviour
    {
        const float KnockbackSpeed = 190f;   // How fast the enemy bounces back after touching the diver
        const float PlayerPushSpeed = 170f;  // How hard the enemy shoves the diver

        public abstract EnemyKind Kind { get; }

        [Header("Stats")]
        public float maxHp = 1f;
        public float radius = 15f;
        public int score = 40;
        public float contactDamage = 10f;
        public bool explodesOnContact = false;
        public bool facesTarget = false;

        [Header("Movement (strategy)")]
        public MovementKind movement = MovementKind.Drift;
        [Tooltip("Seconds between random movement swaps on later waves. 0 = never swap.")]
        public float switchInterval = 0f;

        public Vector2 Pos => transform.localPosition;

        // Unit direction from this enemy to the diver, and the distance between them.
        // Both are set every frame before Attack and UpdateVisuals run.
        protected Vector2 ToPlayer = Vector2.up;
        protected float DistanceToPlayer;

        // The systems this enemy works with, refreshed on every spawn.
        protected EnemyServices Services { get; private set; }

        int wave;
        float hp;
        readonly EnemyMovement mover = new EnemyMovement();

        // Called by the factory right after the object leaves the pool.
        public virtual void OnSpawn(int waveNumber, EnemyServices services)
        {
            Services = services;
            wave = waveNumber;
            hp = maxHp + ExtraHpPerWave(waveNumber);

            int swapWave = services.Settings != null ? services.Settings.randomMovementWave : 0;
            mover.Setup(movement, switchInterval, waveNumber, swapWave);

            transform.localScale = Vector3.one;
            transform.localRotation = Quaternion.identity;
            var body = GetComponent<SpriteRenderer>();
            if (body != null) body.color = Color.white;
        }

        protected virtual int ExtraHpPerWave(int waveNumber) => 0;

        protected virtual void Attack(float deltaTime) { }

        protected virtual void UpdateVisuals(float deltaTime)
        {
            if (facesTarget) FaceTarget();
        }

        void Update()
        {
            PlayerController player = Services.Player;
            if (player == null) return;

            float dt = SimTime.Delta;
            UpdateAimAt(player.Pos);

            if (player.Dead)
            {
                transform.localPosition = mover.Coast(dt, Pos, Arena, radius);
            }
            else
            {
                Attack(dt);
                transform.localPosition = mover.Step(BuildContext(dt));
                TouchPlayer(player);
            }

            UpdateVisuals(dt);
        }

        void UpdateAimAt(Vector2 target)
        {
            Vector2 delta = target - Pos;
            float distance = delta.magnitude;
            if (distance < 0.0001f) distance = 1f;

            ToPlayer = delta / distance;
            DistanceToPlayer = distance;
        }

        MovementContext BuildContext(float deltaTime)
        {
            return new MovementContext
            {
                position = Pos,
                toPlayer = ToPlayer,
                distance = DistanceToPlayer,
                dt = deltaTime,
                arena = Arena,
                wave = wave,
                bodyRadius = radius
            };
        }

        static ArenaBounds Arena => CameraFitter.Instance.Bounds;

        void TouchPlayer(PlayerController player)
        {
            GameSettings settings = Services.Settings;
            float playerRadius = settings != null ? settings.playerRadius : 15f;
            float reach = radius + playerRadius - 2f;
            if ((player.Pos - Pos).sqrMagnitude >= reach * reach) return;

            player.Damage(contactDamage);

            if (explodesOnContact)
            {
                Services.Rewards.RewardKill(this, false);
                return;
            }

            mover.Knockback(-ToPlayer * KnockbackSpeed);
            player.AddImpulse(ToPlayer * PlayerPushSpeed);
        }

        public void TakeHit()
        {
            hp--;
            if (hp <= 0f) Services.Rewards.RewardKill(this, true);
        }

        protected void FaceTarget()
        {
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(ToPlayer.y, ToPlayer.x) * Mathf.Rad2Deg);
        }
    }
}
