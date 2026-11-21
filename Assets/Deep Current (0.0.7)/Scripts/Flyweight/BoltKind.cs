namespace DeepCurrent
{
    // The three bolt looks in the game.
    // Each kind has one shared flyweight, so every bolt of that kind draws the same data.
    public enum BoltKind
    {
        Player = 0,   // the diver's bolt
        Ink = 1,      // the spitter's blob
        Shard = 2     // the elite's burst piece
    }
}
