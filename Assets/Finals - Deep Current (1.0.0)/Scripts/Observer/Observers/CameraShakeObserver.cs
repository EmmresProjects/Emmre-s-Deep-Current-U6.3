namespace DeepCurrent
{
    // Things to remember:
    //  The shake that goes with a hit.
    //  A shield absorbing one only nudges the camera.
    public sealed class CameraShakeObserver : IGameObserver
    {
        readonly CameraShaker shaker;
        readonly float hurtStrength;

        public CameraShakeObserver(CameraShaker cameraShaker, float strength)
        {
            shaker = cameraShaker;
            hurtStrength = strength;
        }

        public void OnHullEvent(HullEvent hullEvent)
        {
            if (shaker == null) return;

            switch (hullEvent.Kind)
            {
                case HullEventKind.Damaged:
                    shaker.Shake(hurtStrength);
                    break;

                case HullEventKind.Absorbed:
                    shaker.Shake(hurtStrength * 0.25f);
                    break;

                case HullEventKind.Died:
                    shaker.Shake(shaker.Cap);
                    break;
            }
        }
    }
}
