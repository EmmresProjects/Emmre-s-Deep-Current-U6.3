namespace DeepCurrent
{
    // What an enemy asks for when it dies: someone that pays out the kill.
    // The enemy holds this small contract instead of the whole run.
    public interface IEnemyRewards
    {
        void RewardKill(Enemy enemy, bool byPlayer);
    }
}
