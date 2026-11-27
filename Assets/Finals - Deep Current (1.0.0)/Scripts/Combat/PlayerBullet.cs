using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The diver's dart.
    //  It kills the first contact it touches (radius + 5) and gives up its flight there, so one bolt can never clear a line of enemies.
    public sealed class PlayerBullet : Projectile
    {
        const float HitPadding = 5f;

        IReadOnlyList<Enemy> targets;

        public void Launch(in BoltShot shot, IReadOnlyList<Enemy> enemies)
        {
            targets = enemies;
            Launch(shot);
        }

        protected override bool OnStep(Vector2 position)
        {
            if (targets == null) return false;

            for (int i = 0; i < targets.Count; i++)
            {
                Enemy enemy = targets[i];
                if (enemy == null || enemy.Dying) continue;
                if (!Touches(position, enemy.Pos, enemy.Radius + HitPadding)) continue;

                enemy.TakeHit();
                return true;
            }

            return false;
        }
    }
}
