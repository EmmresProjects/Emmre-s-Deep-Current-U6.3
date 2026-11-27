using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Every sprite the enemies are built from, loaded once and shared.
    //  The helpers answer in world units, because the art was authored at four different pixels-per-unit values and a rig should never do that conversion by hand.
    public static class EnemySprites
    {
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite Part(string name)
        {
            Sprite found;
            if (cache.TryGetValue(name, out found)) return found;

            found = Resources.Load<Sprite>("Sprites/" + name);
            cache[name] = found;
            return found;
        }

        // How much to scale a sprite so its width measures `units` in the world.
        public static float ScaleFor(string name, float units)
        {
            Sprite sprite = Part(name);
            if (sprite == null) return 1f;

            float native = sprite.rect.width / sprite.pixelsPerUnit;
            return native > 0.0001f ? units / native : 1f;
        }

        public static float DiameterPlan(Sprite sprite)
        {
            return sprite != null ? sprite.rect.width / sprite.pixelsPerUnit : 1f;
        }
    }
}
