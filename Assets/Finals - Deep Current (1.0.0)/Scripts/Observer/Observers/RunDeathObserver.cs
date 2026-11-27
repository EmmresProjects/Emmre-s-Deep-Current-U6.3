using System;

namespace DeepCurrent
{
    // Things to remember:
    //  The fifth reaction: the dive itself hears the hull go to nothing.
    //  One Died signal becomes the death burst, the cleared combo and the hidden HUD, so nothing has to poll the diver for a death and no other observer has to know the run exists.
    public sealed class RunDeathObserver : IGameObserver
    {
        readonly Action onDied;

        public RunDeathObserver(Action diedReaction)
        {
            onDied = diedReaction;
        }

        public void OnHullEvent(HullEvent hullEvent)
        {
            if (hullEvent.Kind != HullEventKind.Died) return;
            if (onDied != null) onDied();
        }
    }
}
