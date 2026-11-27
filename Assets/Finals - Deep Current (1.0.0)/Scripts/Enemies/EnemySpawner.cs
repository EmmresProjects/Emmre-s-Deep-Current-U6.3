using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Owns the bodies that are alive right now and decides where the next one appears.
    //  A spawn draws a warning ring on the edge spot first, and the body arrives when the ring closes, so the wave can never drop a contact straight onto the diver.
    //  It asks the flyweight factory for the shared look of that kind and hands the body to the factory that pools it.
    //  It does not score kills and it does not run enemy rules.
    public sealed class EnemySpawner
    {
        const float MinEdgeInset = 45f;
        const float MaxEdgeInset = 85f;
        const float MinDistanceFromPlayer = 160f;
        const int EdgePickTries = 20;
        const int PrewarmPerKind = 8;

        readonly Dictionary<EnemyKind, EnemyFactory> factories = new Dictionary<EnemyKind, EnemyFactory>();
        readonly List<Enemy> alive = new List<Enemy>();
        readonly List<SpawnTelegraph> warnings = new List<SpawnTelegraph>();
        readonly Stack<SpawnTelegraph> freeWarnings = new Stack<SpawnTelegraph>();
        readonly EnemyFlyweightFactory looks;
        readonly GameSettings settings;
        readonly Transform parent;

        EnemyServices services;

        public EnemySpawner(EnemyFlyweightFactory lookFactory, Transform world, GameSettings gameSettings,
            GameObject jellyPrefab, GameObject anglerPrefab, GameObject spitterPrefab, GameObject elitePrefab)
        {
            looks = lookFactory;
            settings = gameSettings;
            parent = world;

            Register(EnemyKind.Jelly, jellyPrefab);
            Register(EnemyKind.Angler, anglerPrefab);
            Register(EnemyKind.Spitter, spitterPrefab);
            Register(EnemyKind.Elite, elitePrefab, 2);
        }

        void Register(EnemyKind kind, GameObject prefab, int prewarm = PrewarmPerKind)
        {
            if (prefab == null)
            {
                Debug.LogWarning("[DEEPCURRENT] No prefab for " + kind + ", that kind will not spawn.");
                return;
            }

            factories[kind] = new EnemyFactory(kind, prefab, parent, prewarm);
        }

        public IReadOnlyList<Enemy> Alive { get { return alive; } }
        public int Count { get { return alive.Count; } }

        // Warning rings that have not opened yet; they count as contacts for the wave clear rule.
        public int PendingCount { get { return warnings.Count; } }

        // The systems each body needs are handed over once, after every system exists.
        public void Configure(EnemyServices enemyServices)
        {
            services = enemyServices;
        }

        public void SpawnAtEdge(EnemyKind kind, int wave, Vector2 playerPos)
        {
            if (!factories.ContainsKey(kind)) return;

            Vector2 spot = PickEdgePoint(playerPos);
            float seconds = settings != null ? settings.telegraphTime : 0.8f;

            SpawnTelegraph warning = freeWarnings.Count > 0 ? freeWarnings.Pop() : SpawnTelegraph.Build(parent);
            warning.gameObject.SetActive(true);
            warning.Setup(kind, wave, spot, seconds, OnWarningClosed);
            warnings.Add(warning);
        }

        void OnWarningClosed(SpawnTelegraph warning)
        {
            warnings.Remove(warning);
            warning.gameObject.SetActive(false);
            freeWarnings.Push(warning);

            EnemyFactory factory;
            if (!factories.TryGetValue(warning.Kind, out factory)) return;

            Enemy enemy = factory.Spawn(warning.Spot, warning.Wave, services, looks.Get(warning.Kind));
            if (enemy != null) alive.Add(enemy);
        }

        // One frame for every body.
        // The run calls this only while the dive is live.
        public void Tick(float deltaTime)
        {
            for (int i = 0; i < alive.Count; i++) alive[i].Tick(deltaTime);
        }

        public bool Despawn(Enemy enemy)
        {
            if (enemy == null || !alive.Remove(enemy)) return false;

            EnemyFactory factory;
            if (!factories.TryGetValue(enemy.Kind, out factory)) return false;

            factory.Despawn(enemy);
            return true;
        }

        public void DespawnAll()
        {
            for (int i = 0; i < alive.Count; i++)
            {
                EnemyFactory factory;
                if (factories.TryGetValue(alive[i].Kind, out factory)) factory.Despawn(alive[i]);
            }

            alive.Clear();
            ClearWarnings();
        }

        void ClearWarnings()
        {
            for (int i = 0; i < warnings.Count; i++)
            {
                warnings[i].gameObject.SetActive(false);
                freeWarnings.Push(warnings[i]);
            }
            warnings.Clear();
        }

        Vector2 PickEdgePoint(Vector2 playerPos)
        {
            ArenaBounds arena = CameraFitter.Instance != null ? CameraFitter.Instance.Bounds : new ArenaBounds(720f, 405f);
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
