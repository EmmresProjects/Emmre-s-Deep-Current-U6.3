using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Ink Spitter.
    //  It holds range (KiteMovement) and spits a coral bolt every 1.4 - 2.3 s, but only while the diver is inside 540 units.
    //  HTML: fireT = 1.4 + random * 0.9, bolt speed 240, radius 5, life 4 s.
    public sealed class EnemySpitter : Enemy
    {
        const float ReloadBase = 1.4f;
        const float ReloadJitter = 0.9f;
        const float FireRange = 540f;
        const float BoltSpeed = 240f;
        const float BoltLife = 4f;
        const float BoltRadius = 5f;
        const float MuzzleOffset = 14f;
        const float ChargeWindow = 0.35f;

        float reload;
        float charge;

        public override EnemyKind Kind { get { return EnemyKind.Spitter; } }

        // The rig lights the muzzle while the next bolt is nearly ready.
        public override float ShotCharge { get { return charge > 0f ? 1f : 0f; } }

        public override void OnSpawn(int waveNumber, EnemyServices services, EnemyFlyweight look)
        {
            base.OnSpawn(waveNumber, services, look);
            reload = Random.Range(1f, 2f);
            charge = 0f;
        }

        protected override void Attack(float deltaTime, float distance)
        {
            reload -= deltaTime;
            charge = reload < ChargeWindow ? 1f : 0f;

            if (reload > 0f || distance > FireRange) return;

            reload = ReloadBase + Random.value * ReloadJitter;
            charge = 0f;

            if (Services == null || Services.Bolts == null) return;

            Vector2 direction = AimDirection;
            Services.Bolts.FireEnemyBolt(Pos + direction * MuzzleOffset, direction * BoltSpeed,
                BoltKind.Ink, BoltLife, BoltRadius);
            Sfx.Play(SfxId.Spit, 0.8f, 1f);
        }
    }
}
