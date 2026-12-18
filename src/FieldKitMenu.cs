namespace SonsFieldKit;

internal sealed class FieldKitMenu
{
    private static readonly string[] Switches =
        { "godmode", "energyhack", "speedyrun", "cavelight", "loghack", "stonehack", "aighostplayer" };
    private readonly Action<string> log;
    private readonly bool redLoader;
    private GameBindings? game;
    private bool bindFailed;
    private bool open;
    private int tab;
    private string itemId = "437";
    private string quantity = "1";
    private string status = "Choose an action.";

    public FieldKitMenu(Action<string> log, bool redLoader)
    {
        this.log = log;
        this.redLoader = redLoader;
    }

    public void Reset()
    {
        SetOpen(false);
        tab = 0;
        status = "Choose an action.";
    }

    public void Update()
    {
        if (bindFailed)
            return;

        try
        {
            game ??= new GameBindings();
            if (open && (!game.IsSoloWorld || game.PressedEscape()))
            {
                SetOpen(false);
                return;
            }

            if (game.PressedF5() && game.IsSoloWorld)
                SetOpen(!open);
        }
        catch (Exception error)
        {
            bindFailed = true;
            if (open)
            {
                open = false;
                try { game?.SetConsoleInput(false); }
                catch (Exception closeError) { log($"Could not close the menu: {closeError.GetBaseException().Message}"); }
            }
            log($"Sons Field Kit could not initialize: {error.GetBaseException().Message}");
        }
    }

    private void SetOpen(bool value)
    {
        if (game == null || value == open)
            return;
        if (value && game.ConsoleInputActive)
            return;
        game.SetConsoleInput(value);
        open = value;
    }

    public void Draw()
    {
        var ui = game;
        if (!open || ui == null || !ui.IsSoloWorld)
            return;

        float x = Math.Max(0, (ui.ScreenWidth - 540) / 2f);
        float y = Math.Max(0, (ui.ScreenHeight - 375) / 2f);
        ui.Box(x, y, 540, 375, "");
        ui.Label(x + 18, y + 10, 410, 26, "SONS FIELD KIT  /  SINGLE PLAYER");
        if (ui.Button(x + 437, y + 10, 85, 26, "Close"))
            SetOpen(false);
        if (!open)
            return;

        DrawTab(ui, x + 18, y + 46, 0, "Player");
        DrawTab(ui, x + 145, y + 46, 1, "Building");
        DrawTab(ui, x + 272, y + 46, 2, "World");
        DrawTab(ui, x + 399, y + 46, 3, "Items");

        switch (tab)
        {
            case 0:
                DrawPair(ui, x, y + 95, "God mode", "godmode");
                DrawPair(ui, x, y + 133, "Unlimited stamina", "energyhack");
                DrawPair(ui, x, y + 171, "Fast running", "speedyrun");
                DrawPair(ui, x, y + 209, "Cave light", "cavelight");
                DrawAction(ui, x + 18, y + 255, 162, "Restore health", "regenhealth");
                DrawAction(ui, x + 188, y + 255, 162, "Refill hunger", "setstat fullness 100");
                DrawAction(ui, x + 358, y + 255, 162, "Refill thirst", "setstat hydration 100");
                break;
            case 1:
                DrawPair(ui, x, y + 95, "Reusable logs", "loghack");
                DrawPair(ui, x, y + 133, "Reusable stones", "stonehack");
                if (redLoader)
                    DrawAction(ui, x + 18, y + 171, 230, "Finish blueprints within 25 m", "finishblueprints 25");
                break;
            case 2:
                DrawAction(ui, x + 18, y + 95, 162, "Morning", "settimeofday 8");
                DrawAction(ui, x + 188, y + 95, 162, "Noon", "settimeofday 12");
                DrawAction(ui, x + 358, y + 95, 162, "Night", "settimeofday 22");
                DrawPair(ui, x, y + 145, "Enemies ignore player", "aighostplayer");
                ui.Label(x + 18, y + 193, 230, 26, "Change season");
                DrawAction(ui, x + 18, y + 226, 120, "Spring", "season spring");
                DrawAction(ui, x + 145, y + 226, 120, "Summer", "season summer");
                DrawAction(ui, x + 272, y + 226, 120, "Autumn", "season fall");
                DrawAction(ui, x + 399, y + 226, 120, "Winter", "season winter");
                break;
            case 3:
                DrawItems(ui, x, y);
                break;
        }

        ui.Label(x + 18, y + 298, 504, 24, status);
        ui.Label(x + 18, y + 337, 330, 22, "F5 or Esc to close");
        if (ui.Button(x + 354, y + 330, 166, 30, "Turn effects off"))
            ResetEffects(ui);
    }

    private void DrawItems(GameBindings ui, float x, float y)
    {
        ui.Label(x + 18, y + 93, 120, 25, "Item ID");
        ui.Label(x + 158, y + 93, 120, 25, "Quantity (1–50)");
        itemId = ui.TextField(x + 18, y + 122, 128, 30, itemId, 6);
        quantity = ui.TextField(x + 158, y + 122, 120, 30, quantity, 2);
        if (ui.Button(x + 292, y + 122, 228, 30, "Add to inventory"))
        {
            if (ItemCommand.TryBuild(itemId, quantity, out var command))
                Send(ui, command);
            else
                status = "Enter a numeric item ID and a quantity from 1 to 50.";
        }

        ui.Label(x + 18, y + 174, 280, 24, "Pick an item ID");
        SelectItem(ui, x + 18, y + 202, "Meds", "437");
        SelectItem(ui, x + 188, y + 202, "MRE", "438");
        SelectItem(ui, x + 358, y + 202, "Batteries", "527");
        SelectItem(ui, x + 18, y + 242, "Rope", "403");
        SelectItem(ui, x + 188, y + 242, "Cloth", "415");
        SelectItem(ui, x + 358, y + 242, "Duct tape", "419");
    }

    private void SelectItem(GameBindings ui, float x, float y, string label, string id)
    {
        if (ui.Button(x, y, 162, 28, label))
            itemId = id;
    }

    private void DrawTab(GameBindings ui, float x, float y, int index, string label)
    {
        if (ui.Button(x, y, 120, 34, tab == index ? $"[ {label} ]" : label))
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
        if (ui.Button(x, y, width, 30, label))
            Send(ui, command);
    }

    private void Send(GameBindings ui, string command)
    {
        try
        {
            status = ui.TrySend(command) ? $"Sent: {command}" : "Console unavailable. Load a solo world.";
        }
        catch (Exception error)
        {
            status = $"Could not send: {command}";
            log($"{status}: {error.GetBaseException().Message}");
        }
    }

    private void ResetEffects(GameBindings ui)
    {
        int sent = 0;
        foreach (var command in Switches)
        {
            try
            {
                if (ui.TrySend($"{command} off"))
                    sent++;
            }
            catch (Exception error)
            {
                log($"Could not turn off {command}: {error.GetBaseException().Message}");
            }
        }
        status = $"Off commands sent: {sent}/{Switches.Length}.";
    }
}
