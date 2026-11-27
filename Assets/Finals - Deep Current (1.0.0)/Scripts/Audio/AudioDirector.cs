using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Same 14-voice rotation as the HTML build: sounds overlap instead of cutting each other off, and mute is one flag that also tells the UI to relabel itself.
    public class AudioDirector : Singleton<AudioDirector>
    {
        const int Voices = 14;

        readonly AudioClip[] clips = new AudioClip[10];
        AudioSource[] voices;
        int cursor;

        public bool Muted { get; private set; }
        public string MuteLabel { get { return Muted ? "SOUND: OFF" : "SOUND: ON"; } }

        protected override void Awake()
        {
            base.Awake();

            clips[(int)SfxId.Fire] = Resources.Load<AudioClip>("Audio/sfx_fire");
            clips[(int)SfxId.Hit] = Resources.Load<AudioClip>("Audio/sfx_hit");
            clips[(int)SfxId.Boom] = Resources.Load<AudioClip>("Audio/sfx_boom");
            clips[(int)SfxId.BoomBig] = Resources.Load<AudioClip>("Audio/sfx_boom_big");
            clips[(int)SfxId.Pickup] = Resources.Load<AudioClip>("Audio/sfx_pickup");
            clips[(int)SfxId.Power] = Resources.Load<AudioClip>("Audio/sfx_power");
            clips[(int)SfxId.Hurt] = Resources.Load<AudioClip>("Audio/sfx_hurt");
            clips[(int)SfxId.Wave] = Resources.Load<AudioClip>("Audio/sfx_wave");
            clips[(int)SfxId.Shield] = Resources.Load<AudioClip>("Audio/sfx_shield");
            clips[(int)SfxId.Spit] = Resources.Load<AudioClip>("Audio/sfx_spit");

            voices = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++)
            {
                var host = new GameObject("Voice" + i);
                host.transform.SetParent(transform, false);

                AudioSource voice = host.AddComponent<AudioSource>();
                voice.playOnAwake = false;
                voice.loop = false;
                voice.spatialBlend = 0f;
                voices[i] = voice;
            }
        }

        public void Play(SfxId id) { Play(id, 1f, 1f); }

        public void Play(SfxId id, float volume, float pitch)
        {
            if (Muted || voices == null) return;

            AudioClip clip = clips[(int)id];
            if (clip == null) return;

            AudioSource voice = voices[cursor];
            cursor = (cursor + 1) % voices.Length;

            if (voice.isPlaying) voice.Stop();
            voice.clip = clip;
            voice.volume = volume;
            voice.pitch = pitch;
            voice.Play();
        }

        public void ToggleMute()
        {
            SetMuted(!Muted);
        }

        public void SetMuted(bool muted)
        {
            Muted = muted;
            AudioListener.volume = muted ? 0f : 1f;

            if (UIRoot.Instance != null) UIRoot.Instance.SetMuted(muted);
        }
    }
}
