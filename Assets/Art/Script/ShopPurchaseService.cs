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
        if (gameManager == null || playerData == null || item == null)
            return false;

        if (!gameManager.TrySpendGold(item.price))
            return false;

        playerData.attack += item.attackBonus;
        playerData.maxHP += item.maxHPBonus;
        playerData.currentHP = Mathf.Min(playerData.currentHP + item.maxHPBonus, playerData.maxHP);

        if (item.restoreFullHealth)
            playerData.currentHP = playerData.maxHP;

        gameManager.PlayBuySfx();
        return true;
    }
}
