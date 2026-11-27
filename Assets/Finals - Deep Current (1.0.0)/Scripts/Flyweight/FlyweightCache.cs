using System;
using System.Collections.Generic;

namespace DeepCurrent
{
    // Things to remember:
    //  FLYWEIGHT (storage): one shared object per key, built the first time it is asked for and handed to every caller after that.
    //  The cache never knows what it is holding, so bolts, hulls and enemy looks all use the same class.
    public sealed class FlyweightCache<TKey, TFlyweight> where TFlyweight : class
    {
        readonly Dictionary<TKey, TFlyweight> items = new Dictionary<TKey, TFlyweight>();

        public int Count { get { return items.Count; } }

        public TFlyweight Get(TKey key, Func<TKey, TFlyweight> build)
        {
            TFlyweight found;
            if (items.TryGetValue(key, out found)) return found;

            found = build(key);
            if (found != null) items[key] = found;
            return found;
        }
    }
}
