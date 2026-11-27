using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The particle system from the canvas: spark(), bubble() and the shock ring that came with every burst.
    //  It pools its pieces, caps the field at 430, and owns the floating text pool too, so one call site covers every bit of "juice" in the game.
    public class FxSpawner : Singleton<FxSpawner>
    {
        readonly List<FxPiece> field = new List<FxPiece>();
        readonly Stack<FxPiece> spare = new Stack<FxPiece>();
        readonly List<FloatingText> texts = new List<FloatingText>();
        readonly Stack<FloatingText> spareTexts = new Stack<FloatingText>();

        Sprite sparkSprite;
        Sprite ringSprite;
        Sprite bubbleSprite;

        public Theme Theme { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            sparkSprite = Resources.Load<Sprite>("Sprites/spr_spark");
            ringSprite = Resources.Load<Sprite>("Sprites/spr_ring_fx");
            bubbleSprite = Resources.Load<Sprite>("Sprites/spr_bubble");
        }

        public void Configure(Theme theme, int particleCap)
        {
            Theme = theme != null ? theme : Theme.CreateDefault();
            Cap = particleCap;
        }

        public int Cap { get; private set; } = 430;

        // Spark(x, y, n, color, pow) + one shock ring.
        public void Spark(Vector2 position, int count, Color color, float power)
        {
            for (int i = 0; i < count; i++)
            {
                FxPiece piece = Take(sparkSprite, 40);
                if (piece == null) return;

                piece.LaunchSpark(position, Random.Range(60f, 340f) * power,
                    Random.Range(0.35f, 0.85f), Random.Range(1.4f, 3.4f), color);
                field.Add(piece);
            }

            FxPiece ring = Take(ringSprite, 40);
            if (ring != null)
            {
                ring.LaunchRing(position, 6f, 280f * power, 0.5f, color);
                field.Add(ring);
            }
        }

        // A plain burst with no ring, used when a body pops without being shot.
        public void Burst(Vector2 position, Color color, int count, float speed, float seconds, float diameter)
        {
            for (int i = 0; i < count; i++)
            {
                FxPiece piece = Take(sparkSprite, 40);
                if (piece == null) return;

                piece.LaunchSpark(position, speed, seconds, diameter, color);
                field.Add(piece);
            }
        }

        public void Bubble(Vector2 position)
        {
            FxPiece piece = Take(bubbleSprite, 39);
            if (piece == null) return;

            piece.LaunchBubble(position, Random.Range(22f, 46f), 12f, Random.Range(0.6f, 1.4f),
                Random.Range(1f, 3f), Theme != null ? Theme.bubble : Color.white);
            field.Add(piece);
        }

        public void Text(Vector2 position, string text, Color color, float size = 14f)
        {
            FloatingText popup = spareTexts.Count > 0 ? spareTexts.Pop() : FloatingText.Build(transform);
            popup.Play(text, position, color, size, 1f);
            texts.Add(popup);
        }

        FxPiece Take(Sprite sprite, int sortingOrder)
        {
            FxPiece piece = spare.Count > 0 ? spare.Pop() : BuildPiece();
            if (piece == null) return null;

            piece.Init(sprite, sortingOrder);
            piece.gameObject.SetActive(true);
            return piece;
        }

        FxPiece BuildPiece()
        {
            var host = new GameObject("Fx");
            host.transform.SetParent(transform, false);
            return host.AddComponent<FxPiece>();
        }

        public void Tick(float deltaTime, float clock)
        {
            for (int i = field.Count - 1; i >= 0; i--)
            {
                FxPiece piece = field[i];
                if (!piece.Step(deltaTime, clock)) continue;

                piece.Sleep();
                spare.Push(piece);
                field.RemoveAt(i);
            }

            // The canvas kept a hard cap; the oldest piece gives way for the newest.
            while (field.Count > Cap)
            {
                field[0].Sleep();
                spare.Push(field[0]);
                field.RemoveAt(0);
            }

            for (int i = texts.Count - 1; i >= 0; i--)
            {
                if (!texts[i].Step(deltaTime)) continue;

                texts[i].gameObject.SetActive(false);
                spareTexts.Push(texts[i]);
                texts.RemoveAt(i);
            }
        }

        public int LiveCount { get { return field.Count; } }

        public void ClearAll()
        {
            for (int i = 0; i < field.Count; i++)
            {
                field[i].Sleep();
                spare.Push(field[i]);
            }
            field.Clear();

            for (int i = 0; i < texts.Count; i++)
            {
                texts[i].gameObject.SetActive(false);
                spareTexts.Push(texts[i]);
            }
            texts.Clear();
        }
    }
}
