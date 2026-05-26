using System.Collections.Generic;
using UnityEngine;

public class TurnManager
{
    public bool IsPlayerTurn { get; private set; }
    public bool IsDefending { get; private set; }
    public bool BattleEnded { get; private set; }

    private readonly Dictionary<string, int> skillCooldowns = new Dictionary<string, int>();
    private float enemyAttackDebuffPercent;
    private int enemyAttackDebuffTurns;
    private float playerDefenseDebuffPercent;
    private int playerDefenseDebuffTurns;

    public void StartBattle(IReadOnlyList<SkillData> unlockedSkills)
    {
        IsPlayerTurn = true;
        IsDefending = false;
        BattleEnded = false;
        enemyAttackDebuffPercent = 0f;
        enemyAttackDebuffTurns = 0;
        playerDefenseDebuffPercent = 0f;
        playerDefenseDebuffTurns = 0;
        skillCooldowns.Clear();

        if (unlockedSkills == null)
            return;

        for (int i = 0; i < unlockedSkills.Count; i++)
        {
            SkillData skillData = unlockedSkills[i];
            if (skillData != null && !string.IsNullOrEmpty(skillData.skillId) && !skillCooldowns.ContainsKey(skillData.skillId))
                skillCooldowns.Add(skillData.skillId, 0);
        }
    }

    public bool CanPlayerAct()
    {
        return IsPlayerTurn && !BattleEnded;
    }

    public void BeginEnemyTurn()
    {
        IsPlayerTurn = false;
    }

    public void BeginPlayerTurn()
    {
        if (!BattleEnded)
        {
            AdvanceSkillCooldowns();
            IsPlayerTurn = true;
        }
    }

    public void SetDefending()
    {
        IsDefending = true;
        BeginEnemyTurn();
    }

    public bool ConsumeDefend()
    {
        bool wasDefending = IsDefending;
        IsDefending = false;
        return wasDefending;
    }

    public void EndBattle()
    {
        BattleEnded = true;
        IsPlayerTurn = false;
        IsDefending = false;
        enemyAttackDebuffPercent = 0f;
        enemyAttackDebuffTurns = 0;
        playerDefenseDebuffPercent = 0f;
        playerDefenseDebuffTurns = 0;
        skillCooldowns.Clear();
    }

    public bool CanUseSkill(SkillData skillData)
    {
        if (skillData == null || string.IsNullOrEmpty(skillData.skillId) || BattleEnded || !IsPlayerTurn)
            return false;

        return GetSkillCooldown(skillData) <= 0;
    }

    public int GetSkillCooldown(SkillData skillData)
    {
        if (skillData == null || string.IsNullOrEmpty(skillData.skillId))
            return 0;

        if (!skillCooldowns.ContainsKey(skillData.skillId))
            skillCooldowns.Add(skillData.skillId, 0);

        return skillCooldowns[skillData.skillId];
    }

    public void UseSkill(SkillData skillData)
    {
        if (skillData == null || string.IsNullOrEmpty(skillData.skillId))
            return;

        skillCooldowns[skillData.skillId] = skillData.cooldownTurns;
        ApplyEnemyAttackDebuff(skillData.enemyAttackDebuffPercent, skillData.enemyAttackDebuffTurns);
    }

    public float GetEnemyAttackDebuffPercent()
    {
        return enemyAttackDebuffTurns > 0 ? enemyAttackDebuffPercent : 0f;
    }

    public int GetEnemyAttackDebuffTurns()
    {
        return enemyAttackDebuffTurns;
    }

    public float GetPlayerDefenseDebuffPercent()
    {
        return playerDefenseDebuffTurns > 0 ? playerDefenseDebuffPercent : 0f;
    }

    public int GetPlayerDefenseDebuffTurns()
    {
        return playerDefenseDebuffTurns;
    }

    public bool HasPlayerDefenseDebuff()
    {
        return playerDefenseDebuffTurns > 0 && playerDefenseDebuffPercent > 0f;
    }

    public void ApplyPlayerDefenseDebuff(float debuffPercent, int debuffTurns)
    {
        if (debuffPercent <= 0f || debuffTurns <= 0)
            return;

        playerDefenseDebuffPercent = Mathf.Max(playerDefenseDebuffPercent, Mathf.Clamp01(debuffPercent));
        playerDefenseDebuffTurns = Mathf.Max(playerDefenseDebuffTurns, debuffTurns);
    }

    public void CompletePlayerTurn()
    {
        if (playerDefenseDebuffTurns <= 0)
            return;

        playerDefenseDebuffTurns--;

        if (playerDefenseDebuffTurns <= 0)
        {
            playerDefenseDebuffTurns = 0;
            playerDefenseDebuffPercent = 0f;
        }
    }

    public void CompleteEnemyTurn()
    {
        if (enemyAttackDebuffTurns <= 0)
            return;

        enemyAttackDebuffTurns--;
        if (enemyAttackDebuffTurns <= 0)
        {
            enemyAttackDebuffTurns = 0;
            enemyAttackDebuffPercent = 0f;
        }
    }

    private void ApplyEnemyAttackDebuff(float debuffPercent, int debuffTurns)
    {
        if (debuffPercent <= 0f || debuffTurns <= 0)
            return;

        enemyAttackDebuffPercent = Mathf.Max(enemyAttackDebuffPercent, debuffPercent);
        enemyAttackDebuffTurns = Mathf.Max(enemyAttackDebuffTurns, debuffTurns);
    }

    private void AdvanceSkillCooldowns()
    {
        List<string> keys = new List<string>(skillCooldowns.Keys);
        for (int i = 0; i < keys.Count; i++)
        {
            string skillId = keys[i];
            if (skillCooldowns[skillId] > 0)
                skillCooldowns[skillId]--;
        }
    }
}
