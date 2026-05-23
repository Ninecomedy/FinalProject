using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkillData", menuName = "Skill Tree/Skill Data")]
public class SkillData : ScriptableObject
{
    public string skillId;
    public string skillName;
    [TextArea]
    public string description;
    public bool startUnlocked = true;
    public List<SkillData> prerequisites = new List<SkillData>();
    public int cooldownTurns = 0;
    public float damageMultiplier = 1f;
    [Range(0f, 1f)]
    public float enemyAttackDebuffPercent = 0f;
    public int enemyAttackDebuffTurns = 0;
    public string statusText = "ATK Down";
}
