using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyData enemyData;
    public Animator enemyAnimator;

    private bool hasTriggered = false;

    private void Awake()
    {
        if (enemyAnimator == null)
            enemyAnimator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;

            if (GameManager.Instance != null && enemyData != null)
                GameManager.Instance.StartBattle(enemyData, this);
        }
    }

    public void DefeatEnemy()
    {
        gameObject.SetActive(false);
    }

    public void ResetTrigger()
    {
        hasTriggered = false;
    }
}
