using System;
using UnityEngine;

public class GameSaveCoordinator
{
    private readonly PlayerRuntimeService playerRuntimeService;
    private readonly Action notifySkillTreeChanged;

    public GameSaveCoordinator(PlayerRuntimeService playerRuntimeService, Action notifySkillTreeChanged)
    {
        this.playerRuntimeService = playerRuntimeService;
        this.notifySkillTreeChanged = notifySkillTreeChanged;
    }

    public bool SaveToSlot(int slot)
    {
        GameSaveData saveData = BuildSaveData();
        return saveData != null && SaveSystem.Save(slot, saveData);
    }

    public bool LoadFromSlot(int slot)
    {
        if (!SaveSystem.Load(slot, out GameSaveData saveData))
            return false;

        playerRuntimeService.ApplySaveData(saveData);
        SkillTreeManager.Instance.LoadFromSave(saveData.UnlockedSkillIds, saveData.EquippedSkillId);
        notifySkillTreeChanged?.Invoke();
        return true;
    }

    public bool HasSaveData(int slot)
    {
        return SaveSystem.HasSave(slot);
    }

    public void ResetAllSaveData()
    {
        SaveSystem.ResetAllSaveData();
        SkillTreeManager.Instance.ResetToDefaultSkills();
        notifySkillTreeChanged?.Invoke();
    }

    private GameSaveData BuildSaveData()
    {
        PlayerData playerData = playerRuntimeService.GetPlayerData();
        Transform playerTransform = playerRuntimeService.GetPlayerTransform();

        if (playerData == null || playerTransform == null)
            return null;

        return new GameSaveData
        {
            CurrentHP = playerData.currentHP,
            MaxHP = playerData.maxHP,
            Attack = playerData.attack,
            Defense = playerData.defense,
            Gold = playerRuntimeService.GetCurrentGold(),
            Position = playerTransform.position,
            UnlockedSkillIds = SkillTreeManager.Instance.GetUnlockedSkillIdsSaveString(),
            EquippedSkillId = SkillTreeManager.Instance.GetEquippedSkillId()
        };
    }
}
