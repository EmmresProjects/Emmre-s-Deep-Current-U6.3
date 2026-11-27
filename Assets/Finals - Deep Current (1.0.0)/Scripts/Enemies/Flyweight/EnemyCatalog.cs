using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The enemy table, one entry per kind, straight out of the HTML build:
    //    Jelly   Drift Mine      1 hp, r15,  40 pts, 26 contact, blooms on touch.
    //    Angler  Angler Drone    3 hp, r14,  80 pts, 14 contact, homing chase.
    //    Spitter Ink Spitter     4 hp, r15, 120 pts, 12 contact, keeps range.
    //    Elite   Leviathan Shard 16 hp, r32, 400 pts, 22 contact, radial volleys.
    //  It is a plain object built in code: nothing to wire in the scene, nothing to lose.
    public sealed class EnemyCatalog
    {
        public readonly List<EnemyKind> Kinds = new List<EnemyKind>();

        readonly Dictionary<EnemyKind, EnemyFlyweight> entries = new Dictionary<EnemyKind, EnemyFlyweight>();
        readonly FlyweightCache<EnemyKind, EnemyFlyweight> cache = new FlyweightCache<EnemyKind, EnemyFlyweight>();

        public int Count { get { return entries.Count; } }
        public int SharedCount { get { return cache.Count; } }

        public EnemyFlyweight Find(EnemyKind kind)
        {
            EnemyFlyweight found;
            return entries.TryGetValue(kind, out found) ? found : null;
        }

        // Built from the catalog defaults the first time a kind is asked for, then cached.
        public EnemyFlyweight Get(EnemyKind kind)
        {
            return cache.Get(kind, Lookup);
        }

        EnemyFlyweight Lookup(EnemyKind kind)
        {
            EnemyFlyweight found;
            return entries.TryGetValue(kind, out found) ? found : null;
        }

        public void Add(EnemyFlyweight flyweight)
        {
            entries[flyweight.Kind] = flyweight;
            if (!Kinds.Contains(flyweight.Kind)) Kinds.Add(flyweight.Kind);
        }

        public static EnemyCatalog CreateDefault()
        {
            var catalog = new EnemyCatalog();

            catalog.Add(new EnemyFlyweight(EnemyKind.Jelly, "DRIFT MINE",
                Load("Sprites/spr_jelly"), 1f, 17, 1f, 15f, 40, 26f, true, Theme.Hex(0xFF8A5C)));

            catalog.Add(new EnemyFlyweight(EnemyKind.Angler, "ANGLER DRONE",
                Load("Sprites/spr_angler"), 1f, 17, 3f, 14f, 80, 14f, false, Theme.Hex(0x3DF2CF)));

            catalog.Add(new EnemyFlyweight(EnemyKind.Spitter, "INK SPITTER",
                Load("Sprites/spr_spitter_head"), 1f, 17, 4f, 15f, 120, 12f, false, Theme.Hex(0x9DFF8A)));

            catalog.Add(new EnemyFlyweight(EnemyKind.Elite, "LEVIATHAN SHARD",
                Load("Sprites/spr_elite_ring"), 1f, 17, 16f, 32f, 400, 22f, false, Theme.Hex(0xFFC24B)));

            return catalog;
        }

        static Sprite Load(string path) { return Resources.Load<Sprite>(path); }
    }
}
