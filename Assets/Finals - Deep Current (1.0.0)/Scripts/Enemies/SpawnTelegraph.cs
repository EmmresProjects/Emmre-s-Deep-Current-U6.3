using System;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The dashed warning ring: 0.8 s of strobing, a ring that closes from 26 to 18 units, a dot that grows to the middle, and then the body it promised arrives.
    //  It is the only reason a contact never lands on the diver without a warning.
    public sealed class SpawnTelegraph : MonoBehaviour
    {
        float seconds;
        float clock;
        EnemyKind kind;

        SpriteRenderer ring;
        SpriteRenderer dot;

        public EnemyKind Kind { get { return kind; } }
        public int Wave { get; private set; }
        public Vector2 Spot { get { return transform.localPosition; } }

        public static SpawnTelegraph Build(Transform parent)
        {
            var host = new GameObject("Telegraph");
            host.transform.SetParent(parent, false);

            var ring = host.AddComponent<SpriteRenderer>();
            ring.sprite = EnemySprites.Part("spr_tele_ring");
            ring.sortingOrder = 8;

            var dotHost = new GameObject("Dot");
            dotHost.transform.SetParent(host.transform, false);
            var dot = dotHost.AddComponent<SpriteRenderer>();
            dot.sprite = EnemySprites.Part("spr_tele_dot");
            dot.sortingOrder = 8;

            var telegraph = host.AddComponent<SpawnTelegraph>();
            return telegraph;
        }

        void Awake()
        {
            ring = GetComponent<SpriteRenderer>();
            Transform found = transform.Find("Dot");
            if (found != null) dot = found.GetComponent<SpriteRenderer>();
        }

        public void Setup(EnemyKind enemyKind, int wave, Vector2 spot, float duration, Action<SpawnTelegraph> ready)
        {
            kind = enemyKind;
            Wave = wave;
            seconds = Mathf.Max(0.05f, duration);
            clock = 0f;

            transform.localPosition = new Vector3(spot.x, spot.y, 0f);
            transform.localRotation = Quaternion.identity;

            Color signal = EnemySignal.Of(kind);
            if (ring != null)
            {
                ring.sprite = ring.sprite != null ? ring.sprite : EnemySprites.Part("spr_tele_ring");
                ring.color = signal;
            }
            if (dot != null)
            {
                dot.sprite = dot.sprite != null ? dot.sprite : EnemySprites.Part("spr_tele_dot");
                dot.color = new Color(signal.r, signal.g, signal.b, 0f);
            }

            onReady = ready;
        }

        Action<SpawnTelegraph> onReady;

        void Update()
        {
            clock += Time.deltaTime;
            float k = Mathf.Clamp01(clock / seconds);
            float wall = Time.time;

            if (ring != null)
            {
                float radius = 26f - 8f * k;
                ring.transform.localScale = Vector3.one * EnemySprites.ScaleFor("spr_tele_ring", radius * 2f);
                ring.color = new Color(ring.color.r, ring.color.g, ring.color.b,
                    0.35f + 0.4f * Mathf.Abs(Mathf.Sin(wall * 10f)));
                ring.transform.localRotation = Quaternion.Euler(0f, 0f, wall * 40f);
            }

            if (dot != null)
            {
                float radius = 4f + 4f * k;
                dot.transform.localScale = Vector3.one * EnemySprites.ScaleFor("spr_tele_dot", radius * 2f);
                dot.color = new Color(dot.color.r, dot.color.g, dot.color.b, k);
            }

            if (clock < seconds) return;

            Action<SpawnTelegraph> ready = onReady;
            onReady = null;
            if (ready != null) ready(this);
        }
    }
}
