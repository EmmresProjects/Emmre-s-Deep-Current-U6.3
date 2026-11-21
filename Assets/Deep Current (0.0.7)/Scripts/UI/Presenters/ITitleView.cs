using System;

namespace DeepCurrent
{
    // What the title presenter is allowed to ask of the title screen.
    // The presenter never builds a widget, and the screen never decides what a button means.
    public interface ITitleView
    {
        event Action DiveRequested;
        event Action CustomizeRequested;
        event Action QuitRequested;

        void Show(int bestScore);
        void Hide();
    }
}
