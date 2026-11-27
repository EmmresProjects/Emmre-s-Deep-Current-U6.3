using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The screen's reaction to a hull change: the red wash on a real hit, and the heartbeat wash that stays on while the hull is under 30%.
    public sealed class HudHullObserver : IGameObserver
    {
        readonly ScreenOverlay overlay;

        public HudHullObserver(ScreenOverlay screenOverlay)
        {
            overlay = screenOverlay;
        }

        public void OnHullEvent(HullEvent hullEvent)
        {
            if (overlay == null) return;

            switch (hullEvent.Kind)
            {
                case HullEventKind.Damaged:
                    overlay.Flash(1f);
                    overlay.SetCritical(hullEvent.HullPercent > 0f && hullEvent.HullPercent < 0.3f);
                    break;

                case HullEventKind.Healed:
                    overlay.SetCritical(hullEvent.HullPercent > 0f && hullEvent.HullPercent < 0.3f);
                    break;

                case HullEventKind.Died:
                    overlay.SetCritical(false);
                    break;
            }
        }
    }
}
