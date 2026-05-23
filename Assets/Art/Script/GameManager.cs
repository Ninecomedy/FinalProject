using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public BattleManager battleManager;
    public ShopManager shopManager;
    public RespawnManager respawnManager;

    public int monstersDefeated = 0;
    public int monstersToWin = 3;

    public GameState CurrentState { get; private set; } = GameState.Explore;
    public event Action SkillTreeChanged;

    private PlayerManager playerManager;
    private GoldManager goldManager;
    private AudioManager audioManager;
    private PlayerRuntimeService playerRuntimeService;
    private GameSaveCoordinator saveCoordinator;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        EnsureDependencies();
        SetState(GameState.Explore);
    }

    private void Start()
    {
        playerRuntimeService.SyncGoldFromPlayerData();
    }

    public void DefeatMonster()
    {
        monstersDefeated++;
        Debug.Log("Defeated: " + monstersDefeated + "/" + monstersToWin);

        if (monstersDefeated >= monstersToWin)
            Debug.Log("You Win The Game!");
    }

    public void StartBattle(EnemyData enemyData, Enemy enemy)
    {
        EnsureDependencies();

        if (CurrentState != GameState.Explore || battleManager == null || enemyData == null || enemy == null)
            return;

        if (battleManager.StartBattle(enemyData, enemy))
            SetState(GameState.Battle);
    }

    public void EnterShop()
    {
        SetState(GameState.Shop);
    }

    public void ExitShop()
    {
        SetState(GameState.Explore);
    }

    public void HandleBattleVictory(int goldReward, Enemy enemy)
    {
        AddGold(goldReward);
        DefeatMonster();

        if (enemy != null)
            enemy.DefeatEnemy();

        SetState(GameState.Explore);
    }

    public void HandlePlayerRespawn(Transform playerTransform, PlayerMovement playerMovement, Enemy enemy)
    {
        EnsureDependencies();
        SetState(GameState.Respawn);

        if (enemy != null)
            enemy.ResetTrigger();

        RespawnPlayer(playerTransform);

        playerRuntimeService.RestorePlayerHealthToMax();

        if (playerMovement != null)
            playerMovement.ResetToIdle();

        SetState(GameState.Explore);
    }

    public PlayerData GetPlayerData()
    {
        EnsureDependencies();
        return playerRuntimeService.GetPlayerData();
    }

    public Transform GetPlayerTransform()
    {
        EnsureDependencies();
        return playerRuntimeService.GetPlayerTransform();
    }

    public int GetCurrentGold()
    {
        EnsureDependencies();
        return playerRuntimeService.GetCurrentGold();
    }

    public bool TrySpendGold(int amount)
    {
        EnsureDependencies();
        return playerRuntimeService.TrySpendGold(amount);
    }

    public void AddGold(int amount)
    {
        EnsureDependencies();
        playerRuntimeService.AddGold(amount);
    }

    public void SetGold(int amount)
    {
        EnsureDependencies();
        playerRuntimeService.SetGold(amount);
    }

    public void RefreshGoldUI()
    {
        EnsureDependencies();
        playerRuntimeService.RefreshGoldUI();
    }

    public IReadOnlyList<SkillData> GetUnlockedSkills()
    {
        return SkillTreeManager.Instance.GetUnlockedSkills();
    }

    public SkillData GetEquippedSkill()
    {
        return SkillTreeManager.Instance.GetEquippedSkill();
    }

    public bool IsSkillUnlocked(SkillData skillData)
    {
        return SkillTreeManager.Instance.IsUnlocked(skillData);
    }

    public bool CanUnlockSkill(SkillData skillData)
    {
        return SkillTreeManager.Instance.CanUnlock(skillData);
    }

    public bool TryUnlockSkill(SkillData skillData)
    {
        bool unlocked = SkillTreeManager.Instance.UnlockSkill(skillData);

        if (unlocked)
            NotifySkillTreeChanged();

        return unlocked;
    }

    public bool TryEquipSkill(SkillData skillData)
    {
        if (!IsSkillUnlocked(skillData))
            return false;

        SkillTreeManager.Instance.EquipSkill(skillData);
        NotifySkillTreeChanged();
        return true;
    }

    public bool SaveToSlot(int slot)
    {
        EnsureDependencies();
        return saveCoordinator.SaveToSlot(slot);
    }

    public bool LoadFromSlot(int slot)
    {
        EnsureDependencies();
        return saveCoordinator.LoadFromSlot(slot);
    }

    public bool HasSaveData(int slot)
    {
        EnsureDependencies();
        return saveCoordinator.HasSaveData(slot);
    }

    public void ResetAllSaveData()
    {
        EnsureDependencies();
        saveCoordinator.ResetAllSaveData();
    }

    public void SetCheckpoint(Vector3 position)
    {
        EnsureDependencies();

        if (respawnManager != null)
            respawnManager.SetCheckpoint(position);
    }

    public void RespawnPlayer(Transform playerTransform)
    {
        EnsureDependencies();

        if (respawnManager != null && playerTransform != null)
            respawnManager.RespawnPlayer(playerTransform);
    }

    public void PlayAttackSfx()
    {
        PlaySfx(audioManager != null ? audioManager.attackSound : null);
    }

    public void PlayHitSfx()
    {
        PlaySfx(audioManager != null ? audioManager.hitSound : null);
    }

    public void PlayDeathSfx()
    {
        PlaySfx(audioManager != null ? audioManager.deathSound : null);
    }

    public void PlayBuySfx()
    {
        PlaySfx(audioManager != null ? audioManager.buySound : null);
    }

    public void PlayExploreBgm()
    {
        EnsureDependencies();

        if (audioManager != null)
            audioManager.PlayExploreBGM();
    }

    public void PlayBattleBgm()
    {
        EnsureDependencies();

        if (audioManager != null)
            audioManager.PlayBattleBGM();
    }

    private void EnsureDependencies()
    {
        if (battleManager == null)
            battleManager = FindFirstObjectByType<BattleManager>();

        if (shopManager == null)
            shopManager = FindFirstObjectByType<ShopManager>();

        if (respawnManager == null)
            respawnManager = FindFirstObjectByType<RespawnManager>();

        if (playerManager == null)
            playerManager = FindFirstObjectByType<PlayerManager>();

        if (goldManager == null)
            goldManager = FindFirstObjectByType<GoldManager>();

        if (audioManager == null)
            audioManager = FindFirstObjectByType<AudioManager>();

        if (playerRuntimeService == null)
            playerRuntimeService = new PlayerRuntimeService();

        playerRuntimeService.RefreshReferences(playerManager, goldManager);

        if (saveCoordinator == null)
            saveCoordinator = new GameSaveCoordinator(playerRuntimeService, NotifySkillTreeChanged);
    }

    private void SetState(GameState state)
    {
        CurrentState = state;
        Debug.Log("Game State: " + CurrentState);
    }

    private void PlaySfx(AudioClip clip)
    {
        EnsureDependencies();

        if (audioManager != null && clip != null)
            audioManager.PlaySFX(clip);
    }

    private void NotifySkillTreeChanged()
    {
        SkillTreeChanged?.Invoke();
    }
}
