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

        GameObject shoulderCamObj = GameObject.Find("Shoulder Camera");

        if (shoulderCamObj != null)
        {
            pcOutputCam = shoulderCamObj.GetComponent<Camera>();
            pcCam = shoulderCamObj.GetComponentInChildren<CinemachineCamera>();
        }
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

        pcOutputCam.enabled = FOVSettings.ThirdPersonEnabeld;
    }

    private void LateUpdate()
    {
        HandleThirdPerson();
        SetFOV();
    }
}