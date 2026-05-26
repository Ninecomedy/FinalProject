using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleUIManager
{
    private GameObject battleUI;
    private TMP_Text turnText;
    private TMP_Text goldRewardText;
    private TMP_Text enemyNameText;

    private Scrollbar playerHPBar;
    private Scrollbar enemyHPBar;

    private Button attackButton;
    private Button defendButton;
    private Button skillButton;

    private TMP_Text enemyStatusText;
    private TMP_Text playerStatusText;

    public BattleUIManager(
        GameObject battleUI,
        TMP_Text turnText,
        TMP_Text goldRewardText,
        TMP_Text enemyNameText,
        Scrollbar playerHPBar,
        Scrollbar enemyHPBar,
        Button attackButton,
        Button defendButton,
        Button skillButton,
        TMP_Text enemyStatusText,
        TMP_Text playerStatusText)
    {
        this.battleUI = battleUI;
        this.turnText = turnText;
        this.goldRewardText = goldRewardText;
        this.enemyNameText = enemyNameText;
        this.playerHPBar = playerHPBar;
        this.enemyHPBar = enemyHPBar;
        this.attackButton = attackButton;
        this.defendButton = defendButton;
        this.skillButton = skillButton;
        this.enemyStatusText = enemyStatusText;
        this.playerStatusText = playerStatusText;
    }

    public void ShowBattleUI()
    {
        if (battleUI != null)
            battleUI.SetActive(true);
    }

    public void HideBattleUI()
    {
        if (battleUI != null)
            battleUI.SetActive(false);
    }

    public void SetEnemyInfo(string enemyName, int goldReward)
    {
        if (enemyNameText != null)
            enemyNameText.text = enemyName;

        if (goldRewardText != null)
            goldRewardText.text = "+" + goldReward + "G";
    }

    public void UpdateHP(PlayerData playerData, int enemyCurrentHP, int enemyMaxHP)
    {
        if (playerData != null && playerHPBar != null)
            playerHPBar.size = playerData.maxHP > 0 ? (float)playerData.currentHP / playerData.maxHP : 0f;

        if (enemyHPBar != null)
            enemyHPBar.size = enemyMaxHP > 0 ? (float)enemyCurrentHP / enemyMaxHP : 0f;
    }

    public void ShowPlayerTurn(bool canUseSkill)
    {
        if (turnText != null)
            turnText.text = "Player Turn";

        SetButtons(true);

        if (skillButton != null)
            skillButton.interactable = canUseSkill;
    }

    public void ShowEnemyTurn()
    {
        if (turnText != null)
            turnText.text = "Enemy Turn";

        SetButtons(false);
    }

    public void ShowDefending()
    {
        if (turnText != null)
            turnText.text = "Defending";

        SetButtons(false);
    }

    public void ShowVictory()
    {
        if (turnText != null)
            turnText.text = "Victory";

        SetButtons(false);
    }

    public void ShowDefeat()
    {
        if (turnText != null)
            turnText.text = "Defeat";

        SetButtons(false);
    }

    public void SetButtons(bool value)
    {
        if (attackButton != null)
            attackButton.interactable = value;

        if (defendButton != null)
            defendButton.interactable = value;

        if (skillButton != null)
            skillButton.interactable = value;
    }

    public void UpdateSkill(SkillData skill, bool unlocked, bool canUse, int cooldownTurns)
    {
        if (skillButton == null)
            return;

        bool showSkill = skill != null && unlocked;

        skillButton.gameObject.SetActive(showSkill);
        skillButton.interactable = showSkill && canUse;

        Image image = skillButton.GetComponent<Image>();

        if (image != null)
        {
            Color color = image.color;
            color.a = showSkill && canUse ? 1f : 0.45f;
            image.color = color;
        }
    }

    public void UpdateEnemyStatus(float debuffPercent, int turns)
    {
        if (enemyStatusText == null)
            return;

        if (debuffPercent <= 0f || turns <= 0)
        {
            enemyStatusText.text = "";
            enemyStatusText.gameObject.SetActive(false);
            return;
        }

        enemyStatusText.gameObject.SetActive(true);
        enemyStatusText.text = "ATK Down " + Mathf.RoundToInt(debuffPercent * 100f) + "% (" + turns + "T)";
    }

    public void UpdatePlayerStatus(float defenseDebuffPercent, int turns)
    {
        if (playerStatusText == null)
            return;

        if (defenseDebuffPercent <= 0f || turns <= 0)
        {
            playerStatusText.text = "";
            playerStatusText.gameObject.SetActive(false);
            return;
        }

        playerStatusText.gameObject.SetActive(true);
        playerStatusText.text = "DECAY DEF -" + Mathf.RoundToInt(defenseDebuffPercent * 100f) + "% (" + turns + "T)";
    }
}
