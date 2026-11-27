using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  FACTORY + POOL: one factory per kind.
    //  It owns that kind's prefab and its pool, and it is the only thing that creates or recycles a body.
    //  The spawner asks for a body and hands back a finished one; it never calls Instantiate.
    public sealed class EnemyFactory
    {
        readonly EnemyKind kind;
        readonly ObjectPool pool;

        public EnemyKind Kind { get { return kind; } }

        public EnemyFactory(EnemyKind enemyKind, GameObject prefab, Transform parent, int prewarm)
        {
            kind = enemyKind;
            pool = new ObjectPool(prefab, parent, prewarm);
        }

        public Enemy Spawn(Vector2 position, int wave, EnemyServices services, EnemyFlyweight look)
        {
            GameObject instance = pool.Get();
            instance.transform.localPosition = new Vector3(position.x, position.y, 0f);
            instance.transform.localRotation = Quaternion.identity;

            Enemy enemy = instance.GetComponent<Enemy>();
            if (enemy == null)
            {
                Debug.LogWarning("[DEEPCURRENT] " + kind + " prefab has no Enemy component.");
                pool.Release(instance);
                return null;
            }

            enemy.OnSpawn(wave, services, look);
            return enemy;
        }

        public void Despawn(Enemy enemy)
        {
            if (enemy == null) return;
            pool.Release(enemy.gameObject);
        }
    }
}
