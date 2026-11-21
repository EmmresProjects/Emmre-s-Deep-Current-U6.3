using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Hands out diver bolts and enemy bolts from two object pools.
    // Each bolt asks for a shared bolt look from BoltFlyweightFactory, so the flyweights stay
    // in one place and every bolt of a kind draws the same data.
    public class BoltSpawner
    {
        readonly ObjectPool playerPool;
        readonly ObjectPool enemyPool;
        readonly BoltFlyweightFactory looks;
        readonly GameSettings settings;

        public BoltSpawner(GameObject playerBoltPrefab, GameObject enemyBoltPrefab, Transform parent,
            BoltFlyweightFactory boltLooks, GameSettings gameSettings)
        {
            playerPool = new ObjectPool(playerBoltPrefab, parent);
            enemyPool = new ObjectPool(enemyBoltPrefab, parent);
            looks = boltLooks;
            settings = gameSettings;
        }

        public void FirePlayerBolt(Vector2 position, Vector2 velocity, float angle, IReadOnlyList<Enemy> targets)
        {
            PlayerBullet bolt = playerPool.Get().GetComponent<PlayerBullet>();
            BoltShot shot = new BoltShot(position, velocity, settings.bulletLife,
                looks.Get(BoltKind.Player), playerPool);
            bolt.Launch(shot, targets);
            bolt.SetAngle(angle);
        }

        public void FireEnemyBolt(Vector2 position, Vector2 velocity, BoltKind kind, float life,
            PlayerController target)
        {
            EnemyBullet bolt = enemyPool.Get().GetComponent<EnemyBullet>();
            BoltShot shot = new BoltShot(position, velocity, life, looks.Get(kind), enemyPool);
            bolt.Launch(shot, target, settings.playerRadius, settings.enemyBulletDamage);
        }

        public void ClearAll()
        {
            playerPool.ReleaseAll();
            enemyPool.ReleaseAll();
        }
    }
}
