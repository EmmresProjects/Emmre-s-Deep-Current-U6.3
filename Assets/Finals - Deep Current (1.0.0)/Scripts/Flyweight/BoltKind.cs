namespace DeepCurrent
{
    // Things to remember:
    //  Player fire and hostile fire are different bolts but the same code path, so the flyweight factory keys them here instead of testing who fired.
    public enum BoltKind
    {
        Player = 0,
        Ink = 1,
        Shard = 2
    }
}
