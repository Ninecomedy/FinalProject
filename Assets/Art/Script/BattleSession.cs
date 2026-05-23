using UnityEngine;

public class BattleSession
{
    public Enemy CurrentEnemy { get; private set; }
    public Animator EnemyAnimator { get; private set; }
    public int EnemyMaxHP { get; private set; }
    public int EnemyCurrentHP { get; private set; }
    public int EnemyAttack { get; private set; }
    public int GoldReward { get; private set; }
    public string EnemyName { get; private set; }
    public Vector3 PlayerOriginalPosition { get; private set; }
    public Vector3 EnemyOriginalPosition { get; private set; }

    public void Initialize(EnemyData enemyData, Enemy enemy, Transform playerTransform)
    {
        CurrentEnemy = enemy;
        EnemyAnimator = enemy != null ? enemy.enemyAnimator : null;
        EnemyMaxHP = enemyData != null ? enemyData.maxHP : 0;
        EnemyCurrentHP = enemyData != null ? enemyData.maxHP : 0;
        EnemyAttack = enemyData != null ? enemyData.attack : 0;
        GoldReward = enemyData != null ? enemyData.goldReward : 0;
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

    public void RestoreEnemyPosition()
    {
        if (CurrentEnemy != null)
            CurrentEnemy.transform.position = EnemyOriginalPosition;
    }

    public void Clear()
    {
        CurrentEnemy = null;
        EnemyAnimator = null;
        EnemyMaxHP = 0;
        EnemyCurrentHP = 0;
        EnemyAttack = 0;
        GoldReward = 0;
        EnemyName = string.Empty;
        PlayerOriginalPosition = Vector3.zero;
        EnemyOriginalPosition = Vector3.zero;
    }
}
