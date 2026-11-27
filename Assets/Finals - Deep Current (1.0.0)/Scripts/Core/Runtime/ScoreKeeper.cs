using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The run's money: salvage this dive, kills this dive, and the best salvage ever, which is the one number that survives a restart (PlayerPrefs, like the HTML build).
    public class ScoreKeeper
    {
        const string BestKey = "deepcurrent_best";

        public int Score { get; private set; }
        public int Kills { get; private set; }
        public int Best { get; private set; }

        // The HUD counts up to the real score instead of snapping to it.
        public float Shown { get; private set; }

        public ScoreKeeper()
        {
            Best = PlayerPrefs.GetInt(BestKey, 0);
            Shown = 0f;
        }

        public void ResetRun()
        {
            Score = 0;
            Kills = 0;
            Shown = 0f;
        }

        public void AddKill(int points)
        {
            Score += points;
            Kills++;
        }

        public void AddBonus(int points)
        {
            Score += points;
        }

        public void AddSalvage(int points)
        {
            Score += points;
        }

        public void Tick(float deltaTime)
        {
            Shown += (Score - Shown) * Mathf.Clamp01(deltaTime * 9f);
            if (Mathf.Abs(Score - Shown) < 0.5f) Shown = Score;
        }

        // Writes the record if this dive beat it, and reports whether it did.
        public bool SaveIfRecord()
        {
            if (Score <= Best) return false;

            Best = Score;
            PlayerPrefs.SetInt(BestKey, Best);
            PlayerPrefs.Save();
            return true;
        }
    }
}
