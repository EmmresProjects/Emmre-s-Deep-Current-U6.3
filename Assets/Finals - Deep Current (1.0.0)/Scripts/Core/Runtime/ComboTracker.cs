using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Kill chain: every kill inside the window raises the multiplier, capped at 30, and the chain drops the moment four seconds pass without one.
    public sealed class ComboTracker
    {
        readonly float window;
        readonly int cap;

        float timer;

        public int Count { get; private set; }
        public int Multiplier { get { return Mathf.Max(1, Count); } }
        public float Remaining { get { return Mathf.Max(0f, timer); } }

        public ComboTracker(float comboWindow, int comboCap)
        {
            window = comboWindow;
            cap = comboCap;
        }

        public void Reset()
        {
            Count = 0;
            timer = 0f;
        }

        // Returns the multiplier a kill just earned.
        public int Register()
        {
            Count = Mathf.Min(Count + 1, cap);
            timer = window;
            return Multiplier;
        }

        // Returns true on the frame the chain expired, so the HUD can hide its counter.
        public bool Tick(float deltaTime)
        {
            if (Count <= 0) return false;

            timer -= deltaTime;
            if (timer > 0f) return false;

            Count = 0;
            return true;
        }
    }
}
