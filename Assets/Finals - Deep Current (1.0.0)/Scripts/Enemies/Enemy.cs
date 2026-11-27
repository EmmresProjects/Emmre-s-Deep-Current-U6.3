using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The rules one hostile body obeys: where it is, how hard it is to kill, what touching it costs, and which movement rule it follows.
    //  It does not know how it looks (EnemyRig poses it from AimDirection in LateUpdate), how a bolt is made (BoltSpawner), or who pays for a kill (IEnemyRewards).
    //  FLYWEIGHT: the numbers and art per kind come from EnemyFlyweight, shared by every body of that kind; only position, hull left and phase belong to this body.
    public abstract class Enemy : MonoBehaviour
    {
        const float KnockbackSpeed = 190f;    // How hard the body bounces off the diver.
        const float PlayerPushSpeed = 170f;   // How hard it shoves the diver.
        const float WallMargin = 15f;         // How far a body keeps its centre off the wall.
        const int HitSparkCount = 3;
        const float HitSparkPower = 0.5f;
        const float HitFlashTime = 0.12f;

        public EnemyFlyweight Look { get; private set; }

        public abstract EnemyKind Kind { get; }

        public float Radius { get { return Look != null ? Look.Radius : 15f; } }
        public int Score { get { return Look != null ? Look.Score : 0; } }
        public float Hull { get; private set; }
        public float HullPercent { get { return Look != null && Look.BaseHp > 0f ? Mathf.Clamp01(Hull / MaxHull) : 0f; } }
        public float MaxHull { get; private set; }

        public Vector2 Pos { get { return transform.localPosition; } }
        public Vector2 Velocity { get; protected set; }
        public Vector2 AimDirection { get; private set; }
        public float AimDistance { get; private set; }
        public float Phase { get; private set; }
        public float Clock { get; private set; }

        // What the rig reads to pose the body.
        // Written before anything else can fail, so a body still turns to face the diver on a frame where an attack or a reward throws.
        public virtual float SpinAngle { get { return 0f; } }
        public virtual float ShotCharge { get { return 0f; } }

        public EnemyRig View { get; private set; }
        protected EnemyServices Services { get; private set; }
        protected IMovementStrategy Movement { get; private set; }

        int wave;
        float flash;

        public bool Dying { get; private set; }
        public float FlashAmount { get { return flash; } }

        // Called by the factory the moment the body leaves its pool.
        public virtual void OnSpawn(int waveNumber, EnemyServices services, EnemyFlyweight look)
        {
            Services = services;
            Look = look;
            wave = waveNumber;

            float extra = ExtraHullPerWave(waveNumber);
            MaxHull = (look != null ? look.BaseHp : 1f) + extra;
            Hull = MaxHull;

            Phase = Random.Range(0f, Mathf.PI * 2f);
            Clock = 0f;
            Velocity = Vector2.zero;
            AimDirection = Vector2.right;
            AimDistance = 0f;
            Dying = false;
            flash = 0f;

            Movement = MovementStrategies.Create(MovementKindFor(Kind), Phase);

            View = EnemyRig.Attach(this);
            View.Dress(Kind, look != null ? look.SortingOrder : 17);
            View.Pop();
        }

        // Anglers and spitters get tougher every third wave, the elite every wave.
        protected virtual float ExtraHullPerWave(int waveNumber)
        {
            switch (Kind)
            {
                case EnemyKind.Angler:
                case EnemyKind.Spitter:
                    return Mathf.FloorToInt(waveNumber / 3f);
                case EnemyKind.Elite:
                    return waveNumber;
                default:
                    return 0f;
            }
        }

        static MovementKind MovementKindFor(EnemyKind kind)
        {
            switch (kind)
            {
                case EnemyKind.Angler: return MovementKind.Pursue;
                case EnemyKind.Spitter: return MovementKind.Kite;
                case EnemyKind.Elite: return MovementKind.Stalk;
                default: return MovementKind.Drift;
            }
        }

        // One frame of this body.
        // The spawner calls it while the run is live.
        public void Tick(float deltaTime)
        {
            Clock += deltaTime;
            if (flash > 0f) flash -= deltaTime;

            Vector2 toPlayer = Steering(out float distance);
            AimDirection = toPlayer;
            AimDistance = distance;

            Vector2 wanted = Movement.ComputeVelocity(new MovementContext(
                Pos, toPlayer, distance, Clock, deltaTime, Velocity, Bounds, wave, Radius));

            Velocity = wanted;
            Move(deltaTime);

            if (Services != null && Services.Player != null && !Services.Player.Dead) Attack(deltaTime, distance);
            TouchDiver(toPlayer, distance);
        }

        ArenaBounds Bounds
        {
            get
            {
                return CameraFitter.Instance != null
                    ? CameraFitter.Instance.Bounds
                    : new ArenaBounds(720f, 405f);
            }
        }

        Vector2 Steering(out float distance)
        {
            Vector2 spot = Pos;
            Vector2 player = Services != null && Services.Player != null ? Services.Player.Pos : Vector2.zero;

            Vector2 delta = player - spot;
            distance = delta.magnitude;
            if (distance < 0.0001f)
            {
                distance = 1f;
                return Vector2.right;
            }
            return delta / distance;
        }

        void Move(float deltaTime)
        {
            Vector2 spot = Pos + Velocity * deltaTime;

            float safeX = Mathf.Min(Radius + WallMargin, Bounds.Width * 0.35f);
            float safeY = Mathf.Min(Radius + WallMargin, Bounds.Height * 0.35f);
            spot = Bounds.Clamp(spot, new Vector2(safeX, safeY));

            transform.localPosition = new Vector3(spot.x, spot.y, 0f);
        }

        // Kinds that attack override this; the rest just keep coming.
        protected virtual void Attack(float deltaTime, float distance) { }

        void TouchDiver(Vector2 toPlayer, float distance)
        {
            if (Services == null || Services.Player == null || Services.Player.Dead) return;

            float reach = Radius + (Services.Settings != null ? Services.Settings.playerRadius : 15f) - 2f;
            if (distance >= reach) return;

            Services.Player.Damage(Look != null ? Look.ContactDamage : 10f);

            if (Look != null && Look.ExplodesOnContact)
            {
                Dying = true;
                if (Services.Rewards != null) Services.Rewards.RewardKill(this, false);
                return;
            }

            // Everything else bounces off and shoves the diver.
            Velocity = -toPlayer * KnockbackSpeed;
            Services.Player.AddImpulse(toPlayer * PlayerPushSpeed);
        }

        // Called by a player bolt that lands.
        // A body that runs out of hull is paid out once.
        public void TakeHit(float damage = 1f)
        {
            if (Dying) return;

            Hull -= damage;
            flash = HitFlashTime;

            if (Services != null)
            {
                Sfx.Play(SfxId.Hit, 0.7f, 1f);
                if (Services.Fx != null) Services.Fx.Spark(Pos, HitSparkCount, Services.Fx.Theme.hitSpark, HitSparkPower);
            }

            if (Hull > 0f) return;

            Dying = true;
            if (Services != null && Services.Rewards != null) Services.Rewards.RewardKill(this, true);
        }

        public bool Flashing { get { return flash > 0f; } }
    }
}
