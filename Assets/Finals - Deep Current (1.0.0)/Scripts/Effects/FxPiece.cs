using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  One pooled particle.
    //  Three shapes came out of the HTML canvas: a spark that shrinks as it fades, a shock ring that expands, and a bubble that rises and sways.
    //  A piece knows its own curve and nothing else.
    public class FxPiece : MonoBehaviour
    {
        public enum Piece { Spark = 0, Ring = 1, Bubble = 2 }

        SpriteRenderer skin;
        Vector2 spot;
        Vector2 velocity;
        float lifeLeft;
        float lifeMax;
        float size;
        float radius;
        float growSpeed;
        float nativeDiameter = 1f;
        Color tint;
        Piece shape;

        public bool Alive { get { return lifeLeft > 0f; } }
        public Piece Shape { get { return shape; } }

        public void Init(Sprite sprite, int sortingOrder)
        {
            skin = GetComponent<SpriteRenderer>();
            if (skin == null) skin = gameObject.AddComponent<SpriteRenderer>();

            skin.sprite = sprite;
            skin.sortingOrder = sortingOrder;
            nativeDiameter = sprite != null ? sprite.rect.width / sprite.pixelsPerUnit : 1f;
            if (nativeDiameter < 0.0001f) nativeDiameter = 1f;
        }

        public void LaunchSpark(Vector2 position, float speed, float seconds, float diameter, Color color)
        {
            shape = Piece.Spark;
            spot = position;
            velocity = new Vector2(Mathf.Cos(Random.Range(0f, Mathf.PI * 2f)),
                Mathf.Sin(Random.Range(0f, Mathf.PI * 2f))) * speed;
            lifeLeft = seconds;
            lifeMax = seconds;
            size = diameter;
            tint = color;
            Show();
        }

        public void LaunchRing(Vector2 position, float startRadius, float expandSpeed, float seconds, Color color)
        {
            shape = Piece.Ring;
            spot = position;
            radius = startRadius;
            growSpeed = expandSpeed;
            lifeLeft = seconds;
            lifeMax = seconds;
            tint = color;
            Show();
        }

        public void LaunchBubble(Vector2 position, float rise, float drift, float seconds, float diameter, Color color)
        {
            shape = Piece.Bubble;
            spot = position;
            velocity = new Vector2(Random.Range(-drift, drift), rise);
            lifeLeft = seconds;
            lifeMax = seconds;
            size = diameter;
            tint = color;
            Show();
        }

        void Show()
        {
            gameObject.SetActive(true);
            Paint(1f);
        }

        // Returns true when the piece is spent and can go back to its pool.
        public bool Step(float deltaTime, float clock)
        {
            lifeLeft -= deltaTime;
            if (lifeLeft <= 0f) return true;

            switch (shape)
            {
                case Piece.Ring:
                    radius += growSpeed * deltaTime;
                    growSpeed *= Mathf.Exp(-3f * deltaTime);
                    break;

                case Piece.Bubble:
                    spot += velocity * deltaTime;
                    spot.x += Mathf.Sin(clock * 4f + spot.x) * 8f * deltaTime;
                    break;

                default:
                    spot += velocity * deltaTime;
                    velocity *= Mathf.Exp(-2.4f * deltaTime);
                    break;
            }

            Paint(Mathf.Clamp01(lifeLeft / lifeMax));
            return false;
        }

        void Paint(float fade)
        {
            transform.localPosition = new Vector3(spot.x, spot.y, 0f);

            float diameter;
            float alpha;

            switch (shape)
            {
                case Piece.Ring:
                    diameter = radius * 2f;
                    alpha = fade;
                    break;

                case Piece.Bubble:
                    diameter = size * 2f;
                    alpha = fade * 0.9f;
                    break;

                default:
                    diameter = (size * fade + 0.4f) * 2f;
                    alpha = fade * 0.9f;
                    break;
            }

            transform.localScale = Vector3.one * Mathf.Max(0.01f, diameter / nativeDiameter);
            if (skin != null) skin.color = new Color(tint.r, tint.g, tint.b, alpha);
        }

        public void Sleep()
        {
            lifeLeft = 0f;
            gameObject.SetActive(false);
        }
    }
}
