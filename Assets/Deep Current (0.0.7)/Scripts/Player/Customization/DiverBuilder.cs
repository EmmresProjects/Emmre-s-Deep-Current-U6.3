using UnityEngine;

namespace DeepCurrent
{
    // BUILDER PATTERN: collects the parts of one diver look step by step, then builds it in one call.
    // It asks the flyweight factory for the hull, so a look never holds its own copy of the sprite.
    // It does not know how the diver moves or shoots.
    public sealed class DiverBuilder
    {
        readonly HullFlyweightFactory hulls;

        HullFlyweight hull;
        Color paint = Color.white;

        public DiverBuilder(HullFlyweightFactory hullFactory)
        {
            hulls = hullFactory;
        }

        public DiverBuilder WithHull(string hullId)
        {
            hull = hulls.Get(hullId);
            return this;
        }

        public DiverBuilder WithPaint(Color tint)
        {
            paint = tint;
            return this;
        }

        public DiverLook Build()
        {
            return new DiverLook(hull, paint);
        }
    }
}
