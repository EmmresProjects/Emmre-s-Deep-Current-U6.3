using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  FLYWEIGHT (factory) for diver hulls.
    //  The HTML build shipped one hull; the six in the bay are that same drawing, transformed (see Resources/Sprites/Hulls), and every one of them is cached here after the first request.
    //  A hull is drawn at the sprite's own size, exactly as the HTML prefab did: 312 x 240 px at 6 px per unit = 52 x 40 world units.
    //  Scaling to the collision radius is what made the diver read as a speck before; art size and hit radius are separate things.
    public sealed class HullFlyweightFactory
    {

        readonly FlyweightCache<string, HullFlyweight> cache = new FlyweightCache<string, HullFlyweight>();

        static readonly string[] Ids = { "classic", "scout", "bulwark", "needle", "lantern", "manta" };
        static readonly string[] Names = { "CLASSIC", "SCOUT", "BULWARK", "NEEDLE", "LANTERN", "MANTA" };

        public int SharedCount { get { return cache.Count; } }
        public int Count { get { return Ids.Length; } }

        public string IdAt(int index) { return Ids[Mathf.Clamp(index, 0, Ids.Length - 1)]; }
        public string NameAt(int index) { return Names[Mathf.Clamp(index, 0, Names.Length - 1)]; }

        public HullFlyweight Get(string id)
        {
            return cache.Get(id, Build);
        }

        public HullFlyweight GetAt(int index)
        {
            return Get(IdAt(index));
        }

        static HullFlyweight Build(string id)
        {
            string path = "Sprites/Hulls/hull_" + id;
            Sprite sprite = Resources.Load<Sprite>(path);
            if (sprite == null) sprite = Resources.Load<Sprite>("Sprites/spr_player");

            // Every hull is authored on the player sprite's canvas, so one scale fits all of them.
            return new HullFlyweight(id, DisplayName(id), sprite, 1f);
        }

        static string DisplayName(string id)
        {
            for (int i = 0; i < Ids.Length; i++)
                if (Ids[i] == id) return Names[i];

            return id.ToUpperInvariant();
        }
    }
}
