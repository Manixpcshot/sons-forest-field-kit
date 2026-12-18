using SonsSdk;

namespace SonsFieldKit;

public sealed class FieldKitMod : SonsMod
{
    private FieldKitMenu? menu;

    public FieldKitMod()
    {
        OnUpdateCallback = () => menu?.Update();
        OnGUICallback = () => menu?.Draw();
    }

    protected override void OnSdkInitialized() =>
        menu = new FieldKitMenu(message => Log(message), redLoader: true);

    protected override void OnGameStart() => menu?.Reset();
}
