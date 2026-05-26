using UnityEngine;

public readonly struct EnemyAttackResult
{
    public EnemyAttackResult(int damage, bool isCritical, bool appliedDecay)
    {
        Damage = damage;
        IsCritical = isCritical;
        AppliedDecay = appliedDecay;
    }

    public int Damage { get; }
    public bool IsCritical { get; }
    public bool AppliedDecay { get; }
}

public class EnemyAI
{
    private readonly DamageCalculator damageCalculator;

    public EnemyAI(DamageCalculator damageCalculator)
    {
        this.damageCalculator = damageCalculator;
    }

    public EnemyAttackResult ExecuteAttack(BattleSession battleSession, PlayerData playerData, bool isDefending, float attackDebuffPercent, float defenseDebuffPercent, bool appliedDecay)
    {
        int enemyAttack = battleSession != null ? battleSession.EnemyAttack : 0;
        int modifiedEnemyAttack = damageCalculator.CalculateModifiedEnemyAttack(enemyAttack, attackDebuffPercent);

        bool isCritical = false;

        if (battleSession != null && battleSession.EnemyData != null && battleSession.EnemyData.critChance > 0f)
        {
            isCritical = Random.value < Mathf.Clamp01(battleSession.EnemyData.critChance);

            if (isCritical)
                modifiedEnemyAttack = Mathf.Max(1, Mathf.RoundToInt(modifiedEnemyAttack * Mathf.Max(1f, battleSession.EnemyData.critDamageMultiplier)));
        }

        int damage = damageCalculator.CalculateEnemyDamage(modifiedEnemyAttack, playerData, isDefending, defenseDebuffPercent);
        return new EnemyAttackResult(damage, isCritical, appliedDecay);
    }

    public bool ShouldUseHeal(BattleSession battleSession)
    {
        return battleSession != null && battleSession.CanEnemyUseHeal();
    }

    public int GetHealAmount(BattleSession battleSession)
    {
        if (battleSession == null || battleSession.EnemyData == null)
            return 0;

        return Mathf.Max(1, battleSession.EnemyData.healAmount);
    }

    public bool ShouldApplyDecay(BattleSession battleSession)
    {
        if (battleSession == null || battleSession.EnemyData == null)
            return false;

        EnemyData enemyData = battleSession.EnemyData;
        return enemyData.decayChance > 0f &&
               enemyData.playerDefenseDebuffPercent > 0f &&
               Random.value < Mathf.Clamp01(enemyData.decayChance);
    }
}
