using System;
using System.Collections;
using UnityEngine;

public class BattleFeedbackManager
{
    private readonly GameObject damageTextPrefab;
    private readonly Transform canvasTransform;
    private readonly Action playAttackSfx;
    private readonly Action playHitSfx;
    private readonly Action playDeathSfx;

    public float AttackDelay { get; private set; }
    public float HitDelay { get; private set; }
    public float DeathDelay { get; private set; }
    public float EndBattleDelay { get; private set; }

    public BattleFeedbackManager(
        GameObject damageTextPrefab,
        Transform canvasTransform,
        float attackDelay,
        float hitDelay,
        float deathDelay,
        float endBattleDelay,
        Action playAttackSfx,
        Action playHitSfx,
        Action playDeathSfx)
    {
        this.damageTextPrefab = damageTextPrefab;
        this.canvasTransform = canvasTransform;
        this.playAttackSfx = playAttackSfx;
        this.playHitSfx = playHitSfx;
        this.playDeathSfx = playDeathSfx;
        AttackDelay = attackDelay;
        HitDelay = hitDelay;
        DeathDelay = deathDelay;
        EndBattleDelay = endBattleDelay;
    }

    public void PlayPlayerAttack(Animator playerAnimator)
    {
        if (playerAnimator != null)
            playerAnimator.SetTrigger("Attack");

        playAttackSfx?.Invoke();
    }

    public void PlayPlayerSkill(Animator playerAnimator, SkillData skillData)
    {
        if (playerAnimator != null)
            playerAnimator.SetTrigger("Attack");

        playAttackSfx?.Invoke();
    }

    public void PlayEnemyAttack(Animator enemyAnimator)
    {
        if (enemyAnimator != null)
            enemyAnimator.SetTrigger("Attack");

        playAttackSfx?.Invoke();
    }

    public void PlayPlayerHit(Animator playerAnimator)
    {
        if (playerAnimator != null)
            playerAnimator.SetTrigger("Hit");

        playHitSfx?.Invoke();
    }

    public void PlayEnemyHit(Animator enemyAnimator)
    {
        if (enemyAnimator != null)
            enemyAnimator.SetTrigger("Hit");

        playHitSfx?.Invoke();
    }

    public void PlayDeath(Animator animator)
    {
        if (animator != null)
            animator.SetTrigger("Death");

        playDeathSfx?.Invoke();
    }

    public void ShowDamage(int damage, Transform target, DamageType type)
    {
        if (damageTextPrefab == null || canvasTransform == null || target == null || Camera.main == null)
            return;

        Vector3 worldPos = target.position + Vector3.up * 1.5f;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);

        GameObject obj = UnityEngine.Object.Instantiate(damageTextPrefab, canvasTransform, false);
        obj.transform.SetAsLastSibling();

        RectTransform rect = obj.GetComponent<RectTransform>();
        if (rect != null)
            rect.position = screenPos;

        DamagePopup popup = obj.GetComponent<DamagePopup>();
        if (popup != null)
            popup.Setup(damage, type);
    }

    public void ShowStatusText(string value, Transform target, Color color)
    {
        if (damageTextPrefab == null || canvasTransform == null || target == null || Camera.main == null)
            return;

        Vector3 worldPos = target.position + Vector3.up * 2.2f;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);

        GameObject obj = UnityEngine.Object.Instantiate(damageTextPrefab, canvasTransform, false);
        obj.transform.SetAsLastSibling();

        RectTransform rect = obj.GetComponent<RectTransform>();
        if (rect != null)
            rect.position = screenPos;

        DamagePopup popup = obj.GetComponent<DamagePopup>();
        if (popup != null)
            popup.SetupText(value, color);
    }

    public IEnumerator HitShake(Transform target)
    {
        if (target == null)
            yield break;

        Vector3 original = target.position;

        target.position = original + Vector3.right * 0.12f;
        yield return new WaitForSeconds(0.05f);

        target.position = original - Vector3.right * 0.12f;
        yield return new WaitForSeconds(0.05f);

        target.position = original;
    }
}
