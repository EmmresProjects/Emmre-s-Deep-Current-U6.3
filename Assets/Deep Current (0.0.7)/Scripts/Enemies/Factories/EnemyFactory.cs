using UnityEngine;

namespace DeepCurrent
{
    // FACTORY METHOD: the base class already knows how to spawn an enemy (a pool plus the setup).
    // Each concrete factory only says which prefab it makes and which EnemyKind that is.
    // A new enemy means one small subclass and one prefab.
    public abstract class EnemyFactory
    {
        readonly ObjectPool pool;

        public abstract EnemyKind Kind { get; }

        protected EnemyFactory(GameObject prefab, Transform parent)
        {
            pool = new ObjectPool(prefab, parent);
        }

        public Enemy Spawn(Vector2 position, int wave, EnemyServices services)
        {
            GameObject instance = pool.Get();
            Enemy enemy = instance.GetComponent<Enemy>();
            instance.transform.localPosition = new Vector3(position.x, position.y, 0f);
            enemy.OnSpawn(wave, services);
            return enemy;
        }

        public void Despawn(Enemy enemy)
        {
            pool.Release(enemy.gameObject);
        }
    }
}
