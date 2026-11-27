using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The bay's two lists: six hulls (one shared flyweight each) and six paints.
    //  It is built in code from the hull factory, so the bay has no serialised asset to lose and adding a hull is one sprite plus one id.
    public sealed class DiverCatalog
    {
        static readonly string[] PaintNames = { "REEF", "SUNSET", "ORCHID", "GLACIER", "LEMON", "MINT" };

        static readonly Color[] PaintTints =
        {
            new Color(1f, 1f, 1f),
            new Color(1f, 0.62f, 0.42f),
            new Color(0.85f, 0.6f, 1f),
            new Color(0.55f, 0.8f, 1f),
            new Color(0.95f, 0.9f, 0.55f),
            new Color(0.6f, 1f, 0.82f)
        };

        readonly HullFlyweightFactory hulls;

        public DiverCatalog(HullFlyweightFactory hullFactory)
        {
            hulls = hullFactory;
        }

        public int HullCount { get { return hulls.Count; } }
        public int PaintCount { get { return PaintNames.Length; } }
        public int SharedHullCount { get { return hulls.SharedCount; } }

        public string HullName(int index) { return hulls.NameAt(index); }
        public HullFlyweight HullAt(int index) { return hulls.GetAt(index); }
        public Sprite HullSprite(int index) { return hulls.GetAt(index).Sprite; }

        public string PaintName(int index) { return PaintNames[Mathf.Clamp(index, 0, PaintNames.Length - 1)]; }

        public Color PaintTint(int index)
        {
            return PaintTints[Mathf.Clamp(index, 0, PaintTints.Length - 1)];
        }
    }
}
