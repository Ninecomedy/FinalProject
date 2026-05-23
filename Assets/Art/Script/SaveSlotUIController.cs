using UnityEngine;
using UnityEngine.UI;

public class SaveSlotUIController : MonoBehaviour
{
    public GameObject saveLoadRoot;
    public GameObject saveSlotPanel;
    public GameObject loadSlotPanel;

    public Button[] saveButtons;
    public Button[] loadButtons;

    private void Start()
    {
        CloseAllPanels();
        RefreshVisibility();
        RefreshButtons();
    }

    private void OnEnable()
    {
        RefreshVisibility();
        RefreshButtons();
    }

    private void Update()
    {
        RefreshVisibility();
    }

    public void OpenSaveSlots()
    {
        if (!CanShowSaveLoadUI())
            return;

        if (saveSlotPanel == null) return;

        bool isActive = saveSlotPanel.activeSelf;

        saveSlotPanel.SetActive(!isActive);

        if (loadSlotPanel != null)
            loadSlotPanel.SetActive(false);

        Debug.Log(isActive ? "Close Save Panel" : "Open Save Panel");

        RefreshButtons();
    }

    public void OpenLoadSlots()
    {
        if (!CanShowSaveLoadUI())
            return;

        if (loadSlotPanel == null) return;

        bool isActive = loadSlotPanel.activeSelf;

        loadSlotPanel.SetActive(!isActive);

        if (saveSlotPanel != null)
            saveSlotPanel.SetActive(false);

        Debug.Log(isActive ? "Close Load Panel" : "Open Load Panel");

        RefreshButtons();
    }

    public void CloseAllPanels()
    {
        if (saveSlotPanel != null)
            saveSlotPanel.SetActive(false);

        if (loadSlotPanel != null)
            loadSlotPanel.SetActive(false);
    }

    public void SaveSlot(int slot)
    {
        if (!CanShowSaveLoadUI())
            return;

        Debug.Log("Try Save Slot " + slot);

        if (GameManager.Instance != null && GameManager.Instance.SaveToSlot(slot))
        {
            Debug.Log("Save Success Slot " + slot);
            RefreshButtons();
        }
        else
        {
            Debug.LogWarning("Save Failed Slot " + slot);
        }
    }

    public void LoadSlot(int slot)
    {
        if (!CanShowSaveLoadUI())
            return;

        Debug.Log("Try Load Slot " + slot);

        if (GameManager.Instance != null && GameManager.Instance.LoadFromSlot(slot))
        {
            Debug.Log("Load Success Slot " + slot);
            RefreshButtons();
        }
        else
        {
            Debug.LogWarning("Load Failed Slot " + slot + " No Data");
        }
    }

    public void ResetSaveData()
    {
        if (!CanShowSaveLoadUI())
            return;

        if (GameManager.Instance != null)
            GameManager.Instance.ResetAllSaveData();

        RefreshButtons();
        Debug.Log("Reset Save Data Button Clicked");
    }

    public void RefreshButtons()
    {
        if (saveButtons != null)
        {
            for (int i = 0; i < saveButtons.Length; i++)
            {
                if (saveButtons[i] != null)
                    saveButtons[i].interactable = true;
            }
        }

        if (loadButtons != null)
        {
            for (int i = 0; i < loadButtons.Length; i++)
            {
                if (loadButtons[i] != null)
                    loadButtons[i].interactable = GameManager.Instance != null && GameManager.Instance.HasSaveData(i + 1);
            }
        }
    }

    private bool CanShowSaveLoadUI()
    {
        return GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Battle;
    }

    private void RefreshVisibility()
    {
        bool shouldShow = CanShowSaveLoadUI();

        if (!shouldShow)
            CloseAllPanels();

        if (saveLoadRoot != null && saveLoadRoot.activeSelf != shouldShow)
            saveLoadRoot.SetActive(shouldShow);
    }
}
