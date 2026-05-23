public class EnemyAI
{
    private readonly DamageCalculator damageCalculator;

    public EnemyAI(DamageCalculator damageCalculator)
    {
        this.damageCalculator = damageCalculator;
    }

    public int ExecuteAttack(PlayerData playerData, int enemyAttack, bool isDefending, float attackDebuffPercent)
    {
        int modifiedEnemyAttack = damageCalculator.CalculateModifiedEnemyAttack(enemyAttack, attackDebuffPercent);
        return damageCalculator.CalculateEnemyDamage(modifiedEnemyAttack, playerData, isDefending);
    }
}
