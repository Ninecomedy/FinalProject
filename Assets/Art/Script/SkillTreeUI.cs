using UnityEngine;

public class SkillTreeUI : MonoBehaviour
{
    public GameObject skillTreePanel;
    public GameObject skillTreeButton;
    public GameObject movementUI;
    public GameObject interactUI;
    public PlayerMovement playerMovement;

    private bool isOpen;

    private void Start()
    {
        if (skillTreePanel != null)
            skillTreePanel.SetActive(false);
    }

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        bool canOpen = GameManager.Instance.CurrentState == GameState.Explore;

        if (skillTreeButton != null)
            skillTreeButton.SetActive(canOpen);

        if (!canOpen && isOpen)
            CloseSkillTree();
    }

    public void ToggleSkillTree()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.CurrentState != GameState.Explore)
            return;

        isOpen = !isOpen;

        if (skillTreePanel != null)
            skillTreePanel.SetActive(isOpen);

        if (movementUI != null)
            movementUI.SetActive(!isOpen);

        if (interactUI != null)
            interactUI.SetActive(!isOpen);

        if (playerMovement != null)
        {
            if (isOpen)
                playerMovement.StopMovement();
            else
                playerMovement.ResetToIdle();
        }
    }

    public void CloseSkillTree()
    {
        isOpen = false;

        if (skillTreePanel != null)
            skillTreePanel.SetActive(false);

        if (movementUI != null)
            movementUI.SetActive(true);

        if (interactUI != null)
            interactUI.SetActive(true);

        if (playerMovement != null)
            playerMovement.ResetToIdle();
    }
}