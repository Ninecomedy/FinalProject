using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopCatalogView
{
    private readonly Transform contentParent;
    private readonly GameObject itemButtonPrefab;

    public ShopCatalogView(Transform contentParent, GameObject itemButtonPrefab)
    {
        this.contentParent = contentParent;
        this.itemButtonPrefab = itemButtonPrefab;
    }

    public void Render(IReadOnlyList<ShopItem> shopItems, Action<ShopItem> onBuyItem)
    {
        if (itemButtonPrefab == null || contentParent == null || shopItems == null)
            return;

        Clear();

        for (int i = 0; i < shopItems.Count; i++)
        {
            ShopItem item = shopItems[i];
            if (item == null)
                continue;

            GameObject itemObject = UnityEngine.Object.Instantiate(itemButtonPrefab, contentParent);
            BindItemView(itemObject, item, onBuyItem);
        }
    }

    public void Clear()
    {
        if (contentParent == null)
            return;

        foreach (Transform child in contentParent)
            UnityEngine.Object.Destroy(child.gameObject);
    }

    private static void BindItemView(GameObject itemObject, ShopItem item, Action<ShopItem> onBuyItem)
    {
        SetImage(itemObject.transform.Find("Icon"), item.icon);
        SetText(itemObject.transform.Find("NameText"), item.itemName);
        SetText(itemObject.transform.Find("StatText"), item.description);
        SetText(itemObject.transform.Find("PriceText"), item.price + "G");
        BindBuyButton(itemObject.transform.Find("BuyButton"), item, onBuyItem);
    }

    private static void SetImage(Transform target, Sprite sprite)
    {
        if (target == null)
            return;

        Image image = target.GetComponent<Image>();
        if (image != null)
            image.sprite = sprite;
    }

    private static void SetText(Transform target, string value)
    {
        if (target == null)
            return;

        TMP_Text text = target.GetComponent<TMP_Text>();
        if (text != null)
            text.text = value;
    }

    private static void BindBuyButton(Transform target, ShopItem item, Action<ShopItem> onBuyItem)
    {
        if (target == null)
            return;

        Button button = target.GetComponent<Button>();
        if (button == null)
            return;

        button.onClick.AddListener(() => onBuyItem?.Invoke(item));
    }
}
