using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  One hull plus one paint, ready to be put on a diver or drawn in a preview.
    //  The hull is the shared flyweight; the paint is the only per-player part.
    public sealed class DiverLook
    {
        public HullFlyweight Hull { get; }
        public Color Paint { get; }

        public DiverLook(HullFlyweight hull, Color paint)
        {
            Hull = hull;
            Paint = paint;
        }

        public string DisplayName { get { return Hull != null ? Hull.DisplayName : "CLASSIC"; } }

        public void ApplyTo(PlayerController diver)
        {
            if (diver == null) return;
            diver.ApplyLook(Hull, Paint);
        }

        public void ApplyTo(SpriteRenderer skin)
        {
            if (Hull == null) return;
            Hull.Dress(skin, Paint);
        }
    }
}
