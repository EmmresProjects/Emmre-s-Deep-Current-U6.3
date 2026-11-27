namespace DeepCurrent
{
    // Things to remember:
    //  FLYWEIGHT (factory): the one way to ask for an enemy's shared data.
    //  Callers pass a kind and get the same object back every time, so the pool can hold a hundred bodies and still keep one sprite, one radius and one score per kind.
    public sealed class EnemyFlyweightFactory
    {
        readonly EnemyCatalog catalog;

        public EnemyFlyweightFactory(EnemyCatalog enemyCatalog)
        {
            catalog = enemyCatalog ?? EnemyCatalog.CreateDefault();
        }

        public int SharedCount { get { return catalog.SharedCount; } }

        public EnemyFlyweight Get(EnemyKind kind)
        {
            return catalog.Get(kind);
        }
    }
}
