using UnityEngine;

public class DamageCalculator
{
    public int CalculatePlayerDamage(PlayerData playerData)
    {
        if (playerData == null)
            return 0;

        return Mathf.Max(1, playerData.attack);
    }

    public int CalculateSkillDamage(PlayerData playerData, SkillData skillData)
    {
        if (playerData == null || skillData == null)
            return 0;

        return Mathf.Max(1, Mathf.RoundToInt(playerData.attack * skillData.damageMultiplier));
    }

    public int CalculateModifiedEnemyAttack(int enemyAttack, float attackDebuffPercent)
    {
        float clampedDebuff = Mathf.Clamp01(attackDebuffPercent);
        return Mathf.Max(1, Mathf.RoundToInt(enemyAttack * (1f - clampedDebuff)));
    }

    public int CalculateEnemyDamage(int enemyAttack, PlayerData playerData, bool isDefending, float defenseDebuffPercent = 0f)
    {
        int defense = playerData != null ? playerData.defense : 0;
        int modifiedDefense = Mathf.RoundToInt(defense * (1f - Mathf.Clamp01(defenseDebuffPercent)));
        int damage = Mathf.Max(1, enemyAttack - Mathf.Max(0, modifiedDefense));

        if (isDefending)
            damage = Mathf.Max(1, Mathf.RoundToInt(damage * 0.25f));

        return damage;
    }
}
