namespace DeepCurrent
{
    // A one line message for the player, such as a wave banner or a power up pickup.
    // Commands and wave systems hold this contract instead of reaching for the UI object.
    public interface IAnnouncer
    {
        void Announce(string text);
    }
}
