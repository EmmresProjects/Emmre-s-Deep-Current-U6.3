using UnityEngine;

namespace DeepCurrent
{
    // An enemy bolt, used by the spitter's ink and the elite's shards.
    // It hits the diver once and then goes back to the pool.
    // Damage and the player size come from the spawner, so an enemy only picks the bolt look.
    public class EnemyBullet : Projectile
    {
        const float BoltExitMargin = 80f;

        float damage;
        PlayerController target;
        float targetRadius;

        protected override float ExitMargin => BoltExitMargin;

        public void Launch(BoltShot shot, PlayerController player, float playerRadius, float hitDamage)
        {
            base.Launch(shot);
            target = player;
            targetRadius = playerRadius;
            damage = hitDamage;
        }

        protected override bool OnStep(Vector2 pos)
        {
            if (target == null || target.Dead || target.Iframes > 0f) return false;

            // Hit when the bolt is close enough to the diver body.
            float reach = Radius + targetRadius;
            if ((pos - target.Pos).sqrMagnitude >= reach * reach) return false;

            target.Damage(damage);
            return true;
        }
    }
}
