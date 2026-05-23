using UnityEngine;

public class PlayerRuntimeService
{
    private PlayerManager playerManager;
    private GoldManager goldManager;

    public void RefreshReferences(PlayerManager playerManager, GoldManager goldManager)
    {
        this.playerManager = playerManager;
        this.goldManager = goldManager;
    }

    public PlayerData GetPlayerData()
    {
        return playerManager != null ? playerManager.playerData : null;
    }

    public Transform GetPlayerTransform()
    {
        return playerManager != null ? playerManager.playerTransform : null;
    }

    public int GetCurrentGold()
    {
        PlayerData playerData = GetPlayerData();
        return goldManager != null ? goldManager.CurrentGold : playerData != null ? playerData.gold : 0;
    }

    public bool TrySpendGold(int amount)
    {
        int currentGold = GetCurrentGold();
        if (currentGold < amount)
            return false;

        SetGold(currentGold - amount);
        return true;
    }

    public void AddGold(int amount)
    {
        SetGold(GetCurrentGold() + amount);
    }

    public void SetGold(int amount)
    {
        int sanitizedGold = Mathf.Max(0, amount);

        if (goldManager != null)
            goldManager.SetGold(sanitizedGold);

        PlayerData playerData = GetPlayerData();
        if (playerData != null)
            playerData.gold = sanitizedGold;
    }

    public void RefreshGoldUI()
    {
        if (goldManager != null)
            goldManager.UpdateGoldUI();
    }

    public void SyncGoldFromPlayerData()
    {
        PlayerData playerData = GetPlayerData();

        if (playerData != null && goldManager != null)
            goldManager.SetGold(playerData.gold);
    }

    public void ApplySaveData(GameSaveData saveData)
    {
        if (saveData == null)
            return;

        PlayerData playerData = GetPlayerData();
        if (playerData == null)
            return;

        playerData.currentHP = saveData.CurrentHP;
        playerData.maxHP = saveData.MaxHP;
        playerData.attack = saveData.Attack;
        playerData.defense = saveData.Defense;
        playerData.gold = saveData.Gold;

        SetGold(saveData.Gold);
        MovePlayerTo(saveData.Position);
    }

    public void RestorePlayerHealthToMax()
    {
        PlayerData playerData = GetPlayerData();
        if (playerData != null)
            playerData.currentHP = playerData.maxHP;
    }

    public void MovePlayerTo(Vector3 position)
    {
        Transform playerTransform = GetPlayerTransform();
        if (playerTransform == null)
            return;

        Rigidbody2D rb = playerTransform.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.position = position;
            return;
        }

        playerTransform.position = position;
    }
}
