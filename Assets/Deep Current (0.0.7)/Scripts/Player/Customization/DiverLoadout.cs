using UnityEngine;

namespace DeepCurrent
{
    // The choice the player saved last time: one hull index and one paint index.
    // It is a normal object owned by DiverWardrobe, so the saved choice is not a global
    // that any script can change.
    public sealed class DiverLoadout
    {
        const string HullKey = "deepcurrent_hull";
        const string PaintKey = "deepcurrent_paint";

        public int HullIndex { get; private set; }
        public int PaintIndex { get; private set; }

        public DiverLoadout()
        {
            Load();
        }

        public void Load()
        {
            HullIndex = PlayerPrefs.GetInt(HullKey, 0);
            PaintIndex = PlayerPrefs.GetInt(PaintKey, 0);
        }

        public void Select(int hullIndex, int paintIndex)
        {
            HullIndex = hullIndex;
            PaintIndex = paintIndex;
        }

        public void Save()
        {
            PlayerPrefs.SetInt(HullKey, HullIndex);
            PlayerPrefs.SetInt(PaintKey, PaintIndex);
            PlayerPrefs.Save();
        }
    }
}
