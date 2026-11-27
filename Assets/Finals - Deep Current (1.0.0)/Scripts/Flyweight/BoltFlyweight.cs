using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  FLYWEIGHT (shared state): everything a bolt of this kind draws with.
    //  A hundred bolts in the air hold one reference to this and their own position, which is the whole point of the pattern.
    public sealed class BoltFlyweight
    {
        public BoltKind Kind { get; }
        public Sprite Sprite { get; }
        public Color Tint { get; }
        public float Radius { get; }
        public float Scale { get; }
        public int SortingOrder { get; }
        public bool Hostile { get { return Kind != BoltKind.Player; } }

        public BoltFlyweight(BoltKind kind, Sprite sprite, Color tint, float radius, float scale, int sortingOrder)
        {
            Kind = kind;
            Sprite = sprite;
            Tint = tint;
            Radius = radius;
            Scale = scale;
            SortingOrder = sortingOrder;
        }

        // Puts this look onto one renderer.
        // Intrinsic state only: nothing here knows where the bolt is.
        public void Dress(SpriteRenderer renderer)
        {
            if (renderer == null) return;

            renderer.sprite = Sprite;
            renderer.color = Tint;
            renderer.sortingOrder = SortingOrder;
            renderer.transform.localScale = Vector3.one * Scale;
        }
    }
}
