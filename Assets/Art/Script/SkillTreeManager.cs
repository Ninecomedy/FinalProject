using System.Collections.Generic;
using UnityEngine;

public class SkillTreeManager
{
    private readonly Dictionary<string, SkillData> skillsById = new Dictionary<string, SkillData>();
    private readonly List<SkillData> unlockedSkills = new List<SkillData>();

    public static SkillTreeManager Instance { get; } = new SkillTreeManager();

    public SkillData equippedSkill;

    private SkillTreeManager()
    {
        LoadSkills();
        equippedSkill = GetPrimaryBattleSkill();
    }

    public IReadOnlyList<SkillData> GetUnlockedSkills()
    {
        return unlockedSkills;
    }

    public SkillData GetPrimaryBattleSkill()
    {
        return unlockedSkills.Count > 0 ? unlockedSkills[0] : null;
    }

    public SkillData GetEquippedSkill()
    {
        return equippedSkill;
    }

    public void EquipSkill(SkillData skillData)
    {
        if (!IsUnlocked(skillData))
        {
            Debug.LogWarning("Cannot equip locked skill");
            return;
        }

        equippedSkill = skillData;
        Debug.Log("Equipped Skill: " + skillData.skillName);
    }

    public bool IsUnlocked(SkillData skillData)
    {
        return skillData != null && skillsById.ContainsKey(skillData.skillId) && unlockedSkills.Contains(skillData);
    }

    public bool CanUnlock(SkillData skillData)
    {
        if (skillData == null || string.IsNullOrEmpty(skillData.skillId) || IsUnlocked(skillData))
            return false;

        for (int i = 0; i < skillData.prerequisites.Count; i++)
        {
            SkillData prerequisite = skillData.prerequisites[i];
            if (prerequisite != null && !IsUnlocked(prerequisite))
                return false;
        }

        return true;
    }

    public bool UnlockSkill(SkillData skillData)
    {
        if (!CanUnlock(skillData))
            return false;

        unlockedSkills.Add(skillData);

        if (equippedSkill == null)
            equippedSkill = skillData;

        return true;
    }

    public string GetUnlockedSkillIdsSaveString()
    {
        List<string> ids = new List<string>();

        foreach (SkillData skill in unlockedSkills)
        {
            if (skill != null && !string.IsNullOrEmpty(skill.skillId))
                ids.Add(skill.skillId);
        }

        return string.Join(",", ids);
    }

    public string GetEquippedSkillId()
    {
        return equippedSkill != null ? equippedSkill.skillId : "";
    }

    public void LoadFromSave(string unlockedIds, string equippedId)
    {
        LoadSkills();
        unlockedSkills.Clear();

        if (!string.IsNullOrEmpty(unlockedIds))
        {
            string[] ids = unlockedIds.Split(',');

            foreach (string id in ids)
            {
                if (skillsById.TryGetValue(id, out SkillData skill))
                {
                    if (!unlockedSkills.Contains(skill))
                        unlockedSkills.Add(skill);
                }
            }
        }

        if (!string.IsNullOrEmpty(equippedId) && skillsById.TryGetValue(equippedId, out SkillData equipped))
            equippedSkill = equipped;
        else
            equippedSkill = GetPrimaryBattleSkill();
    }

    public void ResetToDefaultSkills()
    {
        LoadSkills();
        equippedSkill = GetPrimaryBattleSkill();
    }
    private void LoadSkills()
    {
        skillsById.Clear();
        unlockedSkills.Clear();

        SkillData[] allSkills = Resources.LoadAll<SkillData>("Skills");

        for (int i = 0; i < allSkills.Length; i++)
        {
            SkillData skillData = allSkills[i];

            if (skillData == null || string.IsNullOrEmpty(skillData.skillId))
                continue;

            if (!skillsById.ContainsKey(skillData.skillId))
                skillsById.Add(skillData.skillId, skillData);
        }

        foreach (SkillData skillData in skillsById.Values)
        {
            if (skillData.startUnlocked)
                unlockedSkills.Add(skillData);
        }
    }
}