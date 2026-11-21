using UnityEngine;

namespace DeepCurrent
{
    // FLYWEIGHT (shared state): the look and the hit size of one bolt kind.
    // Dozens of bolts can be on screen and all of them read this single object.
    // Position, direction and owner stay on each bolt, because those differ per shot.
    public sealed class BoltFlyweight
    {
        public BoltKind Kind { get; }
        public Sprite Sprite { get; }
        public Color Tint { get; }
        public float Radius { get; }
        public float Scale { get; }
        public int SortingOrder { get; }

        public BoltFlyweight(BoltKind kind, Sprite sprite, Color tint, float radius, float scale, int sortingOrder)
        {
            Kind = kind;
            Sprite = sprite;
            Tint = tint;
            Radius = radius;
            Scale = scale <= 0f ? 1f : scale;
            SortingOrder = sortingOrder;
        }

        // Copies the shared data onto one bolt renderer.
        public void Dress(SpriteRenderer renderer)
        {
            if (renderer == null) return;

            if (Sprite != null) renderer.sprite = Sprite;
            renderer.color = Tint;
            renderer.sortingOrder = SortingOrder;
        }
    }
}
