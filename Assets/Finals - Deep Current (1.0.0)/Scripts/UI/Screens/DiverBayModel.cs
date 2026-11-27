using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Everything the bay screen is allowed to draw, decided in one place by the presenter: the hull names and sprites, the paints and their tints, and what is currently picked.
    //  The screen reads this and nothing else, so it can never disagree with the wardrobe.
    public sealed class DiverBayModel
    {
        public string[] HullNames;
        public Sprite[] HullSprites;
        public string[] PaintNames;
        public Color[] PaintTints;
        public int HullIndex;
        public int PaintIndex;
        public int SharedHullCount;
        public int HullCount { get { return HullNames != null ? HullNames.Length : 0; } }
        public int PaintCount { get { return PaintNames != null ? PaintNames.Length : 0; } }

        public string SelectedHullName
        {
            get { return HullNames != null && HullIndex < HullNames.Length ? HullNames[HullIndex] : "-"; }
        }

        public string SelectedPaintName
        {
            get { return PaintNames != null && PaintIndex < PaintNames.Length ? PaintNames[PaintIndex] : "-"; }
        }

        public Sprite SelectedSprite
        {
            get { return HullSprites != null && HullIndex < HullSprites.Length ? HullSprites[HullIndex] : null; }
        }

        public Color SelectedTint
        {
            get { return PaintTints != null && PaintIndex < PaintTints.Length ? PaintTints[PaintIndex] : Color.white; }
        }
    }
}
