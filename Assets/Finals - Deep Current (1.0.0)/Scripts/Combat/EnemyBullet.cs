using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Hostile fire: ink from a spitter, shards from an elite.
    //  Same flight, one difference: it looks for the diver, and it is gated by the i-frames so a volley can never chew through a hull in a single frame.
    public sealed class EnemyBullet : Projectile
    {
        float damage = 10f;
        PlayerController diver;
        Color spark = Color.white;

        protected override float ExitMargin { get { return 80f; } }

        public void Launch(in BoltShot shot, PlayerController player, float hitDamage, Color sparkColor)
        {
            diver = player;
            damage = hitDamage;
            spark = sparkColor;
            Launch(shot);
        }

        protected override bool OnStep(Vector2 position)
        {
            if (diver == null || diver.Dead || diver.Iframes > 0f) return false;
            if (!Touches(position, diver.Pos, diver.Radius)) return false;

            diver.Damage(damage);
            FxSpawner fx = FxSpawner.Instance;
            if (fx != null) fx.Spark(position, 6, spark, 0.6f);
            return true;
        }
    }
}
