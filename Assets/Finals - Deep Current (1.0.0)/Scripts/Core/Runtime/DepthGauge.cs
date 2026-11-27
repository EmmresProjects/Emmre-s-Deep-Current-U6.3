namespace DeepCurrent
{
    // Things to remember:
    //  How deep the diver has got: it starts at 420 m and sinks 10 m a second, plus 2 m for every wave already cleared, which is why the trench gets worse as you go.
    public sealed class DepthGauge
    {
        readonly float start;
        readonly float perSecond;
        readonly float perWave;

        public float Meters { get; private set; }
        public int Shown { get { return (int)Meters; } }

        public DepthGauge(float startDepth, float sinkPerSecond, float sinkPerWave)
        {
            start = startDepth;
            perSecond = sinkPerSecond;
            perWave = sinkPerWave;
            Meters = startDepth;
        }

        public void Reset()
        {
            Meters = start;
        }

        public void Tick(float deltaTime, int wave)
        {
            Meters += deltaTime * (perSecond + wave * perWave);
        }
    }
}
