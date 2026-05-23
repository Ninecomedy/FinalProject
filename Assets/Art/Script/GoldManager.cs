using UnityEngine;
using TMPro;

public class GoldManager : MonoBehaviour
{
    public static GoldManager Instance;

    public int currentGold = 100;
    public TMP_Text hudGoldText;
    public TMP_Text shopGoldText;
    public int CurrentGold => currentGold;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        UpdateGoldUI();
    }

    public bool SpendGold(int amount)
    {
        if (currentGold < amount)
        {
            Debug.Log("Not enough gold!");
            return false;
        }

        currentGold -= amount;
        UpdateGoldUI();
        return true;
    }

    public void AddGold(int amount)
    {
        currentGold += amount;
        UpdateGoldUI();
    }

    public void SetGold(int amount)
    {
        currentGold = Mathf.Max(0, amount);
        UpdateGoldUI();
    }

    public void UpdateGoldUI()
    {
        if (hudGoldText != null)
            hudGoldText.text = currentGold.ToString();

        if (shopGoldText != null)
            shopGoldText.text = currentGold.ToString();
    }
}
