using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  FLYWEIGHT (shared state): the numbers and the art every enemy of one kind shares.
    //  A body keeps only its position, its hull left and its phase; the rest is here, once.
    //  The values are the HTML tables (ETYPES radius / hp / score / color) plus the speeds its switch statement used, so the movement strategies have nothing hard coded.
    public sealed class EnemyFlyweight
    {
        public EnemyKind Kind { get; }
        public string DisplayName { get; }
        public Sprite Sprite { get; }
        public float Scale { get; }
        public int SortingOrder { get; }
        public float BaseHp { get; }
        public float Radius { get; }
        public int Score { get; }
        public float ContactDamage { get; }
        public bool ExplodesOnContact { get; }
        public Color Signal { get; }

        public EnemyFlyweight(EnemyKind kind, string displayName, Sprite sprite, float scale, int sortingOrder,
            float baseHp, float radius, int score, float contactDamage, bool explodesOnContact, Color signal)
        {
            Kind = kind;
            DisplayName = displayName;
            Sprite = sprite;
            Scale = scale;
            SortingOrder = sortingOrder;
            BaseHp = baseHp;
            Radius = radius;
            Score = score;
            ContactDamage = contactDamage;
            ExplodesOnContact = explodesOnContact;
            Signal = signal;
        }

        // Puts the shared look onto one body: sprite, size and draw order.
        public void Dress(SpriteRenderer body, Color tint)
        {
            if (body == null) return;

            body.sprite = Sprite;
            body.color = tint;
            body.sortingOrder = SortingOrder;
            body.transform.localScale = Vector3.one * Scale;
        }
    }
}
