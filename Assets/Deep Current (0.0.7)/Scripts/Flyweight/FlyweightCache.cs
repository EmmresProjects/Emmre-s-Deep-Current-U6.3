using System;
using System.Collections.Generic;

namespace DeepCurrent
{
    // FLYWEIGHT PATTERN (shared storage): one instance per key, made the first time it is asked for.
    // Every later request returns the same object, so a hundred users cost one copy.
    // Two lookups share this one small class instead of keeping a dictionary each.
    public sealed class FlyweightCache<TKey, TFlyweight> where TFlyweight : class
    {
        readonly Dictionary<TKey, TFlyweight> items = new Dictionary<TKey, TFlyweight>();

        public int Count => items.Count;

        public TFlyweight Get(TKey key, Func<TKey, TFlyweight> build)
        {
            TFlyweight item;
            if (items.TryGetValue(key, out item)) return item;

            item = build(key);
            items.Add(key, item);
            return item;
        }
    }
}
