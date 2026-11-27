using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The three timed states a capsule can give: shield, rapid fire and wide spread.
    //  They live here so the diver, the shooting code and the HUD all read one clock.
    public class PlayerPowerups : MonoBehaviour
    {
        float shieldTime;
        float rapidTime;
        float spreadTime;

        public bool ShieldActive { get { return shieldTime > 0f; } }
        public bool RapidActive { get { return rapidTime > 0f; } }
        public bool SpreadActive { get { return spreadTime > 0f; } }

        public float ShieldLeft { get { return Mathf.Max(0f, shieldTime); } }
        public float RapidLeft { get { return Mathf.Max(0f, rapidTime); } }
        public float SpreadLeft { get { return Mathf.Max(0f, spreadTime); } }

        public void Tick(float deltaTime)
        {
            shieldTime = Mathf.Max(0f, shieldTime - deltaTime);
            rapidTime = Mathf.Max(0f, rapidTime - deltaTime);
            spreadTime = Mathf.Max(0f, spreadTime - deltaTime);
        }

        public void ResetPowerups()
        {
            shieldTime = 0f;
            rapidTime = 0f;
            spreadTime = 0f;
        }

        public void ActivateShield(float seconds) { shieldTime = seconds; }
        public void ActivateRapid(float seconds) { rapidTime = seconds; }
        public void ActivateSpread(float seconds) { spreadTime = seconds; }

        // Used by the pause card and by tests to prove a capsule did something.
        public string StatusLine()
        {
            if (ShieldActive) return "SHIELD " + Mathf.CeilToInt(ShieldLeft);
            if (RapidActive) return "RAPID " + Mathf.CeilToInt(RapidLeft);
            if (SpreadActive) return "WIDE " + Mathf.CeilToInt(SpreadLeft);
            return string.Empty;
        }
    }
}
