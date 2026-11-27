using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  FLYWEIGHT (factory): the only place bolt looks are made.
    //  The numbers come from the HTML bullet loop: the player bolt is the long mint dart, the ink bolt is the coral spit, the shard is the amber volley shot.
    public sealed class BoltFlyweightFactory
    {
        readonly FlyweightCache<BoltKind, BoltFlyweight> cache = new FlyweightCache<BoltKind, BoltFlyweight>();

        public int SharedCount { get { return cache.Count; } }

        public BoltFlyweight Get(BoltKind kind)
        {
            return cache.Get(kind, Build);
        }

        static BoltFlyweight Build(BoltKind kind)
        {
            switch (kind)
            {
                case BoltKind.Ink:
                    return new BoltFlyweight(kind, Load("Sprites/spr_ebullet"), Theme.Hex(0xFF7A59),
                        5f, ScaleTo("Sprites/spr_ebullet", 14f), 30);

                case BoltKind.Shard:
                    return new BoltFlyweight(kind, Load("Sprites/spr_ebullet"), Theme.Hex(0xFFC24B),
                        5f, ScaleTo("Sprites/spr_ebullet", 12f), 30);

                default:
                    return new BoltFlyweight(BoltKind.Player, Load("Sprites/spr_bullet"), Color.white,
                        5f, ScaleTo("Sprites/spr_bullet", 26f), 30);
            }
        }

        static Sprite Load(string path) { return Resources.Load<Sprite>(path); }

        // Art is authored at its own pixels-per-unit, so world size is asked for in units.
        static float ScaleTo(string path, float worldWidth)
        {
            Sprite sprite = Load(path);
            if (sprite == null) return 1f;

            float native = sprite.rect.width / sprite.pixelsPerUnit;
            return native > 0.0001f ? worldWidth / native : 1f;
        }
    }
}
