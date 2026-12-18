using SonsSdk;

namespace SonsFieldKit;

public sealed class FieldKitMod : SonsMod
{
    private GameBindings? game;
    private bool open;
    private int tab;
    private string status = "Choose an action.";

    public FieldKitMod()
    {
        OnUpdateCallback = Update;
        OnGUICallback = Draw;
    }

    protected override void OnSdkInitialized()
    {
        try
        {
            game = new GameBindings();
            Log("Sons Field Kit ready. Press F5 in a single-player world.");
        }
        catch (Exception error)
        {
            Log($"Sons Field Kit could not bind to this game build: {error.GetBaseException().Message}");
        }
    }

    protected override void OnGameStart()
    {
        tab = 0;
        status = "Choose an action.";
    }

    private void Update()
    {
        if (game == null)
            return;

        if (open && (!game.IsSoloWorld || game.PressedEscape()))
        {
            SetOpen(false);
            return;
        }

        if (game.PressedF5() && game.IsSoloWorld)
            SetOpen(!open);
    }

    private void SetOpen(bool value)
    {
        SonsTools.MenuMode(value);
        open = value;
    }

    private void Draw()
    {
        var ui = game;
        if (!open || ui == null || !ui.IsSoloWorld)
            return;

        float x = Math.Max(0, (ui.ScreenWidth - 540) / 2f);
        float y = Math.Max(0, (ui.ScreenHeight - 278) / 2f);
        ui.Box(x, y, 540, 278, "");
        ui.Label(x + 18, y + 10, 410, 26, "SONS FIELD KIT  /  SINGLE PLAYER");
        if (ui.Button(x + 437, y + 10, 85, 26, "Close"))
            SetOpen(false);
        if (!open)
            return;

        DrawTab(ui, x + 18, y + 46, 0, "Player");
        DrawTab(ui, x + 188, y + 46, 1, "Building");
        DrawTab(ui, x + 358, y + 46, 2, "World");

        switch (tab)
        {
            case 0:
                DrawPair(ui, x, y + 95, "God mode", "godmode");
                DrawPair(ui, x, y + 133, "Unlimited stamina", "energyhack");
                DrawAction(ui, x + 18, y + 171, 162, "Restore health", "regenhealth");
                break;
            case 1:
                DrawPair(ui, x, y + 95, "Reusable logs", "loghack");
                DrawPair(ui, x, y + 133, "Reusable stones", "stonehack");
                DrawAction(ui, x + 18, y + 171, 230, "Finish blueprints within 25 m", "finishblueprints 25");
                break;
            case 2:
                DrawAction(ui, x + 18, y + 95, 162, "Morning", "settimeofday 8");
                DrawAction(ui, x + 188, y + 95, 162, "Noon", "settimeofday 12");
                DrawAction(ui, x + 358, y + 95, 162, "Night", "settimeofday 22");
                DrawPair(ui, x, y + 145, "Enemies ignore player", "aighostplayer");
                break;
        }

        ui.Label(x + 18, y + 214, 504, 24, status);
        ui.Label(x + 18, y + 242, 504, 22, "F5 or Esc to close");
    }

    private void DrawTab(GameBindings ui, float x, float y, int index, string label)
    {
        if (ui.Button(x, y, 162, 34, tab == index ? $"[ {label} ]" : label))
            tab = index;
    }

    private void DrawPair(GameBindings ui, float x, float y, string label, string command)
    {
        ui.Label(x + 18, y, 274, 30, label);
        DrawAction(ui, x + 320, y, 96, "On", $"{command} on");
        DrawAction(ui, x + 424, y, 96, "Off", $"{command} off");
    }

    private void DrawAction(GameBindings ui, float x, float y, float width, string label, string command)
    {
        if (!ui.Button(x, y, width, 30, label))
            return;

        try
        {
            status = ui.TrySend(command) ? $"Sent: {command}" : "Console unavailable. Load a solo world.";
        }
        catch (Exception error)
        {
            status = $"Could not send: {command}";
            Log($"{status}: {error.GetBaseException().Message}");
        }
    }
}
