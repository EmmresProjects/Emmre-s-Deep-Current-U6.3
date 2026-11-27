using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  FLYWEIGHT (shared state): one hull's art, shared by the bay preview, the hull cards and the diver itself.
    //  The paint is per-player, so it is passed in and never stored.
    public sealed class HullFlyweight
    {
        public string Id { get; }
        public string DisplayName { get; }
        public Sprite Sprite { get; }
        public float Scale { get; }

        public HullFlyweight(string id, string displayName, Sprite sprite, float scale)
        {
            Id = id;
            DisplayName = displayName;
            Sprite = sprite;
            Scale = scale;
        }

        public void Dress(SpriteRenderer renderer, Color paint)
        {
            if (renderer == null) return;

            renderer.sprite = Sprite;
            renderer.color = paint;
            renderer.transform.localScale = Vector3.one * Scale;
        }
    }
}
