using UnityEngine;

namespace DeepCurrent
{
    // COMPOSITION ROOT: builds every system one time and gives each system the ones it works with.
    // GameRoot calls Build once, then it stays out of the way.
    // The order below reads as "A is given B", so no system has to look for another one at runtime.
    public sealed class GameBootstrap
    {
        readonly GameRoot root;

        public GameBootstrap(GameRoot gameRoot)
        {
            root = gameRoot;
        }

        public GameStateMachine Build()
        {
            GameSettings settings = root.settings;
            PrefabLibrary.LoadMissing(root);

            // Everything that lives inside one run hangs from the world object,
            // so a new run can switch the whole field off in one call.
            Transform world = CreateWorld();

            // Shared visual data. One hull per skin and one look per bolt kind,
            // no matter how many objects draw them.
            HullFlyweightFactory hullLooks = new HullFlyweightFactory(root.diverCatalog);
            BoltFlyweightFactory boltLooks = new BoltFlyweightFactory();

            // Run systems. Each one is handed the helper it needs right away.
            ScoreKeeper scores = new ScoreKeeper();
            WaveDirector waves = new WaveDirector(settings);
            EnemySpawner enemies = new EnemySpawner(root.jellyPrefab, root.anglerPrefab,
                root.spitterPrefab, root.elitePrefab, world);
            BoltSpawner bolts = new BoltSpawner(root.bulletPrefab, root.enemyBulletPrefab,
                world, boltLooks, settings);
            CapsuleSpawner capsules = new CapsuleSpawner(root.capsulePrefab, world, settings);
            CommandInvoker commands = new CommandInvoker();
            DiverWardrobe wardrobe = new DiverWardrobe(root.diverCatalog, hullLooks, new DiverLoadout());

            PlayerController player = CreatePlayer(settings, bolts, enemies);

            UIManager ui = UIManager.Instance;
            RunSession run = new RunSession(player, waves, enemies, bolts, capsules,
                scores, wardrobe, world, ui);
            ui.Build(root.theme, settings, run, wardrobe, root);

            // The two systems that hand work back to the run or to the player.
            enemies.Configure(new EnemyServices(player, bolts, settings, run));
            capsules.Configure(new PowerUpServices(player, commands, settings, ui));

            // Wave events go straight to the system that handles them.
            waves.OnSpawn += kind => enemies.SpawnAtEdge(kind, waves.WaveNum, player.Pos);
            waves.OnBanner += ui.Announce;
            waves.OnWaveClearBonus += scores.AddBonus;

            return new GameStateMachine(ui, run, settings, InputBridge.Instance);
        }

        Transform CreateWorld()
        {
            Transform world = new GameObject("World").transform;
            world.SetParent(root.transform, false);
            return world;
        }

        PlayerController CreatePlayer(GameSettings settings, BoltSpawner bolts, EnemySpawner enemies)
        {
            GameObject playerObject = Object.Instantiate(root.playerPrefab, root.transform);
            playerObject.name = "Player";

            PlayerController player = playerObject.GetComponent<PlayerController>();
            player.Configure(settings);
            player.Shooting.Configure(settings, bolts, enemies);
            player.ResetPlayer();

            // The diver waits out the title screen switched off.
            playerObject.SetActive(false);
            return player;
        }
    }
}
