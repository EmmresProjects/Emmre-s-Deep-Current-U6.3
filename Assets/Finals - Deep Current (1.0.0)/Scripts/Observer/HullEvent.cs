namespace DeepCurrent
{
    // Things to remember:
    //  One hull change, in one object: what happened, how much it was, and what is left.
    public readonly struct HullEvent
    {
        public readonly HullEventKind Kind;
        public readonly float Amount;
        public readonly float HullPercent;

        public HullEvent(HullEventKind kind, float amount, float hullPercent)
        {
            Kind = kind;
            Amount = amount;
            HullPercent = hullPercent;
        }
    }
}
