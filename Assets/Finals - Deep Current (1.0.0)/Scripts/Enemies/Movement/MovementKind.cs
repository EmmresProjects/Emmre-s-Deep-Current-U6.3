namespace DeepCurrent
{
    // Things to remember:
    //  The name of a movement rule.
    //  The enemy catalog says which one a kind uses, and the strategy factory turns the name into the object that does the maths.
    public enum MovementKind
    {
        Drift = 0,      // Jelly: slow creep straight at the diver.
        Pursue = 1,     // Angler: homing chase with a strafe wobble.
        Kite = 2,       // Spitter: hold range, back off when the diver closes in.
        Stalk = 3       // Elite: heavy, unhurried, keeps coming.
    }
}
