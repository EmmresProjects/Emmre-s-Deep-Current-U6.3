namespace DeepCurrent
{
    // Things to remember:
    //  What an enemy is allowed to ask for when it dies.
    //  The run pays the kill, so the enemy never knows about score, orbs, capsules or the combo.
    public interface IEnemyRewards
    {
        void RewardKill(Enemy enemy, bool byPlayer);
    }
}
