using UnityEngine;

public class ShopPurchaseService
{
    private readonly GameManager gameManager;
    private readonly PlayerData playerData;

    public ShopPurchaseService(GameManager gameManager, PlayerData playerData)
    {
        this.gameManager = gameManager;
        this.playerData = playerData;
    }

    public bool TryPurchase(ShopItem item)
    {
        if (gameManager == null || item == null)
            return false;

        PlayerData targetPlayerData = gameManager.GetPlayerData() ?? playerData;

        if (targetPlayerData == null)
            return false;

        if (!gameManager.TrySpendGold(item.price))
            return false;

        targetPlayerData.attack += item.attackBonus;
        targetPlayerData.maxHP += item.maxHPBonus;
        targetPlayerData.currentHP = Mathf.Min(targetPlayerData.currentHP + item.maxHPBonus, targetPlayerData.maxHP);

        if (item.restoreFullHealth)
            gameManager.RestorePlayerHealthToMax();

        gameManager.PlayBuySfx();
        Debug.Log("Bought: " + item.itemName + " | HP " + targetPlayerData.currentHP + "/" + targetPlayerData.maxHP);
        return true;
    }
}
