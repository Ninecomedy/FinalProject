using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Battle/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public int maxHP = 50;
    public int attack = 10;
    public int goldReward = 10;

    [Header("Heal Skill")]
    public bool canHeal;
    public int healAmount = 15;
    [Range(0f, 1f)]
    public float healThresholdPercent = 0.5f;
    public int healCooldownTurns = 2;

    [Header("Critical Strike")]
    [Range(0f, 1f)]
    public float critChance;
    public float critDamageMultiplier = 2f;
    public string critStatusText = "CRIT!";

    [Header("Decay Skill")]
    [Range(0f, 1f)]
    public float decayChance;
    [Range(0f, 1f)]
    public float playerDefenseDebuffPercent;
    public int playerDefenseDebuffTurns = 2;
    public string decayStatusText = "DECAY";
}
