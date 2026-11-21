using UnityEngine;

namespace DeepCurrent
{
    // Elite: a tanky stalker that spins and erupts in a ring of shards.
    // It only decides when to burst and where each shard starts.
    // The bolt itself comes from BoltSpawner, and the shard look comes from the flyweight factory.
    public class EnemyElite : Enemy
    {
        const float SpinRate = 0.5f;
        const float CoreCounterSpin = 2f;
        const float BurstOffset = 36f;
        const float ShardSpeed = 165f;
        const float ShardLife = 5f;

        [Header("Elite attack")]
        public float burstInterval = 3.4f;
        public int burstShots = 12;

        float spin;
        float burstTimer;

        public override EnemyKind Kind => EnemyKind.Elite;

        // Elites grow with the wave: base hp plus one for every wave.
        protected override int ExtraHpPerWave(int waveNumber) => waveNumber;

        public override void OnSpawn(int waveNumber, EnemyServices services)
        {
            base.OnSpawn(waveNumber, services);
            spin = 0f;
            burstTimer = burstInterval;
        }

        protected override void Attack(float deltaTime)
        {
            spin += deltaTime * SpinRate;
            burstTimer -= deltaTime;
            if (burstTimer > 0f) return;

            burstTimer = burstInterval;
            for (int i = 0; i < burstShots; i++)
            {
                float angle = i / (float)burstShots * Mathf.PI * 2f + spin;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Services.Bolts.FireEnemyBolt(Pos + direction * BurstOffset, direction * ShardSpeed,
                    BoltKind.Shard, ShardLife, Services.Player);
            }
        }

        protected override void UpdateVisuals(float deltaTime)
        {
            // The hull turns slowly. The inner core child turns the other way for a mechanical look.
            transform.localRotation = Quaternion.Euler(0f, 0f, spin * Mathf.Rad2Deg);

            Transform core = transform.childCount > 0 ? transform.GetChild(0) : null;
            if (core != null)
                core.localRotation = Quaternion.Euler(0f, 0f, -spin * CoreCounterSpin * Mathf.Rad2Deg);
        }
    }
}
