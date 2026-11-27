namespace DeepCurrent
{
    // Things to remember:
    //  The four things that can happen to a hull.
    //  Everything that reacts to the diver getting hit, healing or dying reacts to one of these.
    public enum HullEventKind
    {
        Damaged = 0,
        Absorbed = 1,
        Healed = 2,
        Died = 3
    }
}
