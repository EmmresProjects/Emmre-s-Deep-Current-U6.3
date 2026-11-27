namespace DeepCurrent
{
    // Things to remember:
    //  The one line a gameplay class needs to make a noise.
    //  If the director is missing (a test scene, a headless run) the call is simply ignored.
    public static class Sfx
    {
        public static void Play(SfxId id)
        {
            if (AudioDirector.Instance != null) AudioDirector.Instance.Play(id, 1f, 1f);
        }

        public static void Play(SfxId id, float volume, float pitch)
        {
            if (AudioDirector.Instance != null) AudioDirector.Instance.Play(id, volume, pitch);
        }
    }
}
