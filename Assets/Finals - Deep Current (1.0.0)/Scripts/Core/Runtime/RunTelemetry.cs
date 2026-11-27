namespace DeepCurrent
{
    // Things to remember:
    //  The quiet book-keeping of a dive: what actually got through the hull and how many hits the shield ate.
    //  It is written by an observer, never by the diver.
    public sealed class RunTelemetry
    {
        public float DamageTaken { get; private set; }
        public int HitsAbsorbed { get; private set; }

        public void Reset()
        {
            DamageTaken = 0f;
            HitsAbsorbed = 0;
        }

        public void AddDamage(float amount) { DamageTaken += amount; }
        public void AddAbsorbed() { HitsAbsorbed++; }

        public string Summary()
        {
            return "DAMAGE " + (int)DamageTaken + "  ·  ABSORBED " + HitsAbsorbed;
        }
    }
}
