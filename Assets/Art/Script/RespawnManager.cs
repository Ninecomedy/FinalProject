using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance;

    private Vector3 checkpointPosition;

    private void Awake()
    {
        Instance = this;
    }

    public void SetCheckpoint(Vector3 pos)
    {
        checkpointPosition = pos;
    }

    public void RespawnPlayer(Transform player)
    {
        if (checkpointPosition != Vector3.zero)
        {
            player.position = checkpointPosition;
        }
    }
}