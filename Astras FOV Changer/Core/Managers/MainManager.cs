using Astras_FOV_Changer.Core.Settings;
using Unity.Cinemachine;
using UnityEngine;

namespace Astras_FOV_Changer.Core.Managers;

public class MainManager : MonoBehaviour
{
    private Camera? mainCam;
    private CinemachineCamera? pcCam;

    private void Start()
    {
        mainCam = Camera.main;
        pcCam = FindFirstObjectByType<CinemachineCamera>();
    }

    private void SetFOV()
    {
        if (mainCam != null && FOVSettings.MainFOVEnabled)
        {
            mainCam.fieldOfView = FOVSettings.MainFOV;
        }

        if (pcCam != null && FOVSettings.PCFOVEnabled)
        {
            pcCam.Lens.FieldOfView = FOVSettings.PCFOV;
        }
    }

    private void LateUpdate()
    {
        SetFOV();
    }
}