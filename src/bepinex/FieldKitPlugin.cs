using BepInEx;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace SonsFieldKit;

[BepInPlugin("com.manixpcshot.sonsfieldkit", "Sons Field Kit", "0.2.0")]
[BepInProcess("SonsOfTheForest.exe")]
public sealed class FieldKitPlugin : BasePlugin
{
    public override void Load()
    {
        var host = AddComponent<MenuBehaviour>();
        host.Menu = new FieldKitMenu(message => Log.LogWarning(message), redLoader: false);
        Log.LogInfo("Sons Field Kit loaded. Press F5 in a single-player world.");
    }
}

public sealed class MenuBehaviour : MonoBehaviour
{
    internal FieldKitMenu? Menu { get; set; }

    public MenuBehaviour(IntPtr pointer) : base(pointer) { }

    private void Update() => Menu?.Update();
    private void OnGUI() => Menu?.Draw();
    private void OnDestroy() => Menu?.Reset();
}
