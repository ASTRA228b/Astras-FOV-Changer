using BepInEx;
using UnityEngine;
using Astras_FOV_Changer.Stuff;
using Astras_FOV_Changer.Core.Managers;
using Astras_FOV_Changer.Core.Controllers;

namespace Astras_FOV_Changer;

[BepInPlugin(Constantss.GUID, Constantss.Name, Constantss.Version)]
public class Plugin : BaseUnityPlugin
{
    private void Start()
    {
        PatchLoader.Apply();
    }

    private void Awake()
    {
        GameObject Plugin = new(Constantss.ObjectName);
        Plugin.AddComponent<GUIController>();
        Plugin.AddComponent<MainManager>();
        DontDestroyOnLoad(Plugin);
    }
}