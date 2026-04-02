using UnityEngine;

namespace Astras_FOV_Changer.Core.Settings;

public static class FOVSettings
{
    public static float MainFOV = 10f;
    public static bool MainFOVEnabled = false;

    public static float PCFOV = 10f;
    public static bool PCFOVEnabled = false;

    public static bool ThirdPersonEnabeld = true;

    public static bool WindowOpen = false;
    public static bool SInit = false;
    public static int WinID = 7746253;
    public static Rect Window = new(250, 250, 300, 300);
}