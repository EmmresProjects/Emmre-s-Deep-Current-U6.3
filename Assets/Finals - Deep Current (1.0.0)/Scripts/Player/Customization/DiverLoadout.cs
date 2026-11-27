using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  What the bay remembers between sessions: which hull and which paint the diver owns.
    //  Two ints in PlayerPrefs, exactly the sort of thing the HTML build kept for the best salvage score.
    public sealed class DiverLoadout
    {
        const string HullKey = "deepcurrent_hull";
        const string PaintKey = "deepcurrent_paint";

        public int HullIndex { get; private set; }
        public int PaintIndex { get; private set; }

        public DiverLoadout()
        {
            HullIndex = PlayerPrefs.GetInt(HullKey, 0);
            PaintIndex = PlayerPrefs.GetInt(PaintKey, 0);
        }

        public void Set(int hullIndex, int paintIndex)
        {
            HullIndex = Mathf.Max(0, hullIndex);
            PaintIndex = Mathf.Max(0, paintIndex);
        }

        public void Save()
        {
            PlayerPrefs.SetInt(HullKey, HullIndex);
            PlayerPrefs.SetInt(PaintKey, PaintIndex);
            PlayerPrefs.Save();
        }
    }
}
