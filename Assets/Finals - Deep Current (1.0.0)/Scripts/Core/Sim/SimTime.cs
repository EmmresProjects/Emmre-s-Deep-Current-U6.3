using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The one place that reads Time.deltaTime.
    //  The HTML build clamped dt to 0.05 s so a tab stall could never teleport the diver through a wall; every system asks here.
    public static class SimTime
    {
        public const float MaxStep = 0.05f;

        public static float Delta { get { return Mathf.Min(Time.deltaTime, MaxStep); } }

        // The interface keeps moving while the world is frozen (timeScale 0 on the pause card), so buttons and card fades read the unscaled step instead.
        public static float Unscaled { get { return Mathf.Min(Time.unscaledDeltaTime, MaxStep); } }
    }
}
