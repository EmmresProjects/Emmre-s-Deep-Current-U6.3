using UnityEngine;

namespace DeepCurrent
{
    // Spitter: keeps its distance and fires aimed ink blobs.
    // It only decides when to shoot and where the blob starts.
    // BoltSpawner makes the bolt and the ink look comes from the flyweight factory.
    public class EnemySpitter : Enemy
    {
        const float FirstShotMin = 1f;
        const float FirstShotMax = 2f;
        const float ReloadMin = 1.4f;
        const float ReloadRandom = 0.9f;
        const float MuzzleOffset = 14f;
        const float BoltSpeed = 240f;
        const float BoltLife = 4f;

        [Header("Spitter attack")]
        public float shotRange = 540f;

        float reloadTimer;

        public override EnemyKind Kind => EnemyKind.Spitter;

        public override void OnSpawn(int waveNumber, EnemyServices services)
        {
            base.OnSpawn(waveNumber, services);
            reloadTimer = Random.Range(FirstShotMin, FirstShotMax);
        }

        protected override void Attack(float deltaTime)
        {
            reloadTimer -= deltaTime;
            if (reloadTimer > 0f || DistanceToPlayer >= shotRange) return;

            reloadTimer = ReloadMin + Random.value * ReloadRandom;
            Services.Bolts.FireEnemyBolt(Pos + ToPlayer * MuzzleOffset, ToPlayer * BoltSpeed,
                BoltKind.Ink, BoltLife, Services.Player);
        }
    }
}
