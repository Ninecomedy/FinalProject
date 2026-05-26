using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject battleUI;
    public TMP_Text turnText;
    public TMP_Text goldRewardText;
    public TMP_Text enemyNameText;

    public Scrollbar playerHPBar;
    public Scrollbar enemyHPBar;

    public Button attackButton;
    public Button defendButton;
    public Button skillButton;
    public TMP_Text enemyStatusText;
    public TMP_Text playerStatusText;

    [Header("Hide During Battle")]
    public GameObject movementUI;
    public GameObject interactUI;

    [Header("Damage Popup")]
    public GameObject damageTextPrefab;
    public Transform canvasTransform;

    [Header("Battle Positions")]
    public Transform playerBattlePoint;
    public Transform enemyBattlePoint;
    public Transform battleFocus;

    [Header("References")]
    public Transform playerTransform;
    public PlayerMovement playerMovement;
    public CameraModeSwitcher cameraSwitcher;
    public Animator playerAnimator;

    [Header("Player Stats")]
    public PlayerData playerData;

    [Header("Timings")]
    public float enemyThinkDelay = 2f;
    public float attackAnimDelay = 0.4f;
    public float hitAnimDelay = 0.35f;
    public float deathAnimDelay = 1.0f;
    public float endBattleDelay = 1.2f;

    private TurnManager turnManager;
    private DamageCalculator damageCalculator;
    private EnemyAI enemyAI;
    private BattleUIManager battleUIManager;
    private BattleFeedbackManager battleFeedbackManager;
    private BattleSceneController battleSceneController;
    private BattleSession battleSession;
    private SkillData activeSkill;

    private void Awake()
    {
        turnManager = new TurnManager();
        damageCalculator = new DamageCalculator();
        enemyAI = new EnemyAI(damageCalculator);

        battleUIManager = new BattleUIManager(
            battleUI,
            turnText,
            goldRewardText,
            enemyNameText,
            playerHPBar,
            enemyHPBar,
            attackButton,
            defendButton,
            skillButton,
            enemyStatusText,
            playerStatusText
        );

        battleFeedbackManager = new BattleFeedbackManager(
            damageTextPrefab,
            canvasTransform,
            attackAnimDelay,
            hitAnimDelay,
            deathAnimDelay,
            endBattleDelay,
            () => GameManager.Instance?.PlayAttackSfx(),
            () => GameManager.Instance?.PlayHitSfx(),
            () => GameManager.Instance?.PlayDeathSfx()
        );

        battleSceneController = new BattleSceneController(
            playerBattlePoint,
            enemyBattlePoint,
            battleFocus,
            playerMovement,
            cameraSwitcher,
            movementUI,
            interactUI
        );

        battleSession = new BattleSession();
    }

    private void Start()
    {
        battleUIManager.HideBattleUI();
        EnsurePlayerReferences();

        if (skillButton != null)
            skillButton.gameObject.SetActive(false);
    }

    public bool StartBattle(EnemyData enemyData, Enemy enemy)
    {
        if (enemyData == null || enemy == null)
            return false;

        EnsurePlayerReferences();

        if (playerData == null || playerTransform == null)
            return false;

        activeSkill = GameManager.Instance != null ? GameManager.Instance.GetEquippedSkill() : null;
        turnManager.StartBattle(GameManager.Instance != null ? GameManager.Instance.GetUnlockedSkills() : null);
        battleSession.Initialize(enemyData, enemy, playerTransform);

        battleSceneController.EnterBattle(battleSession, playerTransform, () => GameManager.Instance?.PlayBattleBgm());

        battleUIManager.SetEnemyInfo(battleSession.EnemyName, battleSession.GoldReward);
        battleUIManager.ShowBattleUI();

        if (skillButton != null)
            skillButton.gameObject.SetActive(activeSkill != null && GameManager.Instance != null && GameManager.Instance.IsSkillUnlocked(activeSkill));

        battleUIManager.UpdateHP(playerData, battleSession.EnemyCurrentHP, battleSession.EnemyMaxHP);
        RefreshSkillUI();
        battleUIManager.UpdateEnemyStatus(turnManager.GetEnemyAttackDebuffPercent(), turnManager.GetEnemyAttackDebuffTurns());
        battleUIManager.UpdatePlayerStatus(turnManager.GetPlayerDefenseDebuffPercent(), turnManager.GetPlayerDefenseDebuffTurns());
        battleUIManager.ShowPlayerTurn(CanUseActiveSkill());

        return true;
    }

    public void OnAttackButton()
    {
        if (!turnManager.CanPlayerAct())
            return;

        StartCoroutine(PlayerAttackRoutine());
    }

    public void OnDefendButton()
    {
        if (!turnManager.CanPlayerAct())
            return;

        turnManager.SetDefending();
        turnManager.CompletePlayerTurn();
        battleUIManager.ShowDefending();
        battleUIManager.UpdatePlayerStatus(turnManager.GetPlayerDefenseDebuffPercent(), turnManager.GetPlayerDefenseDebuffTurns());
        StartCoroutine(EnemyTurnRoutine());
    }

    public void OnSkillButton()
    {
        if (!turnManager.CanPlayerAct() || !CanUseActiveSkill())
            return;

        StartCoroutine(PlayerSkillRoutine(activeSkill));
    }

    private IEnumerator PlayerAttackRoutine()
    {
        turnManager.BeginEnemyTurn();
        battleUIManager.SetButtons(false);
        RefreshSkillUI();

        battleFeedbackManager.PlayPlayerAttack(playerAnimator);
        yield return new WaitForSeconds(battleFeedbackManager.AttackDelay);

        battleFeedbackManager.PlayEnemyHit(battleSession.EnemyAnimator);

        if (battleSession.CurrentEnemy != null)
            StartCoroutine(battleFeedbackManager.HitShake(battleSession.CurrentEnemy.transform));

        int damage = damageCalculator.CalculatePlayerDamage(playerData);
        battleSession.ApplyDamageToEnemy(damage);

        battleFeedbackManager.ShowDamage(
            damage,
            battleSession.CurrentEnemy != null ? battleSession.CurrentEnemy.transform : null,
            DamageType.Enemy
        );

        battleUIManager.UpdateHP(playerData, battleSession.EnemyCurrentHP, battleSession.EnemyMaxHP);

        if (battleSession.IsEnemyDefeated())
        {
            yield return StartCoroutine(HandleVictoryRoutine());
            yield break;
        }

        turnManager.CompletePlayerTurn();
        battleUIManager.UpdatePlayerStatus(turnManager.GetPlayerDefenseDebuffPercent(), turnManager.GetPlayerDefenseDebuffTurns());
        yield return new WaitForSeconds(battleFeedbackManager.HitDelay);
        StartCoroutine(EnemyTurnRoutine());
    }

    private IEnumerator PlayerSkillRoutine(SkillData skillData)
    {
        turnManager.BeginEnemyTurn();
        battleUIManager.SetButtons(false);
        RefreshSkillUI();

        battleFeedbackManager.PlayPlayerSkill(playerAnimator, skillData);
        yield return new WaitForSeconds(battleFeedbackManager.AttackDelay);

        battleFeedbackManager.PlayEnemyHit(battleSession.EnemyAnimator);

        if (battleSession.CurrentEnemy != null)
            StartCoroutine(battleFeedbackManager.HitShake(battleSession.CurrentEnemy.transform));

        int damage = damageCalculator.CalculateSkillDamage(playerData, skillData);
        battleSession.ApplyDamageToEnemy(damage);
        turnManager.UseSkill(skillData);

        battleFeedbackManager.ShowDamage(
            damage,
            battleSession.CurrentEnemy != null ? battleSession.CurrentEnemy.transform : null,
            DamageType.Enemy
        );

        if (battleSession.CurrentEnemy != null && skillData.enemyAttackDebuffPercent > 0f && skillData.enemyAttackDebuffTurns > 0)
            battleFeedbackManager.ShowStatusText(skillData.statusText, battleSession.CurrentEnemy.transform, Color.cyan);

        battleUIManager.UpdateHP(playerData, battleSession.EnemyCurrentHP, battleSession.EnemyMaxHP);
        battleUIManager.UpdateEnemyStatus(turnManager.GetEnemyAttackDebuffPercent(), turnManager.GetEnemyAttackDebuffTurns());
        RefreshSkillUI();

        if (battleSession.IsEnemyDefeated())
        {
            yield return StartCoroutine(HandleVictoryRoutine());
            yield break;
        }

        turnManager.CompletePlayerTurn();
        battleUIManager.UpdatePlayerStatus(turnManager.GetPlayerDefenseDebuffPercent(), turnManager.GetPlayerDefenseDebuffTurns());
        yield return new WaitForSeconds(battleFeedbackManager.HitDelay);
        StartCoroutine(EnemyTurnRoutine());
    }

    private IEnumerator EnemyTurnRoutine()
    {
        battleUIManager.ShowEnemyTurn();

        yield return new WaitForSeconds(enemyThinkDelay);

        if (enemyAI.ShouldUseHeal(battleSession))
        {
            yield return StartCoroutine(EnemyHealRoutine());
            yield break;
        }

        battleFeedbackManager.PlayEnemyAttack(battleSession.EnemyAnimator);
        yield return new WaitForSeconds(battleFeedbackManager.AttackDelay);

        battleFeedbackManager.PlayPlayerHit(playerAnimator);

        if (playerTransform != null)
            StartCoroutine(battleFeedbackManager.HitShake(playerTransform));

        bool appliedDecay = !turnManager.HasPlayerDefenseDebuff() && enemyAI.ShouldApplyDecay(battleSession);

        if (appliedDecay && battleSession != null && battleSession.EnemyData != null)
            turnManager.ApplyPlayerDefenseDebuff(
                battleSession.EnemyData.playerDefenseDebuffPercent,
                battleSession.EnemyData.playerDefenseDebuffTurns
            );

        EnemyAttackResult attackResult = enemyAI.ExecuteAttack(
            battleSession,
            playerData,
            turnManager.ConsumeDefend(),
            turnManager.GetEnemyAttackDebuffPercent(),
            turnManager.GetPlayerDefenseDebuffPercent(),
            appliedDecay
        );

        playerData.currentHP = Mathf.Max(0, playerData.currentHP - attackResult.Damage);
        turnManager.CompleteEnemyTurn();
        battleSession.AdvanceEnemyTurn();

        battleFeedbackManager.ShowDamage(attackResult.Damage, playerTransform, DamageType.Player);

        if (attackResult.IsCritical && playerTransform != null)
        {
            string critText = battleSession != null && battleSession.EnemyData != null && !string.IsNullOrEmpty(battleSession.EnemyData.critStatusText)
                ? battleSession.EnemyData.critStatusText
                : "CRIT!";

            battleFeedbackManager.ShowStatusText(critText, playerTransform, new Color(1f, 0.82f, 0.2f));
        }

        if (attackResult.AppliedDecay && playerTransform != null)
        {
            string decayText = battleSession != null && battleSession.EnemyData != null && !string.IsNullOrEmpty(battleSession.EnemyData.decayStatusText)
                ? battleSession.EnemyData.decayStatusText
                : "DECAY";

            battleFeedbackManager.ShowStatusText(decayText, playerTransform, new Color(0.55f, 0.95f, 0.7f));
        }

        battleUIManager.UpdateHP(playerData, battleSession.EnemyCurrentHP, battleSession.EnemyMaxHP);
        battleUIManager.UpdateEnemyStatus(turnManager.GetEnemyAttackDebuffPercent(), turnManager.GetEnemyAttackDebuffTurns());
        battleUIManager.UpdatePlayerStatus(turnManager.GetPlayerDefenseDebuffPercent(), turnManager.GetPlayerDefenseDebuffTurns());

        if (playerData.currentHP <= 0)
        {
            yield return StartCoroutine(HandleDefeatRoutine());
            yield break;
        }

        yield return new WaitForSeconds(battleFeedbackManager.HitDelay);

        turnManager.BeginPlayerTurn();
        RefreshSkillUI();
        battleUIManager.ShowPlayerTurn(CanUseActiveSkill());
    }

    private IEnumerator EnemyHealRoutine()
    {
        battleFeedbackManager.PlayEnemyAttack(battleSession.EnemyAnimator);
        yield return new WaitForSeconds(battleFeedbackManager.AttackDelay);

        int healedAmount = battleSession.ApplyEnemyHeal(enemyAI.GetHealAmount(battleSession));
        battleSession.StartEnemyHealCooldown();

        turnManager.ConsumeDefend();
        turnManager.CompleteEnemyTurn();
        battleSession.AdvanceEnemyTurn();

        if (healedAmount > 0 && battleSession.CurrentEnemy != null)
            battleFeedbackManager.ShowStatusText("+" + healedAmount + " HP", battleSession.CurrentEnemy.transform, Color.green);

        battleUIManager.UpdateHP(playerData, battleSession.EnemyCurrentHP, battleSession.EnemyMaxHP);
        battleUIManager.UpdateEnemyStatus(turnManager.GetEnemyAttackDebuffPercent(), turnManager.GetEnemyAttackDebuffTurns());
        battleUIManager.UpdatePlayerStatus(turnManager.GetPlayerDefenseDebuffPercent(), turnManager.GetPlayerDefenseDebuffTurns());

        yield return new WaitForSeconds(battleFeedbackManager.HitDelay);

        turnManager.BeginPlayerTurn();
        RefreshSkillUI();
        battleUIManager.ShowPlayerTurn(CanUseActiveSkill());
    }

    private IEnumerator HandleVictoryRoutine()
    {
        turnManager.EndBattle();
        battleUIManager.ShowVictory();
        battleFeedbackManager.PlayDeath(battleSession.EnemyAnimator);

        yield return new WaitForSeconds(battleFeedbackManager.DeathDelay);

        bool hasWonGame = false;

        if (GameManager.Instance != null)
            hasWonGame = GameManager.Instance.HandleBattleVictory(battleSession.GoldReward, battleSession.CurrentEnemy);

        yield return new WaitForSeconds(battleFeedbackManager.EndBattleDelay);
        EndBattle();

        if (hasWonGame && GameManager.Instance != null)
            GameManager.Instance.LoadVictoryScene();
    }

    private IEnumerator HandleDefeatRoutine()
    {
        turnManager.EndBattle();
        battleUIManager.ShowDefeat();
        battleFeedbackManager.PlayDeath(playerAnimator);

        yield return new WaitForSeconds(battleFeedbackManager.DeathDelay);

        Enemy currentEnemy = battleSession.CurrentEnemy;
        Transform currentPlayerTransform = playerTransform;
        PlayerMovement currentPlayerMovement = playerMovement;

        EndBattle();

        if (GameManager.Instance != null)
            GameManager.Instance.HandlePlayerRespawn(currentPlayerTransform, currentPlayerMovement, currentEnemy);
    }

    public void EndBattle()
    {
        battleUIManager.HideBattleUI();
        battleSceneController.ExitBattle(battleSession, playerTransform, () => GameManager.Instance?.PlayExploreBgm());

        activeSkill = null;

        if (skillButton != null)
            skillButton.gameObject.SetActive(false);

        battleUIManager.UpdateEnemyStatus(0f, 0);
        battleUIManager.UpdatePlayerStatus(0f, 0);
        RefreshSkillUI();
        battleSession.Clear();
    }

    private void EnsurePlayerReferences()
    {
        if (GameManager.Instance == null)
            return;

        PlayerData sharedPlayerData = GameManager.Instance.GetPlayerData();
        if (sharedPlayerData != null)
            playerData = sharedPlayerData;

        Transform sharedPlayerTransform = GameManager.Instance.GetPlayerTransform();
        if (sharedPlayerTransform != null)
            playerTransform = sharedPlayerTransform;
    }

    private bool CanUseActiveSkill()
    {
        return activeSkill != null &&
               GameManager.Instance != null &&
               GameManager.Instance.IsSkillUnlocked(activeSkill) &&
               turnManager.CanUseSkill(activeSkill);
    }

    private void RefreshSkillUI()
    {
        bool isUnlocked = activeSkill != null && GameManager.Instance != null && GameManager.Instance.IsSkillUnlocked(activeSkill);
        int cooldownTurns = activeSkill != null ? turnManager.GetSkillCooldown(activeSkill) : 0;
        battleUIManager.UpdateSkill(activeSkill, isUnlocked, CanUseActiveSkill(), cooldownTurns);
    }
}
