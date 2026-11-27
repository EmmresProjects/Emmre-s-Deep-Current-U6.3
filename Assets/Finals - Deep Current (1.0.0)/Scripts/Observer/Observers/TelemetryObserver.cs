namespace DeepCurrent
{
    // Things to remember:
    //  The run's book-keeping: how much hurt got through and how many hits the shield swallowed.
    //  The game over card and the pause card read it.
    public sealed class TelemetryObserver : IGameObserver
    {
        readonly RunTelemetry telemetry;

        public TelemetryObserver(RunTelemetry runTelemetry)
        {
            telemetry = runTelemetry;
        }

        public void OnHullEvent(HullEvent hullEvent)
        {
            if (telemetry == null) return;

            if (hullEvent.Kind == HullEventKind.Damaged) telemetry.AddDamage(hullEvent.Amount);
            else if (hullEvent.Kind == HullEventKind.Absorbed) telemetry.AddAbsorbed();
        }
    }
}
