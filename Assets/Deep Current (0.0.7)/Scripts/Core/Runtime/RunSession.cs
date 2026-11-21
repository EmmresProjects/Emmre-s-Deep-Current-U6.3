using UnityEngine;

namespace DeepCurrent
{
    // One dive, from the first wave to the last.
    // It starts a run, clears a run, and pays out a kill.
    // The systems of the run are handed to it once, so the rest of the code can reach them from here.
    public sealed class RunSession : IEnemyRewards
    {
        readonly WaveDirector waves;
        readonly EnemySpawner enemies;
        readonly BoltSpawner bolts;
        readonly CapsuleSpawner capsules;
        readonly DiverWardrobe wardrobe;
        readonly Transform world;
        readonly UIManager ui;

        public PlayerController Player { get; }
        public ScoreKeeper Scores { get; }

        public RunSession(PlayerController player, WaveDirector waveDirector, EnemySpawner enemySpawner,
            BoltSpawner boltSpawner, CapsuleSpawner capsuleSpawner, ScoreKeeper scoreKeeper,
            DiverWardrobe diverWardrobe, Transform worldRoot, UIManager uiManager)
        {
            Player = player;
            waves = waveDirector;
            enemies = enemySpawner;
            bolts = boltSpawner;
            capsules = capsuleSpawner;
            Scores = scoreKeeper;
            wardrobe = diverWardrobe;
            world = worldRoot;
            ui = uiManager;
        }

        // Wave number and live enemy count are read by the HUD and by the playing state.
        public WaveDirector Waves => waves;
        public EnemySpawner Enemies => enemies;

        public void Begin()
        {
            Clear();

            world.gameObject.SetActive(true);
            Player.gameObject.SetActive(true);
            Player.ResetPlayer();
            wardrobe.DressSaved(Player);

            ui.ShowGameplay();
            waves.StartWave(1);
        }

        public void Clear()
        {
            Time.timeScale = 1f;
            bolts.ClearAll();
            capsules.ClearAll();
            enemies.DespawnAll();
            waves.Reset();
            Scores.ResetRun();

            Player.gameObject.SetActive(false);
            world.gameObject.SetActive(false);
        }

        public void RewardKill(Enemy enemy, bool byPlayer)
        {
            if (!enemies.Despawn(enemy)) return;
            if (!byPlayer) return;

            Scores.AddKill(enemy.score);
            capsules.TryDrop(enemy.Pos, enemy.Kind == EnemyKind.Elite);
        }
    }
}
