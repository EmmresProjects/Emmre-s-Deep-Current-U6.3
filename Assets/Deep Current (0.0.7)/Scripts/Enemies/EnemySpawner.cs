using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Owns the enemies that are alive right now and decides where a new one appears.
    // The factories (one per EnemyKind) create and recycle the objects.
    // It does not score kills and it does not run enemy rules.
    public class EnemySpawner
    {
        const float MinEdgeInset = 45f;
        const float MaxEdgeInset = 85f;
        const float MinDistanceFromPlayer = 160f;
        const int EdgePickTries = 20;

        readonly Dictionary<EnemyKind, EnemyFactory> factories = new Dictionary<EnemyKind, EnemyFactory>();
        readonly List<Enemy> alive = new List<Enemy>();

        EnemyServices services;

        public IReadOnlyList<Enemy> Alive => alive;
        public int Count => alive.Count;

        // FACTORY METHOD: one factory per enemy kind.
        // A new enemy means one prefab, one Enemy subclass, and one line in this list.
        public EnemySpawner(GameObject jellyPrefab, GameObject anglerPrefab,
            GameObject spitterPrefab, GameObject elitePrefab, Transform parent)
        {
            Register(new JellyFactory(jellyPrefab, parent));
            Register(new AnglerFactory(anglerPrefab, parent));
            Register(new SpitterFactory(spitterPrefab, parent));
            Register(new EliteFactory(elitePrefab, parent));
        }

        // The systems each enemy needs are handed over once, after every system exists.
        public void Configure(EnemyServices enemyServices)
        {
            services = enemyServices;
        }

        void Register(EnemyFactory factory)
        {
            factories[factory.Kind] = factory;
        }

        // Spawns one enemy on a random arena edge, never too close to the diver.
        public Enemy SpawnAtEdge(EnemyKind kind, int wave, Vector2 playerPos)
        {
            Enemy enemy = factories[kind].Spawn(PickEdgePoint(playerPos), wave, services);
            alive.Add(enemy);
            return enemy;
        }

        // Removes the enemy from the alive list and returns it to its pool.
        public bool Despawn(Enemy enemy)
        {
            if (!alive.Remove(enemy)) return false;

            factories[enemy.Kind].Despawn(enemy);
            return true;
        }

        public void DespawnAll()
        {
            for (int i = 0; i < alive.Count; i++)
                factories[alive[i].Kind].Despawn(alive[i]);

            alive.Clear();
        }

        Vector2 PickEdgePoint(Vector2 playerPos)
        {
            ArenaBounds arena = CameraFitter.Instance.Bounds;
            float marginX = Mathf.Clamp(arena.Half.x * 0.08f, MinEdgeInset, MaxEdgeInset);
            float marginY = Mathf.Clamp(arena.Half.y * 0.08f, MinEdgeInset, MaxEdgeInset);

            Vector2 point = Vector2.zero;
            for (int i = 0; i < EdgePickTries; i++)
            {
                point = RandomEdgePoint(arena, marginX, marginY);
                if ((point - playerPos).sqrMagnitude > MinDistanceFromPlayer * MinDistanceFromPlayer) break;
            }
            return point;
        }

        static Vector2 RandomEdgePoint(ArenaBounds arena, float marginX, float marginY)
        {
            switch (Random.Range(0, 4))
            {
                case 0:
                    return new Vector2(Random.Range(-arena.Half.x + marginX, arena.Half.x - marginX),
                        arena.Half.y - marginY);
                case 1:
                    return new Vector2(arena.Half.x - marginX,
                        Random.Range(-arena.Half.y + marginY, arena.Half.y - marginY));
                case 2:
                    return new Vector2(Random.Range(-arena.Half.x + marginX, arena.Half.x - marginX),
                        -arena.Half.y + marginY);
                default:
                    return new Vector2(-arena.Half.x + marginX,
                        Random.Range(-arena.Half.y + marginY, arena.Half.y - marginY));
            }
        }
    }
}
