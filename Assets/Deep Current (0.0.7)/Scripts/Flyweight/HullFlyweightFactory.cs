using UnityEngine;

namespace DeepCurrent
{
    // FLYWEIGHT FACTORY: hands out the shared hull for a skin and keeps the cache.
    // Hulls are read straight from the DiverCatalog, so a new hull sprite is added there,
    // and this factory creates its flyweight the first time the game asks for it.
    public sealed class HullFlyweightFactory
    {
        readonly FlyweightCache<string, HullFlyweight> cache = new FlyweightCache<string, HullFlyweight>();
        readonly DiverCatalog catalog;

        public HullFlyweightFactory(DiverCatalog diverCatalog)
        {
            catalog = diverCatalog;
        }

        // How many hull looks are shared right now. Used by the Diver Bay note.
        public int SharedCount => cache.Count;

        public HullFlyweight Get(string id)
        {
            return cache.Get(id ?? string.Empty, Build);
        }

        HullFlyweight Build(string id)
        {
            DiverCatalog.HullOption option = Find(id);
            if (option == null)
            {
                Debug.LogWarning("[DeepCurrent] Unknown hull: " + id);
                return new HullFlyweight(id, "Hull", null, 1f);
            }

            return new HullFlyweight(option.id, option.displayName, option.sprite, option.scale);
        }

        DiverCatalog.HullOption Find(string id)
        {
            if (catalog == null || catalog.hulls == null) return null;

            for (int i = 0; i < catalog.hulls.Length; i++)
            {
                if (catalog.hulls[i] != null && catalog.hulls[i].id == id) return catalog.hulls[i];
            }
            return null;
        }
    }
}
