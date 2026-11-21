using UnityEngine;

namespace DeepCurrent
{
    // FLYWEIGHT FACTORY: builds the three bolt looks once and hands the same ones out after that.
    // Sprites are loaded here, so the bolt prefabs no longer need to carry them.
    public sealed class BoltFlyweightFactory
    {
        const float BoltRadius = 5f;

        readonly FlyweightCache<BoltKind, BoltFlyweight> cache = new FlyweightCache<BoltKind, BoltFlyweight>();

        public int SharedCount => cache.Count;

        public BoltFlyweight Get(BoltKind kind)
        {
            return cache.Get(kind, Build);
        }

        BoltFlyweight Build(BoltKind kind)
        {
            switch (kind)
            {
                case BoltKind.Ink:
                    return new BoltFlyweight(kind, LoadSprite("Sprites/spr_ebullet_ink"),
                        Color.white, BoltRadius, 1f, 28);
                case BoltKind.Shard:
                    return new BoltFlyweight(kind, LoadSprite("Sprites/spr_ebullet_shard"),
                        Color.white, BoltRadius, 0.85f, 29);
                default:
                    return new BoltFlyweight(kind, LoadSprite("Sprites/spr_bullet"),
                        Color.white, BoltRadius, 1f, 30);
            }
        }

        static Sprite LoadSprite(string path)
        {
            Sprite sprite = Resources.Load<Sprite>(path);
            if (sprite == null)
                Debug.LogWarning("[DeepCurrent] Missing sprite: " + path);
            return sprite;
        }
    }
}
