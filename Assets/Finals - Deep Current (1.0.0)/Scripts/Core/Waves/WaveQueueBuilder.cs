using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The wave recipe from the HTML build:
    //    Count  = min(6 + wave * 2, 24).
    //    Spitter if wave >= 3 and r < .22, else jelly if r < .62, else angler.
    //    Elites = floor(wave / 4) from wave 4 on.
    //  Then Fisher-Yates, so a wave never arrives in tidy groups.
    public sealed class WaveQueueBuilder
    {
        readonly GameSettings settings;

        public WaveQueueBuilder(GameSettings gameSettings)
        {
            settings = gameSettings;
        }

        public void Fill(List<EnemyKind> queue, int wave)
        {
            queue.Clear();

            int count = Mathf.Min(settings.waveBaseCount + wave * settings.waveCountPerWave, settings.waveCountMax);
            for (int i = 0; i < count; i++)
            {
                float roll = Random.value;

                if (wave >= 3 && roll < settings.spitterChance) queue.Add(EnemyKind.Spitter);
                else if (roll < settings.jellyChance) queue.Add(EnemyKind.Jelly);
                else queue.Add(EnemyKind.Angler);
            }

            int elites = wave >= settings.eliteEveryNWaves ? wave / settings.eliteEveryNWaves : 0;
            for (int i = 0; i < elites; i++) queue.Add(EnemyKind.Elite);

            for (int i = queue.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                EnemyKind swap = queue[i];
                queue[i] = queue[j];
                queue[j] = swap;
            }
        }
    }
}
