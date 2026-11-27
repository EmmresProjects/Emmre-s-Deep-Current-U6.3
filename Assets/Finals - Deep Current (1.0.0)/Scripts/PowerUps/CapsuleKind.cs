namespace DeepCurrent
{
    // Things to remember:
    //  The four salvage capsules.
    //  Each one becomes an ICommand, so the capsule that hands it over never knows what the effect does.
    public enum CapsuleKind
    {
        Repair = 0,
        Shield = 1,
        Rapid = 2,
        Wide = 3
    }
}
