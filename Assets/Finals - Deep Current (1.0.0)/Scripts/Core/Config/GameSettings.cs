using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Every number the game is tuned with, copied from the HTML source (DC.cs there).
    //  Nothing else in the project holds a magic number: if a value is not here it is either a piece of art or an enemy's own data in the enemy catalog.
    //  ScriptableObject so a designer can retune the build without touching code, but the defaults below are the shipped values, so a missing asset still plays identically.
    public class GameSettings : ScriptableObject
    {
        [Header("Diver")]
        public float playerMaxHp = 100f;
        public float playerMaxSpeed = 330f;
        public float playerAccel = 8f;
        public float playerRadius = 15f;
        public float iframeTime = 0.9f;
        public float arenaPadding = 20f;

        [Header("Shooting")]
        public float fireCooldown = 0.16f;
        public float rapidCooldown = 0.085f;
        public float bulletSpeed = 640f;
        public float bulletLife = 0.9f;
        public float bulletRadius = 5f;
        public float enemyBulletDamage = 10f;
        public float bulletMuzzleOffset = 24f;
        public float bulletDrag = 0.3f;

        [Header("Power-ups")]
        public float repairAmount = 35f;
        public float shieldDuration = 6f;
        public float rapidDuration = 7f;
        public float spreadDuration = 7f;
        public float spreadAngle = 0.18f;
        public int spreadBoltCount = 3;

        [Header("Salvage")]
        public int orbMaxCount = 80;
        public float orbMagnetRadius = 150f;
        public float orbCollectRadius = 20f;
        public int orbValue = 15;
        public float orbMagnetAccel = 900f;
        public float orbDrag = 2f;
        public float capsuleLife = 12f;
        public float capsuleMagnetRadius = 170f;
        public float capsuleMagnetSpeed = 220f;
        public float capsuleCollectRadius = 24f;
        public float capsuleDropChance = 0.13f;
        public float capsuleBlinkTime = 3f;

        [Header("Combo")]
        public int comboMax = 30;
        public float comboWindow = 4f;

        [Header("Waves")]
        public float telegraphTime = 0.8f;
        public float waveAnnounceTime = 2.4f;
        public float waveClearTime = 2.1f;
        public float deathDelay = 1.7f;
        public float spawnInterval = 1.15f;
        public float spawnIntervalMin = 0.35f;
        public float spawnIntervalShrinkPerWave = 0.05f;
        public int waveClearBonusBase = 100;
        public int waveClearBonusPerWave = 50;
        public int waveBaseCount = 6;
        public int waveCountPerWave = 2;
        public int waveCountMax = 24;
        public float spitterChance = 0.22f;
        public float jellyChance = 0.62f;
        public int eliteEveryNWaves = 4;

        [Header("Depth")]
        public float depthStart = 420f;
        public float depthPerSecond = 10f;
        public float depthPerWave = 2f;
        public float depthRailSpan = 500f;

        [Header("Feedback")]
        public float shakeCap = 26f;
        public float shakeDecay = 6f;
        public float fireShake = 0.5f;
        public float hurtShake = 12f;
        public float killShake = 4f;
        public float eliteKillShake = 14f;
        public int maxParticles = 430;
        public float bannerSeconds = 2.3f;
        public float hitFlashSeconds = 0.38f;

        // The one place a caller gets a ready set of numbers when no asset is wired.
        public static GameSettings CreateDefault()
        {
            return CreateInstance<GameSettings>();
        }
    }
}
