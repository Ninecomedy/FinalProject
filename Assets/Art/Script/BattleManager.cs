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
            enemyStatusText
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
        battleUIManager.ShowDefending();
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

        yield return new WaitForSeconds(battleFeedbackManager.HitDelay);
        StartCoroutine(EnemyTurnRoutine());
    }

    private IEnumerator EnemyTurnRoutine()
    {
        battleUIManager.ShowEnemyTurn();

        yield return new WaitForSeconds(enemyThinkDelay);

        battleFeedbackManager.PlayEnemyAttack(battleSession.EnemyAnimator);
        yield return new WaitForSeconds(battleFeedbackManager.AttackDelay);

        battleFeedbackManager.PlayPlayerHit(playerAnimator);

        if (playerTransform != null)
            StartCoroutine(battleFeedbackManager.HitShake(playerTransform));

        int damage = enemyAI.ExecuteAttack(
            playerData,
            battleSession.EnemyAttack,
            turnManager.ConsumeDefend(),
            turnManager.GetEnemyAttackDebuffPercent()
        );

        playerData.currentHP = Mathf.Max(0, playerData.currentHP - damage);
        turnManager.CompleteEnemyTurn();

        battleFeedbackManager.ShowDamage(damage, playerTransform, DamageType.Player);
        battleUIManager.UpdateHP(playerData, battleSession.EnemyCurrentHP, battleSession.EnemyMaxHP);
        battleUIManager.UpdateEnemyStatus(turnManager.GetEnemyAttackDebuffPercent(), turnManager.GetEnemyAttackDebuffTurns());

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

    private IEnumerator HandleVictoryRoutine()
    {
        turnManager.EndBattle();
        battleUIManager.ShowVictory();
        battleFeedbackManager.PlayDeath(battleSession.EnemyAnimator);

        yield return new WaitForSeconds(battleFeedbackManager.DeathDelay);

        if (GameManager.Instance != null)
            GameManager.Instance.HandleBattleVictory(battleSession.GoldReward, battleSession.CurrentEnemy);

        yield return new WaitForSeconds(battleFeedbackManager.EndBattleDelay);
        EndBattle();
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
        RefreshSkillUI();
        battleSession.Clear();
    }

    private void EnsurePlayerReferences()
    {
        if (GameManager.Instance == null)
            return;

        if (playerData == null)
            playerData = GameManager.Instance.GetPlayerData();

        if (playerTransform == null)
            playerTransform = GameManager.Instance.GetPlayerTransform();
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
