using UnityEngine;

public class BattleSession
{
    public EnemyData EnemyData { get; private set; }
    public Enemy CurrentEnemy { get; private set; }
    public Animator EnemyAnimator { get; private set; }
    public int EnemyMaxHP { get; private set; }
    public int EnemyCurrentHP { get; private set; }
    public int EnemyAttack { get; private set; }
    public int GoldReward { get; private set; }
    public int EnemyHealCooldownTurns { get; private set; }
    public string EnemyName { get; private set; }
    public Vector3 PlayerOriginalPosition { get; private set; }
    public Vector3 EnemyOriginalPosition { get; private set; }

    public void Initialize(EnemyData enemyData, Enemy enemy, Transform playerTransform)
    {
        EnemyData = enemyData;
        CurrentEnemy = enemy;
        EnemyAnimator = enemy != null ? enemy.enemyAnimator : null;
        EnemyMaxHP = enemyData != null ? enemyData.maxHP : 0;
        EnemyCurrentHP = enemyData != null ? enemyData.maxHP : 0;
        EnemyAttack = enemyData != null ? enemyData.attack : 0;
        GoldReward = enemyData != null ? enemyData.goldReward : 0;
        EnemyHealCooldownTurns = 0;
        EnemyName = enemyData != null ? enemyData.enemyName : string.Empty;
        PlayerOriginalPosition = playerTransform != null ? playerTransform.position : Vector3.zero;
        EnemyOriginalPosition = enemy != null ? enemy.transform.position : Vector3.zero;
    }

    public void ApplyDamageToEnemy(int damage)
    {
        EnemyCurrentHP = Mathf.Max(0, EnemyCurrentHP - damage);
    }

    public bool IsEnemyDefeated()
    {
        return EnemyCurrentHP <= 0;
    }

    public bool CanEnemyUseHeal()
    {
        if (EnemyData == null || !EnemyData.canHeal || EnemyHealCooldownTurns > 0 || EnemyCurrentHP >= EnemyMaxHP)
            return false;

        float currentHpPercent = EnemyMaxHP > 0 ? (float)EnemyCurrentHP / EnemyMaxHP : 0f;
        return currentHpPercent <= Mathf.Clamp01(EnemyData.healThresholdPercent);
    }

    public int ApplyEnemyHeal(int amount)
    {
        int sanitizedHeal = Mathf.Max(1, amount);
        int previousHp = EnemyCurrentHP;
        EnemyCurrentHP = Mathf.Min(EnemyMaxHP, EnemyCurrentHP + sanitizedHeal);
        return EnemyCurrentHP - previousHp;
    }

    public void StartEnemyHealCooldown()
    {
        EnemyHealCooldownTurns = EnemyData != null ? Mathf.Max(0, EnemyData.healCooldownTurns) : 0;
    }

    public void AdvanceEnemyTurn()
    {
        if (EnemyHealCooldownTurns > 0)
            EnemyHealCooldownTurns--;
    }

    public void RestoreEnemyPosition()
    {
        if (CurrentEnemy != null)
            CurrentEnemy.transform.position = EnemyOriginalPosition;
    }

    public void Clear()
    {
        EnemyData = null;
        CurrentEnemy = null;
        EnemyAnimator = null;
        EnemyMaxHP = 0;
        EnemyCurrentHP = 0;
        EnemyAttack = 0;
        GoldReward = 0;
        EnemyHealCooldownTurns = 0;
        EnemyName = string.Empty;
        PlayerOriginalPosition = Vector3.zero;
        EnemyOriginalPosition = Vector3.zero;
    }
}
