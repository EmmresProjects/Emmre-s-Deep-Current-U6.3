using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  VIEW: every sprite an enemy is drawn with, and the only place an enemy's body is posed.
    //  It reads what the rules reported (AimDirection, SpinAngle, ShotCharge) in LateUpdate, after everything has moved, so a body can never be left facing its spawn angle while it swims off in another direction.
    public sealed class EnemyRig : MonoBehaviour
    {
        const int TailSegments = 6;
        const float TailSpacing = 9f;
        const float TailWobble = 4f;
        const float TailRate = 5f;

        Enemy enemy;
        SpriteRenderer body;
        SpriteRenderer[] tail;
        SpriteRenderer muzzle;
        Transform core;
        SpriteRenderer coreSkin;
        SpriteRenderer glow;

        public static EnemyRig Attach(Enemy owner)
        {
            EnemyRig rig = owner.GetComponent<EnemyRig>();
            if (rig == null) rig = owner.gameObject.AddComponent<EnemyRig>();

            rig.enemy = owner;
            return rig;
        }

        // Builds the parts this kind draws with.
        // Prefabs may already carry them, so every part is looked up by name first and only created when it is missing.
        public void Dress(EnemyKind kind, int sortingOrder)
        {
            body = GetComponent<SpriteRenderer>();
            if (body != null)
            {
                body.sortingOrder = sortingOrder;
            }

            if (kind == EnemyKind.Spitter) BuildTail(sortingOrder);
            if (kind == EnemyKind.Elite) FindEliteParts(sortingOrder);
        }

        void BuildTail(int sortingOrder)
        {
            if (tail == null)
            {
                tail = new SpriteRenderer[TailSegments];
                Sprite segment = EnemySprites.Part("spr_spitter_seg");

                for (int i = 0; i < TailSegments; i++)
                {
                    SpriteRenderer piece = Child("Seg" + (i + 1), sortingOrder - 1);
                    piece.sprite = segment;
                    piece.color = new Color(1f, 1f, 1f, 1f - i * 0.13f);
                    tail[i] = piece;
                }
            }

            if (muzzle == null)
            {
                muzzle = Child("Muzzle", sortingOrder + 1);
                muzzle.sprite = EnemySprites.Part("spr_spark");
                muzzle.color = new Color(1f, 0.478f, 0.349f, 0.8f);
                muzzle.enabled = false;
            }
        }

        void FindEliteParts(int sortingOrder)
        {
            Transform found = transform.Find("Core");
            if (found != null)
            {
                core = found;
                coreSkin = found.GetComponent<SpriteRenderer>();
                if (coreSkin != null) coreSkin.sortingOrder = sortingOrder + 1;
            }

            Transform halo = transform.Find("Glow");
            if (halo != null)
            {
                glow = halo.GetComponent<SpriteRenderer>();
                if (glow != null) glow.sortingOrder = sortingOrder - 1;
            }
        }

        SpriteRenderer Child(string name, int sortingOrder)
        {
            Transform existing = transform.Find(name);
            if (existing != null)
            {
                SpriteRenderer found = existing.GetComponent<SpriteRenderer>();
                if (found != null)
                {
                    found.sortingOrder = sortingOrder;
                    return found;
                }
            }

            var host = new GameObject(name);
            host.transform.SetParent(transform, false);

            SpriteRenderer created = host.AddComponent<SpriteRenderer>();
            created.sortingOrder = sortingOrder;
            return created;
        }

        // Pops the body once when it arrives, so a spawn reads as an arrival.
        public void Pop()
        {
            if (body == null) return;

            transform.localScale = Vector3.one * 0.72f;
            body.color = Color.white;
        }

        public void Flash() { }

        // The pose pass, after every rule has run for this frame.
        void LateUpdate()
        {
            if (enemy == null) return;

            float clock = enemy.Clock;
            Vector2 aim = enemy.AimDirection;
            float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;

            if (body != null && enemy.Look != null)
                body.color = enemy.Flashing ? Theme.Hex(0xBFFEF0) : Color.white;

            switch (enemy.Kind)
            {
                case EnemyKind.Jelly:
                    // Breathing scale: 1 + 0.1 * sin(t * 3 + phase).
                    if (body != null)
                        body.transform.localScale = Vector3.one * (enemy.Look != null ? enemy.Look.Scale : 1f)
                            * (1f + 0.1f * Mathf.Sin(clock * 3f + enemy.Phase));
                    break;

                case EnemyKind.Angler:
                    transform.localRotation = Quaternion.Euler(0f, 0f, angle);
                    break;

                case EnemyKind.Spitter:
                    transform.localRotation = Quaternion.Euler(0f, 0f, angle);
                    PoseTail(clock);
                    break;

                case EnemyKind.Elite:
                    transform.localRotation = Quaternion.Euler(0f, 0f, enemy.SpinAngle);
                    PoseCore(clock);
                    break;
            }
        }

        void PoseTail(float clock)
        {
            if (tail == null) return;

            for (int i = 0; i < tail.Length; i++)
            {
                int index = i + 1;
                float wobble = Mathf.Sin(clock * TailRate + enemy.Phase + index * 0.7f) * TailWobble;
                SpriteRenderer piece = tail[i];
                piece.transform.localPosition = new Vector3(-index * TailSpacing, wobble, 0f);

                float radius = Mathf.Max(2.5f, 8f - index * 0.9f);
                piece.transform.localScale = Vector3.one * EnemySprites.ScaleFor("spr_spitter_seg", radius * 2f);
            }

            if (muzzle == null) return;

            bool charging = enemy.ShotCharge > 0f;
            muzzle.enabled = charging;
            if (charging) muzzle.transform.localPosition = new Vector3(9f, 0f, 0f);
        }

        void PoseCore(float clock)
        {
            if (core != null)
            {
                float pulse = 1f + 0.15f * Mathf.Sin(clock * 4f + enemy.Phase);
                core.localScale = Vector3.one * pulse;
                core.localRotation = Quaternion.Euler(0f, 0f, -enemy.SpinAngle);
            }

            if (glow != null)
                glow.color = new Color(1f, 1f, 1f, 0.35f + 0.2f * Mathf.Sin(clock * 2.4f + enemy.Phase));

            // The body settles to its flying size right after the spawn pop.
            if (body != null && enemy.Look != null)
            {
                Vector3 wanted = Vector3.one * enemy.Look.Scale;
                body.transform.localScale = Vector3.Lerp(body.transform.localScale, wanted, 0.12f);
            }
        }
        public void ResetScale()
        {
            transform.localScale = Vector3.one;
        }
    }
}
