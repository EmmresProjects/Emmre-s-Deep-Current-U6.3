using System;

namespace DeepCurrent
{
    // Things to remember:
    //  MVP: the bay screen may pick a hull, pick a paint, ask to dive, ask to reset, or close.
    //  It never saves, never reads PlayerPrefs and never starts a run.
    public interface IDiverBayView
    {
        event Action<int, int> SelectionChanged;
        event Action<int, int> ApplyRequested;
        event Action ResetRequested;
        event Action Closed;

        void Show(DiverBayModel model);
        void Hide();
    }
}
