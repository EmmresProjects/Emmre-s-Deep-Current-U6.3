using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The gameplay prefabs, loaded from Resources when the scene field is empty.
    //  Keeping the fallback here means a build works even if the scene lost its references.
    public static class PrefabLibrary
    {
        public static void LoadMissing(GameRoot game)
        {
            if (game == null) return;

            if (game.playerPrefab == null) game.playerPrefab = Load("Prefabs/Player");
            if (game.bulletPrefab == null) game.bulletPrefab = Load("Prefabs/Bullet");
            if (game.enemyBulletPrefab == null) game.enemyBulletPrefab = Load("Prefabs/EnemyBullet");
            if (game.jellyPrefab == null) game.jellyPrefab = Load("Prefabs/EnemyJelly");
            if (game.anglerPrefab == null) game.anglerPrefab = Load("Prefabs/EnemyAngler");
            if (game.spitterPrefab == null) game.spitterPrefab = Load("Prefabs/EnemySpitter");
            if (game.elitePrefab == null) game.elitePrefab = Load("Prefabs/EnemyElite");
        }

        static GameObject Load(string path)
        {
            GameObject prefab = Resources.Load<GameObject>(path);
            if (prefab == null) Debug.LogWarning("[DEEPCURRENT] Missing prefab: " + path);
            return prefab;
        }
    }
}
