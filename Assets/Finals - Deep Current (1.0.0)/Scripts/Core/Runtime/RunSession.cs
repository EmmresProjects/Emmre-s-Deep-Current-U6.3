using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  One dive, from the first wave to the last.
    //  It starts a run, clears a run, and pays out a kill.
    //  Every system of the dive is handed to it once, so a state can reach anything it needs from here without looking it up.
    public sealed class RunSession : IEnemyRewards
    {
        readonly WaveDirector waves;
        readonly EnemySpawner enemies;
        readonly BoltSpawner bolts;
        readonly CapsuleSpawner capsules;
        readonly DiverWardrobe wardrobe;
        readonly Transform world;
        readonly FxSpawner fx;
        readonly ScreenOverlay overlay;
        readonly IAnnouncer announcer;

        public PlayerController Player { get; private set; }
        public ScoreKeeper Scores { get; }
        public RunTelemetry Telemetry { get; }
        public OrbField Orbs { get; private set; }
        public ComboTracker Combos { get; }
        public DepthGauge Depth { get; }
        public GameSettings Settings { get; }

        public bool PlayerDead { get { return Player == null || Player.Dead; } }

        // Everything that can still turn up this wave: rings that have not opened and the bodies already out.
        // The wave only clears when this hits zero.
        public int Contacts { get { return enemies.Count + enemies.PendingCount; } }
        public int WaveNum { get { return waves.WaveNum; } }

        public WaveDirector Waves { get { return waves; } }
        public EnemySpawner Enemies { get { return enemies; } }
        public BoltSpawner Bolts { get { return bolts; } }
        public CapsuleSpawner Capsules { get { return capsules; } }

        public RunSession(GameSettings settings, PlayerController diver, WaveDirector waveDirector,
            EnemySpawner enemySpawner, BoltSpawner boltSpawner, CapsuleSpawner capsuleSpawner,
            ScoreKeeper scoreKeeper, DiverWardrobe diverWardrobe, Transform worldRoot, FxSpawner effects,
            ScreenOverlay screenOverlay, IAnnouncer voice, RunTelemetry telemetry, ComboTracker combo,
            DepthGauge depth)
        {
            Settings = settings;
            Player = diver;
            waves = waveDirector;
            enemies = enemySpawner;
            bolts = boltSpawner;
            capsules = capsuleSpawner;
            Scores = scoreKeeper;
            wardrobe = diverWardrobe;
            world = worldRoot;
            fx = effects;
            overlay = screenOverlay;
            announcer = voice;
            Telemetry = telemetry;
            Combos = combo;
            Depth = depth;
        }

        public void AttachOrbs(OrbField orbField)
        {
            Orbs = orbField;
            Orbs.PlayerRef = Player;
        }

        public void Begin()
        {
            Clear();

            world.gameObject.SetActive(true);
            Player.gameObject.SetActive(true);
            Player.ResetPlayer();
            wardrobe.DressSaved(Player);

            if (overlay != null) overlay.SetCritical(false);
            waves.StartWave(1);
        }

        public void Clear()
        {
            Time.timeScale = 1f;

            bolts.ClearAll();
            capsules.ClearAll();
            if (Orbs != null) Orbs.ClearAll();
            enemies.DespawnAll();
            waves.Reset();
            Scores.ResetRun();
            Combos.Reset();
            Depth.Reset();
            Telemetry.Reset();
            if (fx != null) fx.ClearAll();

            if (Player != null) Player.gameObject.SetActive(false);
            if (world != null) world.gameObject.SetActive(false);
        }

        // A frame of the dive itself: the pickups, the depth clock, the combo window and the wave clock.
        // Bodies and bolts are ticked by the playing state, in the order the HTML loop used.
        public void Tick(float deltaTime, bool live)
        {
            Orbs.Tick(deltaTime, live);
            if (live) Depth.Tick(deltaTime, waves.WaveNum);
            if (Combos.Tick(deltaTime)) announcer.ComboHide();

            waves.Update(deltaTime, Contacts);
            Scores.Tick(deltaTime);
        }

        // A kill is paid out by the run that owns the score: no observer needed, the whole reward is one transaction.
        public void RewardKill(Enemy enemy, bool byPlayer)
        {
            if (enemy == null) return;

            Vector2 spot = enemy.Pos;
            EnemyKind kind = enemy.Kind;
            bool elite = kind == EnemyKind.Elite;
            Color signal = EnemySignal.Of(kind);

            if (!enemies.Despawn(enemy)) return;

            if (fx != null) fx.Spark(spot, elite ? 38 : 18, signal, elite ? 1.8f : 1f);
            Sfx.Play(elite ? SfxId.BoomBig : SfxId.Boom, elite ? 1f : 0.8f, elite ? 0.9f : 1.05f);

            if (CameraShaker.Instance != null)
                CameraShaker.Instance.Shake(elite ? Settings.eliteKillShake : Settings.killShake);

            if (!byPlayer) return;

            Combos.Register();
            int points = enemy.Score * Combos.Multiplier;
            Scores.AddKill(points);

            if (announcer != null) announcer.ComboPop(Combos.Count);
            if (fx != null) fx.Text(spot + new Vector2(0f, 18f), "+" + points, fx.Theme.scoreText);

            Orbs.Drop(spot, elite ? 7 : 1 + Random.Range(0, 2));
            capsules.TryDrop(spot, elite);
        }

        // The diver's hull ran out: 60 mint sparks, 30 amber, and the camera thrown wide.
        public void OnDiverDied()
        {
            Combos.Reset();
            if (announcer != null)
            {
                announcer.ComboHide();
                announcer.HideHud();
            }

            if (fx != null)
            {
                fx.Spark(Player.Pos, 60, fx.Theme.deathBurst, 2.4f);
                fx.Spark(Player.Pos, 30, fx.Theme.amber, 1.6f);
            }
        }
    }
}
