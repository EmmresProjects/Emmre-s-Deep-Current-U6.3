using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // The diver's bolt. It flies straight and pops the first enemy it touches.
    // The list of enemies is handed over at launch, so the bolt never searches the scene.
    public class PlayerBullet : Projectile
    {
        // Extra reach added to the enemy radius, so a near miss still counts.
        const float HitPadding = 5f;

        IReadOnlyList<Enemy> targets;

        public void Launch(BoltShot shot, IReadOnlyList<Enemy> enemies)
        {
            base.Launch(shot);
            targets = enemies;
        }

        public void SetAngle(float radians)
        {
            transform.localRotation = Quaternion.Euler(0f, 0f, radians * Mathf.Rad2Deg);
        }

        protected override bool OnStep(Vector2 pos)
        {
            if (targets == null) return false;

            for (int i = targets.Count - 1; i >= 0; i--)
            {
                Enemy enemy = targets[i];
                if (enemy == null) continue;

                float reach = enemy.radius + HitPadding;
                if ((pos - enemy.Pos).sqrMagnitude < reach * reach)
                {
                    enemy.TakeHit();
                    return true;
                }
            }
            return false;
        }
    }
}
