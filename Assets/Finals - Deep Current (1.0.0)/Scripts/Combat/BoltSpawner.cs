using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Owns both bolt pools and the flight clock.
    //  The HTML build kept two arrays and walked them each frame; this is the same loop with pooled objects and a flyweight per look.
    //  It fires and it steps.
    //  What a bolt hits is still the bolt's own business.
    public sealed class BoltSpawner
    {
        readonly ObjectPool playerBolts;
        readonly ObjectPool enemyBolts;
        readonly List<Projectile> flying = new List<Projectile>();
        readonly BoltFlyweightFactory looks;
        readonly GameSettings settings;

        PlayerController diver;

        public int LiveCount { get { return flying.Count; } }
        public int SharedLooks { get { return looks.SharedCount; } }

        public BoltSpawner(GameObject playerBulletPrefab, GameObject enemyBulletPrefab, Transform world,
            BoltFlyweightFactory lookFactory, GameSettings gameSettings)
        {
            looks = lookFactory;
            settings = gameSettings;

            playerBolts = new ObjectPool(playerBulletPrefab, world, 32);
            enemyBolts = new ObjectPool(enemyBulletPrefab, world, 32);
        }

        // The diver is handed over once so hostile bolts know what they are hunting.
        public void Configure(PlayerController player)
        {
            diver = player;
        }

        public void FirePlayerBolt(Vector2 position, Vector2 velocity, float angle, IReadOnlyList<Enemy> targets)
        {
            GameObject instance = playerBolts.Get();
            PlayerBullet bolt = instance.GetComponent<PlayerBullet>();
            if (bolt == null) { playerBolts.Release(instance); return; }

            var shot = new BoltShot(position, velocity, settings.bulletLife, settings.bulletRadius,
                looks.Get(BoltKind.Player));
            bolt.Launch(shot, targets);
            flying.Add(bolt);
        }

        public void FireEnemyBolt(Vector2 position, Vector2 velocity, BoltKind kind, float life, float radius)
        {
            GameObject instance = enemyBolts.Get();
            EnemyBullet bolt = instance.GetComponent<EnemyBullet>();
            if (bolt == null) { enemyBolts.Release(instance); return; }

            var shot = new BoltShot(position, velocity, life, radius, looks.Get(kind));
            bolt.Launch(shot, diver, settings.enemyBulletDamage, looks.Get(kind).Tint);
            flying.Add(bolt);
        }

        // Advances every bolt. canHit is false while the dive is paused or the diver is gone.
        public void Tick(float deltaTime, bool canHit)
        {
            for (int i = flying.Count - 1; i >= 0; i--)
            {
                Projectile bolt = flying[i];
                if (!bolt.Step(deltaTime, canHit)) continue;

                Release(bolt);
                flying.RemoveAt(i);
            }
        }

        void Release(Projectile bolt)
        {
            GameObject instance = bolt.gameObject;
            if (bolt is PlayerBullet) playerBolts.Release(instance);
            else enemyBolts.Release(instance);
        }

        public void ClearAll()
        {
            for (int i = 0; i < flying.Count; i++) Release(flying[i]);
            flying.Clear();
        }
    }
}
