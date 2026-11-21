using UnityEngine;

namespace DeepCurrent
{
    // FLYWEIGHT (what each diver keeps): one shared hull plus the paint tint that belongs to this diver.
    // Many divers and the Customize preview can hold a look, while the heavy part,
    // the hull sprite and its size, exists once inside the flyweight.
    public sealed class DiverLook
    {
        public HullFlyweight Hull { get; }
        public Color Paint { get; }

        public DiverLook(HullFlyweight hull, Color paint)
        {
            Hull = hull;
            Paint = paint;
        }

        public void ApplyTo(PlayerController player)
        {
            if (player != null) player.ApplyLook(Hull, Paint);
        }
    }
}
