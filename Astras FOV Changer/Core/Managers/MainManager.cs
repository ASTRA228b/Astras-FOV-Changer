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
        pcCam = FindAnyObjectByType<CinemachineCamera>();
    }

    private void SetFOV()
    {
        if (mainCam != null && FOVSettings.MainFOVEnabled)
        {
            mainCam.transform.localPosition = new Vector3(0, 0, FOVSettings.MainFOV * -0.01f);
        }

        if (pcCam != null && FOVSettings.PCFOVEnabled)
        {
            var lens = pcCam.Lens;
            lens.FieldOfView = FOVSettings.PCFOV;
            pcCam.Lens = lens;
        }
    }

    private void HandelThirdPerons()
    {
        if (pcCam == null) return;

        if (FOVSettings.ThirdPersonEnabeld)
        {
            pcCam.gameObject.SetActive(true);
        }
        else
        {
            pcCam.gameObject.SetActive(false);
        }
    }

    private void LateUpdate()
    {
        SetFOV();
    }
}