using UnityEngine;
using Unity.Cinemachine;

public class CameraModeSwitcher : MonoBehaviour
{
    public CinemachineCamera exploreCam;
    public CinemachineCamera battleCam;

    public void EnterBattleMode()
    {
        if (exploreCam != null) exploreCam.Priority = 0;
        if (battleCam != null) battleCam.Priority = 20;

        Debug.Log("EnterBattleMode");
    }

    public void ExitBattleMode()
    {
        if (battleCam != null) battleCam.Priority = 0;
        if (exploreCam != null) exploreCam.Priority = 20;

        Debug.Log("ExitBattleMode");
    }
}