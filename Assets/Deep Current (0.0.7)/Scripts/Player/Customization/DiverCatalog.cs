using UnityEngine;

namespace DeepCurrent
{
    // Lists every hull and every paint that Diver Bay offers.
    // This asset is the only place to change, so adding a hull sprite or a paint color needs no code.
    [CreateAssetMenu(fileName = "DiverCatalog", menuName = "Deep Current/Diver Catalog")]
    public class DiverCatalog : ScriptableObject
    {
        [System.Serializable]
        public class HullOption
        {
            public string id = "hull";
            public string displayName = "Hull";
            public Sprite sprite;
            [Tooltip("Size of the hull sprite on screen. 1 keeps the sprite as drawn.")]
            public float scale = 1f;
        }

        [System.Serializable]
        public class PaintOption
        {
            public string displayName = "Paint";
            [ColorUsage(false)] public Color tint = Color.white;
        }

        public HullOption[] hulls = new HullOption[0];
        public PaintOption[] paints = new PaintOption[0];

        public int HullCount => hulls != null ? hulls.Length : 0;
        public int PaintCount => paints != null ? paints.Length : 0;

        public HullOption HullAt(int index)
        {
            if (HullCount == 0) return null;
            return hulls[ClampHullIndex(index)];
        }

        public PaintOption PaintAt(int index)
        {
            if (PaintCount == 0) return null;
            return paints[ClampPaintIndex(index)];
        }

        // Keeps a saved index inside the list, even if the asset shrinks later.
        public int ClampHullIndex(int index)
        {
            if (HullCount == 0) return 0;
            return Mathf.Clamp(index, 0, HullCount - 1);
        }

        // The same guard for paints, so a stale saved index never breaks the screen.
        public int ClampPaintIndex(int index)
        {
            if (PaintCount == 0) return 0;
            return Mathf.Clamp(index, 0, PaintCount - 1);
        }
    }
}
