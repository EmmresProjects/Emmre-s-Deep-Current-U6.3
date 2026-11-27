using System;

namespace DeepCurrent
{
    // Things to remember:
    //  MVP: what the title presenter is allowed to see.
    //  The screen raises these and the presenter decides what they mean, so the layout never owns game flow.
    public interface ITitleView
    {
        event Action DiveRequested;
        event Action BayRequested;
        event Action BriefingRequested;
        event Action SettingsRequested;
        event Action AboutRequested;
        event Action QuitRequested;

        void Show(int bestSalvage);
        void Hide();
    }
}
