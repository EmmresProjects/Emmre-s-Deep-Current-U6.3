using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  COMPOSITION ROOT: builds every system once and gives each one the systems it works with.
    //  Read down the list as "A is given B"; nothing looks anything up at runtime.
    //  GameRoot calls this once in Start and then stays out of the way.
    public sealed class GameBootstrap
    {
        readonly GameRoot root;

        public RunSession Session { get; private set; }

        public GameBootstrap(GameRoot gameRoot)
        {
            root = gameRoot;
        }

        public GameStateMachine Build(out DeepBackground background, out ScreenOverlay overlay,
            out FxSpawner fx, out CameraShaker shaker)
        {
            GameSettings settings = root.settings;
            Theme theme = root.theme;
            PrefabLibrary.LoadMissing(root);

            // Everything that belongs to a dive hangs from World, so a run can switch the whole field off in one call and the menus never see a stray body.
            Transform world = CreateWorld();

            // The picture and the sound, which stay on while the menus are up.
            AgentHost<AudioDirector>(root.transform, "Audio");
            background = DeepBackground.Create(root.transform);
            overlay = ScreenOverlay.Create(root.transform, UiSprites.Vignette, settings);
            fx = AgentHost<FxSpawner>(world, "Fx");
            fx.Configure(theme, settings.maxParticles);

            shaker = CameraFitter.Instance != null
                ? AgentHost<CameraShaker>(CameraFitter.Instance.transform, "Camera Shaker")
                : AgentHost<CameraShaker>(root.transform, "Camera Shaker");
            shaker.Configure(settings.shakeCap, settings.shakeDecay);

            // Shared visual data: one look per bolt kind, one hull per skin, one sheet per enemy.
            HullFlyweightFactory hullLooks = new HullFlyweightFactory();
            BoltFlyweightFactory boltLooks = new BoltFlyweightFactory();
            EnemyFlyweightFactory enemyLooks = new EnemyFlyweightFactory(EnemyCatalog.CreateDefault());

            DiverCatalog diverCatalog = new DiverCatalog(hullLooks);
            DiverWardrobe wardrobe = new DiverWardrobe(diverCatalog, new DiverLoadout());

            // Run systems.
            // Each one gets its helper right away.
            ScoreKeeper scores = new ScoreKeeper();
            RunTelemetry telemetry = new RunTelemetry();
            WaveDirector waves = new WaveDirector(settings);
            EnemySpawner enemies = new EnemySpawner(enemyLooks, world, settings,
                root.jellyPrefab, root.anglerPrefab, root.spitterPrefab, root.elitePrefab);
            BoltSpawner bolts = new BoltSpawner(root.bulletPrefab, root.enemyBulletPrefab, world, boltLooks, settings);
            CapsuleSpawner capsules = new CapsuleSpawner(settings, world);
            OrbField orbs = new OrbField(settings, scores, fx, world);
            ComboTracker combo = new ComboTracker(settings.comboWindow, settings.comboMax);
            DepthGauge depth = new DepthGauge(settings.depthStart, settings.depthPerSecond, settings.depthPerWave);
            CommandInvoker commands = new CommandInvoker();

            // OBSERVER (subject): the diver's hull is the one thing other systems watch.
            HullSubject hull = new HullSubject();
            PlayerController diver = CreatePlayer(settings, hull, fx, bolts, enemies);
            bolts.Configure(diver);

            UIRoot ui = AgentHost<UIRoot>(root.transform, "UI");
            ui.Build(theme, settings, wardrobe, root);

            Session = new RunSession(settings, diver, waves, enemies, bolts, capsules, scores, wardrobe, world,
                fx, overlay, ui, telemetry, combo, depth);
            Session.AttachOrbs(orbs);
            ui.BindRun(Session);

            // The systems that hand work back to the run or to the diver.
            enemies.Configure(new EnemyServices(diver, bolts, settings, Session, fx));
            capsules.Configure(new PowerUpServices(diver, commands, settings, fx));

            // OBSERVER (subscription): one line per reaction.
            // Adding a reaction means adding an observer, never editing the diver.
            hull.Subscribe(new HudHullObserver(overlay));
            hull.Subscribe(new AudioObserver());
            hull.Subscribe(new CameraShakeObserver(shaker, settings.hurtShake));
            hull.Subscribe(new TelemetryObserver(telemetry));
            // The run closes the dive itself: burst, cleared combo, no HUD while the card comes up.
            hull.Subscribe(new RunDeathObserver(Session.OnDiverDied));

            // Wave events go to whoever handles them, wired once.
            waves.OnSpawn += kind => enemies.SpawnAtEdge(kind, waves.WaveNum, diver.Pos);
            waves.OnBanner += ui.Banner;
            waves.OnWaveClearBonus += scores.AddBonus;
            waves.OnWaveStart += _ => Sfx.Play(SfxId.Wave, 0.4f, 1.35f);

            return new GameStateMachine(ui, Session, settings, InputBridge.Instance, background);
        }

        Transform CreateWorld()
        {
            Transform world = new GameObject("World").transform;
            world.SetParent(root.transform, false);
            return world;
        }

        // Adds one scene service on an object of its own name, so the hierarchy stays a list of systems instead of one crate renamed by whichever service was attached last.
        static T AgentHost<T>(Transform parent, string label) where T : Component
        {
            var host = new GameObject(label);
            host.transform.SetParent(parent, false);
            return host.AddComponent<T>();
        }

        PlayerController CreatePlayer(GameSettings settings, HullSubject hull, FxSpawner fx,
            BoltSpawner boltSpawner, EnemySpawner enemySpawner)
        {
            GameObject instance = Object.Instantiate(root.playerPrefab, root.transform);
            instance.name = "Player";

            PlayerController diver = instance.GetComponent<PlayerController>();
            if (diver == null) diver = instance.AddComponent<PlayerController>();

            diver.Configure(settings, hull, fx);
            diver.Shooting.Configure(settings, boltSpawner, enemySpawner);
            diver.ResetPlayer();

            // The diver waits out the title screen switched off.
            instance.SetActive(false);
            return diver;
        }
    }
}
