using UnityEngine;

namespace DeepCurrent
{
    // FLYWEIGHT (shared state): the look of one hull.
    // The Diver Bay preview and the diver in play both draw this same object,
    // so a hull sprite and its size are stored once, no matter how many places show it.
    // The paint tint is not stored here. That part changes per diver, so it is passed in.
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
            Scale = scale <= 0f ? 1f : scale;
        }

        // Puts the shared hull on a renderer and lays the per diver paint on top.
        public void Dress(SpriteRenderer renderer, Color paint)
        {
            if (renderer == null) return;

            if (Sprite != null) renderer.sprite = Sprite;
            renderer.color = paint;
        }
    }
}
