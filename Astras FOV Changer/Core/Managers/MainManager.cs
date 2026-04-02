using Astras_FOV_Changer.Core.Settings;
using Unity.Cinemachine;
using UnityEngine;

namespace Astras_FOV_Changer.Core.Managers;

public class MainManager : MonoBehaviour
{
    private Camera? mainCam;
    private Camera? pcOutputCam;
    private CinemachineCamera? pcCam;

    private void Start()
    {
        mainCam = Camera.main;

        pcCam = FindAnyObjectByType<CinemachineCamera>();

        pcOutputCam = FindAnyObjectByType<CinemachineBrain>()?.GetComponent<Camera>();
    }

    private void SetFOV()
    {
        if (mainCam != null && FOVSettings.MainFOVEnabled)
        {
            mainCam.fieldOfView = FOVSettings.MainFOV;
        }
        if (pcOutputCam != null && FOVSettings.PCFOVEnabled)
        {
            pcOutputCam.fieldOfView = FOVSettings.PCFOV;
        }
    }

    private void HandleThirdPerson()
    {
        if (pcOutputCam == null) return;

        pcOutputCam.gameObject.SetActive(FOVSettings.ThirdPersonEnabeld);
    }

    private void LateUpdate()
    {
        HandleThirdPerson();
        SetFOV();
    }
}