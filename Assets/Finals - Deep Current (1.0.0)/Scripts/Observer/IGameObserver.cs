namespace DeepCurrent
{
    // Things to remember:
    //  OBSERVER: anything that wants to know the hull moved.
    //  The diver does not know who is listening, and adding a reaction never touches the diver.
    public interface IGameObserver
    {
        void OnHullEvent(HullEvent hullEvent);
    }
}
