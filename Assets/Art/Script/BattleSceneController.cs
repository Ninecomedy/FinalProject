using System;
using UnityEngine;

public class BattleSceneController
{
    private readonly Transform playerBattlePoint;
    private readonly Transform enemyBattlePoint;
    private readonly Transform battleFocus;
    private readonly PlayerMovement playerMovement;
    private readonly CameraModeSwitcher cameraSwitcher;
    private readonly GameObject movementUI;
    private readonly GameObject interactUI;

    public BattleSceneController(
        Transform playerBattlePoint,
        Transform enemyBattlePoint,
        Transform battleFocus,
        PlayerMovement playerMovement,
        CameraModeSwitcher cameraSwitcher,
        GameObject movementUI,
        GameObject interactUI)
    {
        this.playerBattlePoint = playerBattlePoint;
        this.enemyBattlePoint = enemyBattlePoint;
        this.battleFocus = battleFocus;
        this.playerMovement = playerMovement;
        this.cameraSwitcher = cameraSwitcher;
        this.movementUI = movementUI;
        this.interactUI = interactUI;
    }

    public void EnterBattle(BattleSession battleSession, Transform playerTransform, Action onEnteredBattle)
    {
        if (playerBattlePoint != null && playerTransform != null)
            playerTransform.position = playerBattlePoint.position;

        if (enemyBattlePoint != null && battleSession.CurrentEnemy != null)
            battleSession.CurrentEnemy.transform.position = enemyBattlePoint.position;

        if (battleFocus != null && playerBattlePoint != null && enemyBattlePoint != null)
            battleFocus.position = (playerBattlePoint.position + enemyBattlePoint.position) / 2f;

        if (playerMovement != null)
        {
            playerMovement.StopMovement();
            playerMovement.enabled = false;
        }

        if (cameraSwitcher != null)
            cameraSwitcher.EnterBattleMode();

        if (movementUI != null)
            movementUI.SetActive(false);

        if (interactUI != null)
            interactUI.SetActive(false);

        onEnteredBattle?.Invoke();
    }

    public void ExitBattle(BattleSession battleSession, Transform playerTransform, Action onExitedBattle)
    {
        if (playerTransform != null)
            playerTransform.position = battleSession.PlayerOriginalPosition;

        battleSession.RestoreEnemyPosition();

        if (playerMovement != null)
            playerMovement.enabled = true;

        if (cameraSwitcher != null)
            cameraSwitcher.ExitBattleMode();

        if (movementUI != null)
            movementUI.SetActive(true);

        if (interactUI != null)
            interactUI.SetActive(true);

        onExitedBattle?.Invoke();
    }
}
