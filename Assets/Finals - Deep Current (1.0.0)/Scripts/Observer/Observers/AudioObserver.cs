namespace DeepCurrent
{
    // Things to remember:
    //  The sound of a hull change: a hurt sting, a shield chime when something was eaten, and one big boom on the last hit, exactly the three the HTML build played.
    public sealed class AudioObserver : IGameObserver
    {
        public void OnHullEvent(HullEvent hullEvent)
        {
            switch (hullEvent.Kind)
            {
                case HullEventKind.Damaged:
                    Sfx.Play(SfxId.Hurt, 0.9f, 1f);
                    break;

                case HullEventKind.Absorbed:
                    Sfx.Play(SfxId.Shield, 0.7f, 1.1f);
                    break;

                // HTML killPlayer(): one big boom under the burst and the wide shake.
                case HullEventKind.Died:
                    Sfx.Play(SfxId.BoomBig, 1f, 0.9f);
                    break;
            }
        }
    }
}
