using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Leviathan Shard.
    //  Slow, armoured, and on a 3.4 s ring of twelve shards.
    //  HTML: ang += dt * 0.5 spins the volley, each shard leaves 36 units out at 165 u/s, radius 5, life 5 s.
    public sealed class EnemyElite : Enemy
    {
        const float BurstInterval = 3.4f;
        const int BurstCount = 12;
        const float ShardSpeed = 165f;
        const float ShardLife = 5f;
        const float ShardRadius = 5f;
        const float ShardOffset = 36f;
        const float SpinRate = 0.5f;

        float spin;
        float burst;

        public override EnemyKind Kind { get { return EnemyKind.Elite; } }

        public override float SpinAngle
        {
            get { return spin * Mathf.Rad2Deg; }
        }

        public override void OnSpawn(int waveNumber, EnemyServices services, EnemyFlyweight look)
        {
            base.OnSpawn(waveNumber, services, look);
            spin = Random.Range(0f, Mathf.PI * 2f);
            burst = BurstInterval;
        }

        protected override void Attack(float deltaTime, float distance)
        {
            spin += deltaTime * SpinRate;
            burst -= deltaTime;

            if (burst > 0f) return;

            burst = BurstInterval;
            if (Services == null || Services.Bolts == null) return;

            for (int i = 0; i < BurstCount; i++)
            {
                float angle = i / (float)BurstCount * Mathf.PI * 2f + spin;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Services.Bolts.FireEnemyBolt(Pos + direction * ShardOffset, direction * ShardSpeed,
                    BoltKind.Shard, ShardLife, ShardRadius);
            }

            if (Services.Fx != null) Services.Fx.Spark(Pos, 10, Theme.Hex(0xFFC24B), 0.8f);
            Sfx.Play(SfxId.Shield, 0.6f, 1f);
        }
    }
}
