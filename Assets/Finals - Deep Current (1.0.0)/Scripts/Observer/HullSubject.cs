using System.Collections.Generic;

namespace DeepCurrent
{
    // Things to remember:
    //  OBSERVER (subject): the diver's hull is the only thing the rest of the game watches.
    //  Observers subscribe here once, the diver reports here, and each system does its own part: the HUD flashes, the audio plays, the camera shakes, the telemetry counts.
    public sealed class HullSubject
    {
        readonly List<IGameObserver> observers = new List<IGameObserver>();

        public float HullPercent { get; private set; } = 1f;
        public int SubscriberCount { get { return observers.Count; } }

        public void Subscribe(IGameObserver observer)
        {
            if (observer != null && !observers.Contains(observer)) observers.Add(observer);
        }

        public void Unsubscribe(IGameObserver observer)
        {
            observers.Remove(observer);
        }

        public void Report(HullEventKind kind, float amount, float hullPercent)
        {
            HullPercent = hullPercent;

            var hullEvent = new HullEvent(kind, amount, hullPercent);
            for (int i = 0; i < observers.Count; i++) observers[i].OnHullEvent(hullEvent);
        }

        public void Restore()
        {
            HullPercent = 1f;
        }
    }
}
