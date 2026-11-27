using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The playable rectangle in world units: 810 units tall, as wide as the window is.
    //  CameraFitter publishes it, everything that moves asks it where the walls are.
    //  Value type, so a system that holds one keeps working if the window is resized later.
    public readonly struct ArenaBounds
    {
        public readonly Vector2 Half;

        public ArenaBounds(float halfWidth, float halfHeight)
        {
            Half = new Vector2(halfWidth, halfHeight);
        }

        public ArenaBounds(Vector2 half) { Half = half; }

        public float Width { get { return Half.x * 2f; } }
        public float Height { get { return Half.y * 2f; } }

        // Keeps a point inside the walls, with its own body radius as the margin.
        public Vector2 Clamp(Vector2 point, Vector2 margin)
        {
            return new Vector2(
                Mathf.Clamp(point.x, -Half.x + margin.x, Half.x - margin.x),
                Mathf.Clamp(point.y, -Half.y + margin.y, Half.y - margin.y));
        }

        public bool IsOutside(Vector2 point, float margin)
        {
            return point.x < -Half.x - margin || point.x > Half.x + margin
                || point.y < -Half.y - margin || point.y > Half.y + margin;
        }

        // True when a body is hugging a wall; the spitter uses it to back off.
        public bool IsNearEdge(Vector2 point, float band)
        {
            return point.x < -Half.x + band || point.x > Half.x - band
                || point.y < -Half.y + band || point.y > Half.y - band;
        }
    }
}
