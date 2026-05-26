using UnityEngine;

[CreateAssetMenu(fileName = "NewShopItem", menuName = "Shop/Item")]
public class ShopItem : ScriptableObject
{
    public string itemName;
    public string description;
    public int price;
    public Sprite icon;

    public int attackBonus;
    public int maxHPBonus;
    public bool restoreFullHealth;
}
