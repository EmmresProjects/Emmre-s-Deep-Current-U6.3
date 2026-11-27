using System;
using System.Collections.Generic;

namespace DeepCurrent
{
    // Things to remember:
    //  WALKS A RUN THROUGH ITS WAVES: announce, release, clear, next.
    //  It does not know how an enemy is made, it raises OnSpawn and the spawner does it.
    //  A wave only clears when the queue and every warning ring and body are gone.
    public sealed class WaveDirector
    {
        const float FirstReleaseDelay = 0.3f;

        enum Phase { Idle, Announce, Active, Clear }

        readonly GameSettings settings;
        readonly WaveQueueBuilder builder;
        readonly List<EnemyKind> queue = new List<EnemyKind>();

        Phase phase = Phase.Idle;
        float timer;

        public int WaveNum { get; private set; }
        public int QueuedCount { get { return queue.Count; } }
        public bool Running { get { return phase != Phase.Idle; } }

        public event Action<EnemyKind> OnSpawn;
        public event Action<string> OnBanner;
        public event Action<int> OnWaveClearBonus;
        public event Action<int> OnWaveStart;

        public WaveDirector(GameSettings gameSettings)
        {
            settings = gameSettings;
            builder = new WaveQueueBuilder(gameSettings);
        }

        public void Reset()
        {
            phase = Phase.Idle;
            queue.Clear();
            WaveNum = 0;
            timer = 0f;
        }

        public void StartWave(int waveNumber)
        {
            WaveNum = waveNumber;
            phase = Phase.Announce;
            timer = settings.waveAnnounceTime;
            builder.Fill(queue, waveNumber);

            if (OnBanner != null) OnBanner("WAVE " + waveNumber.ToString("00") + " \u00B7 CONTACTS INBOUND");
            if (OnWaveStart != null) OnWaveStart(waveNumber);
        }

        // Contacts = bodies alive + warning rings still closed.
        public void Update(float deltaTime, int contacts)
        {
            switch (phase)
            {
                case Phase.Announce:
                    timer -= deltaTime;
                    if (timer > 0f) return;

                    phase = Phase.Active;
                    timer = FirstReleaseDelay;
                    break;

                case Phase.Active:
                    if (queue.Count > 0)
                    {
                        timer -= deltaTime;
                        if (timer > 0f) return;

                        timer = System.Math.Max(settings.spawnIntervalMin,
                            settings.spawnInterval - WaveNum * settings.spawnIntervalShrinkPerWave);

                        EnemyKind next = queue[0];
                        queue.RemoveAt(0);
                        if (OnSpawn != null) OnSpawn(next);
                        return;
                    }

                    if (contacts == 0) FinishWave();
                    break;

                case Phase.Clear:
                    timer -= deltaTime;
                    if (timer <= 0f) StartWave(WaveNum + 1);
                    break;
            }
        }

        void FinishWave()
        {
            phase = Phase.Clear;
            timer = settings.waveClearTime;

            int bonus = settings.waveClearBonusBase + WaveNum * settings.waveClearBonusPerWave;
            if (OnBanner != null) OnBanner("SECTOR SECURED · +" + bonus);
            if (OnWaveClearBonus != null) OnWaveClearBonus(bonus);
            Sfx.Play(SfxId.Wave, 0.8f, 1f);
        }
    }
}
