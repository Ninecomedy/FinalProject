using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillTreeNodeButton : MonoBehaviour
{
    public SkillData skillData;
    public Button button;
    public TMP_Text statusText;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        if (button != null)
            button.onClick.AddListener(OnClickSkill);

        if (GameManager.Instance != null)
            GameManager.Instance.SkillTreeChanged += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        if (button != null)
            button.onClick.RemoveListener(OnClickSkill);

        if (GameManager.Instance != null)
            GameManager.Instance.SkillTreeChanged -= Refresh;
    }

    private void OnClickSkill()
    {
        if (skillData == null || GameManager.Instance == null)
            return;

        if (GameManager.Instance.IsSkillUnlocked(skillData))
        {
            Debug.Log("Skill already unlocked");
            return;
        }

        bool unlocked = GameManager.Instance.TryUnlockSkill(skillData);

        if (!unlocked)
        {
            Debug.LogWarning("Cannot unlock skill");
            return;
        }

        GameManager.Instance.TryEquipSkill(skillData);
    }

    public void Refresh()
    {
        if (skillData == null || GameManager.Instance == null)
            return;

        bool unlocked = GameManager.Instance.IsSkillUnlocked(skillData);
        bool canUnlock = GameManager.Instance.CanUnlockSkill(skillData);

        if (statusText != null)
            statusText.text = unlocked ? "Unlocked" : canUnlock ? "Unlock" : "Locked";

        if (button != null)
            button.interactable = !unlocked && canUnlock;
    }
}
