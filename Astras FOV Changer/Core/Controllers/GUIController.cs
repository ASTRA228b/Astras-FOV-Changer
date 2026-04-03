using UnityEngine;
using UnityEngine.InputSystem;
using Astras_FOV_Changer.Core.Settings;
using Astras_FOV_Changer.Core.GUIHelpers;

namespace Astras_FOV_Changer.Core.Controllers;

public class GUIController : MonoBehaviour
{
    private void OnGUI()
    {
        if (!FOVSettings.SInit)
        {
            GlobalStyles.INIT();
            FOVSettings.SInit = true;
        }
        if (FOVSettings.WindowOpen)
        {
            FOVSettings.Window = GUILayout.Window(FOVSettings.WinID, FOVSettings.Window, UIM, "Astras FOV Changer", GlobalStyles.WindowStyle);
        }
    }

    private void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            FOVSettings.WindowOpen = !FOVSettings.WindowOpen;
        }
    }

    private void UIM(int id)
    {
        Settings();
        GUILayout.Space(10f);
        if (GUILayout.Button("Close", GlobalStyles.Buttonss))
        {
            FOVSettings.WindowOpen = !FOVSettings.WindowOpen;
        }
        GUI.DragWindow();
    }

    private void Settings()
    {
        GUILayout.Label("Enable FOVs");

        GUILayout.BeginHorizontal();
        FOVSettings.MainFOVEnabled = GUILayout.Toggle(FOVSettings.MainFOVEnabled, "Enable Main FOV");
        FOVSettings.PCFOVEnabled = GUILayout.Toggle(FOVSettings.PCFOVEnabled, "Enable PC FOV (New)");
        GUILayout.EndHorizontal();

        GUILayout.Label("Set FOVs");

        FOVSettings.MainFOV = GUILayout.HorizontalSlider(
            FOVSettings.MainFOV, 10f, 250f,
            GlobalStyles.SliderStyle, GlobalStyles.SliderThumbStyle
        );
        GUILayout.Label($"Main FOV: {FOVSettings.MainFOV:F1}");

        FOVSettings.PCFOV = GUILayout.HorizontalSlider(
            FOVSettings.PCFOV, 10f, 150f,
            GlobalStyles.SliderStyle, GlobalStyles.SliderThumbStyle
        );
        GUILayout.Label($"PC FOV (New): {FOVSettings.PCFOV:F1}");

        GUILayout.Label("Enable / Disable PC Camera");
        FOVSettings.ThirdPersonEnabeld = GUILayout.Toggle(
            FOVSettings.ThirdPersonEnabeld,
            "Third Person Camera Enabled"
        );
    }
}