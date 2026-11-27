namespace DeepCurrent
{
    // Things to remember:
    //  What the run is allowed to say to the player.
    //  The wave director, the combo and the death burst all speak through this, so no gameplay system needs to know the canvas exists, and a test can hand in a recorder instead.
    public interface IAnnouncer
    {
        void Banner(string text);
        void ComboPop(int count);
        void ComboHide();
        void HideHud();
    }
}
