using HarmonyLib;

namespace Astras_FOV_Changer.Stuff;

public class PatchLoader
{
    public static void Apply()
    {
        Harmony VALLL = new(Constantss.GUID);
        VALLL.PatchAll();
    }
}