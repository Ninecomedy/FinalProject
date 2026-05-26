using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public PlayerData playerData;
    public GameObject shopUI;
    public Transform contentParent;
    public GameObject itemButtonPrefab;
    public List<ShopItem> shopItems = new List<ShopItem>();

    private ShopCatalogView catalogView;
    private bool isShopOpen = false;

    private void Awake()
    {
        catalogView = new ShopCatalogView(contentParent, itemButtonPrefab);
    }

    public void ToggleShop()
    {
        if (isShopOpen)
            CloseShop();
        else
            OpenShop();
    }

    public void OpenShop()
    {
        if (shopUI == null || isShopOpen)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.CurrentState != GameState.Explore &&
            GameManager.Instance.CurrentState != GameState.Shop)
            return;

        shopUI.SetActive(true);

        if (GameManager.Instance != null)
            GameManager.Instance.RefreshGoldUI();

        catalogView.Render(shopItems, BuyItem);
        isShopOpen = true;

        if (GameManager.Instance != null)
            GameManager.Instance.EnterShop();
    }

    public void CloseShop()
    {
        if (shopUI == null)
            return;

        shopUI.SetActive(false);
        catalogView.Clear();
        isShopOpen = false;

        if (GameManager.Instance != null)
            GameManager.Instance.ExitShop();
    }

    private void BuyItem(ShopItem item)
    {
        EnsurePlayerData();

        ShopPurchaseService purchaseService = new ShopPurchaseService(GameManager.Instance, playerData);
        bool success = purchaseService.TryPurchase(item);

        if (!success)
            return;

        Debug.Log("Bought: " + item.itemName);
    }

    private void EnsurePlayerData()
    {
        if (GameManager.Instance == null)
            return;

        PlayerData sharedPlayerData = GameManager.Instance.GetPlayerData();

        if (sharedPlayerData != null)
            playerData = sharedPlayerData;
    }
}
