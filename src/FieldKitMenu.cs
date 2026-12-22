namespace SonsFieldKit;

internal sealed class FieldKitMenu
{
    private static readonly string[] Tabs = { "Quick", "Player", "Building", "World", "Items", "Kits", "Photo", "Waypoints" };
    private static readonly string[] Categories = { "All", "Survival", "Building", "Exploration", "Gear" };
    private static readonly (string Name, string Summary, (string Command, string Value, string Default)[] Effects)[] Presets =
    {
        ("Explore", "Cave light and endless stamina.", new[] { ("cavelight", "on", "off"), ("energyhack", "on", "off") }),
        ("Build", "Reusable logs and stones, plus instant book blueprints.",
            new[] { ("loghack", "on", "off"), ("stonehack", "on", "off"), ("instantbookbuild", "on", "off") }),
        ("Photo", "Hide the HUD and slow the simulation to half speed.", new[] { ("showhud", "off", "on"), ("timescale", "0.5", "1") })
    };
    private const int PageSize = 8;
    private readonly Action<string> log;
    private readonly bool redLoader;
    private readonly Dictionary<string, string> restoreCommands = new(StringComparer.Ordinal);
    private readonly GameBindings.Waypoint?[] waypoints = new GameBindings.Waypoint?[4];
    private readonly HashSet<int> favorites = new();
    private GameBindings? game;
    private bool bindFailed;
    private bool wasInWorld;
    private bool open;
    private int tab;
    private int category;
    private bool favoritesOnly;
    private int page;
    private string search = "";
    private FieldCatalog.Item[] matches = FieldCatalog.Items;
    private string itemId = "437";
    private string quantity = "1";
    private string hour = "12";
    private string radius = "25";
    private string status = "Choose an action.";

    public FieldKitMenu(Action<string> log, bool redLoader)
    {
        this.log = log;
        this.redLoader = redLoader;
    }

    public void Reset()
    {
        SetOpen(false);
        Array.Clear(waypoints);
        restoreCommands.Clear();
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
            var inWorld = game.IsSoloWorld;
            if (wasInWorld && !inWorld)
                Reset();
            wasInWorld = inWorld;

            if (!inWorld)
                return;
            if (game.PressedF6())
                ResetEffects(game);
            else if (open && game.PressedEscape())
                SetOpen(false);
            else if (game.PressedF5())
                SetOpen(!open);
        }
        catch (Exception error)
        {
            bindFailed = true;
            ReleaseMenuInput();
            log($"Sons Field Kit input stopped: {error.GetBaseException().Message}");
        }
    }

    private void SetOpen(bool value)
    {
        if (game == null || value == open || (value && game.ConsoleInputActive))
            return;
        game.SetConsoleInput(value);
        open = value;
    }

    public void Draw()
    {
        var ui = game;
        if (!open || ui == null)
            return;

        try
        {
            if (ui.IsSoloWorld)
                DrawPanel(ui);
        }
        catch (Exception error)
        {
            ReleaseMenuInput();
            status = "Menu closed after a display error. Press F5 to retry.";
            log($"Sons Field Kit display error: {error.GetBaseException().Message}");
        }
    }

    private void ReleaseMenuInput()
    {
        if (!open)
            return;
        open = false;
        try { game?.SetConsoleInput(false); }
        catch (Exception error) { log($"Could not release menu input: {error.GetBaseException().Message}"); }
    }

    private void DrawPanel(GameBindings ui)
    {
        float x = Math.Max(0, (ui.ScreenWidth - 630) / 2f);
        float y = Math.Max(0, (ui.ScreenHeight - 475) / 2f);
        ui.Box(x, y, 630, 475, "");
        ui.Label(x + 18, y + 10, 410, 26, "SONS FIELD KIT  /  SINGLE PLAYER");
        if (ui.Button(x + 518, y + 10, 94, 26, "Close"))
        {
            SetOpen(false);
            return;
        }

        for (int i = 0; i < Tabs.Length; i++)
        {
            if (ui.Button(x + 18 + 75 * i, y + 46, 72, 34, tab == i ? $"[{Tabs[i]}]" : Tabs[i]))
                tab = i;
        }

        x += 18;
        switch (tab)
        {
            case 0: DrawQuick(ui, x, y); break;
            case 1: DrawPlayer(ui, x, y); break;
            case 2: DrawBuilding(ui, x, y); break;
            case 3: DrawWorld(ui, x, y); break;
            case 4: DrawItems(ui, x, y); break;
            case 5: DrawKits(ui, x, y); break;
            case 6: DrawPhoto(ui, x, y); break;
            case 7: DrawWaypoints(ui, x, y); break;
        }

        ui.Label(x, y + 403, 590, 23, status);
        ui.Label(x, y + 438, 397, 22, "F5 / Esc: close    F6: reset menu effects");
        if (ui.Button(x + 401, y + 431, 193, 30, "Turn effects off"))
            ResetEffects(ui);
    }

    private void DrawQuick(GameBindings ui, float x, float y)
    {
        for (int i = 0; i < Presets.Length; i++)
        {
            var preset = Presets[i];
            float yy = y + 101 + i * 60;
            ui.Label(x, yy, 440, 30, preset.Summary);
            if (!ui.Button(x + 448, yy, 145, 30, preset.Name))
                continue;

            int sent = 0;
            foreach (var effect in preset.Effects)
            {
                if (SetEffect(ui, effect.Command, effect.Value, effect.Default))
                    sent++;
            }
            status = $"{preset.Name}: {sent}/{preset.Effects.Length} commands sent.";
        }
        ui.Label(x, y + 301, 586, 28, $"Active menu effects: {restoreCommands.Count}");
        ui.Label(x, y + 330, 586, 28, "Presets add their effects. Use F6 to clear them.");
    }

    private void DrawPlayer(GameBindings ui, float x, float y)
    {
        DrawPair(ui, x, y + 95, "God mode", "godmode");
        DrawPair(ui, x, y + 132, "Unlimited stamina", "energyhack");
        DrawPair(ui, x, y + 169, "Fast running", "speedyrun");
        DrawPair(ui, x, y + 206, "Super jump", "superjump");
        DrawPair(ui, x, y + 243, "Cave light", "cavelight");
        DrawButtons(ui, x, y + 294,
            ("Restore health", "regenhealth"), ("Refill hunger", "setstat fullness 100"),
            ("Refill thirst", "setstat hydration 100"), ("Refill rest", "setstat rest 100"));
        if (ui.Button(x, y + 338, 240, 32, "Restore all survival stats"))
            SendBatch(ui, "Survival refill", new[]
            {
                "regenhealth", "setstat fullness 100", "setstat hydration 100", "setstat rest 100", "setstat stamina 100"
            });
    }

    private void DrawBuilding(GameBindings ui, float x, float y)
    {
        DrawPair(ui, x, y + 95, "Reusable logs", "loghack");
        DrawPair(ui, x, y + 132, "Reusable stones", "stonehack");
        DrawPair(ui, x, y + 169, "Instant book blueprints", "instantbookbuild");
        if (!redLoader)
            return;

        ui.Label(x, y + 229, 250, 25, "Finish blueprints within 1–100 m");
        radius = ui.TextField(x, y + 259, 94, 30, radius, 3);
        if (ui.Button(x + 104, y + 259, 194, 30, "Finish nearby"))
            SendNumber(ui, radius, 1, 100, "finishblueprints", "Enter a radius from 1 to 100 m.");
    }

    private void DrawWorld(GameBindings ui, float x, float y)
    {
        DrawButtons(ui, x, y + 95,
            ("Sunrise", "settimeofday 6"), ("Noon", "settimeofday 12"),
            ("Sunset", "settimeofday 18"), ("Night", "settimeofday 22"));
        ui.Label(x, y + 133, 139, 29, "Custom hour (0–23)");
        hour = ui.TextField(x + 142, y + 133, 63, 30, hour, 2);
        if (ui.Button(x + 214, y + 133, 108, 30, "Set hour"))
            SendNumber(ui, hour, 0, 23, "settimeofday", "Enter an hour from 0 to 23.");
        DrawPair(ui, x, y + 177, "Freeze clock", "locktimeofday");
        DrawPair(ui, x, y + 214, "Enemies ignore player", "aighostplayer");

        ui.Label(x, y + 254, 200, 24, "Day and night speed");
        DrawSpeed(ui, x, y + 278, "setgametimespeed", ("Normal", "1"), ("2×", "2"), ("5×", "5"));
        DrawButtons(ui, x, y + 329,
            ("Spring", "season spring"), ("Summer", "season summer"),
            ("Autumn", "season fall"), ("Winter", "season winter"));
    }

    private void DrawItems(GameBindings ui, float x, float y)
    {
        var value = ui.TextField(x + 88, y + 96, 235, 29, search, 35);
        ui.Label(x, y + 96, 87, 28, "Name or ID");
        if (value != search)
        {
            search = value;
            RefreshItems();
        }
        if (ui.Button(x + 330, y + 96, 117, 29, favoritesOnly ? "[Favorites]" : "Favorites"))
        {
            favoritesOnly = !favoritesOnly;
            RefreshItems();
        }

        for (int i = 0; i < Categories.Length; i++)
        {
            if (ui.Button(x + 120 * i, y + 136, 114, 28, category == i ? $"[{Categories[i]}]" : Categories[i]))
            {
                category = i;
                RefreshItems();
            }
        }

        int start = page * PageSize;
        for (int i = 0; i < PageSize && start + i < matches.Length; i++)
        {
            var item = matches[start + i];
            float cellX = x + (i % 2) * 301;
            float cellY = y + 178 + (i / 2) * 34;
            if (ui.Button(cellX, cellY, 246, 29, $"{item.Name}  #{item.Id}"))
                itemId = item.Id.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (ui.Button(cellX + 250, cellY, 41, 29, favorites.Contains(item.Id) ? "★" : "☆"))
            {
                if (!favorites.Add(item.Id))
                    favorites.Remove(item.Id);
                if (favoritesOnly)
                {
                    RefreshItems();
                    break;
                }
            }
        }

        if (matches.Length == 0)
            ui.Label(x, y + 179, 290, 28, "No items match.");
        int pageCount = Math.Max(1, (matches.Length + PageSize - 1) / PageSize);
        ui.Label(x, y + 320, 220, 25, $"{matches.Length} matches  •  {page + 1}/{pageCount}");
        if (page > 0 && ui.Button(x + 366, y + 318, 105, 28, "Previous"))
            page--;
        if (page + 1 < pageCount && ui.Button(x + 485, y + 318, 107, 28, "Next"))
            page++;

        ui.Label(x, y + 360, 51, 30, "Item ID");
        itemId = ui.TextField(x + 51, y + 358, 106, 30, itemId, 6);
        ui.Label(x + 175, y + 360, 125, 30, "Quantity (1–50)");
        quantity = ui.TextField(x + 294, y + 358, 65, 30, quantity, 2);
        if (ui.Button(x + 367, y + 358, 225, 30, "Add to inventory"))
        {
            if (ItemCommand.TryBuild(itemId, quantity, out var command))
                Send(ui, command);
            else
                status = "Enter a numeric item ID and a quantity from 1 to 50.";
        }
    }

    private void RefreshItems()
    {
        page = 0;
        matches = FieldCatalog.FindItems(search, Categories[category]);
        if (favoritesOnly)
            matches = matches.Where(item => favorites.Contains(item.Id)).ToArray();
    }

    private void DrawKits(GameBindings ui, float x, float y)
    {
        for (int i = 0; i < FieldCatalog.Kits.Length; i++)
        {
            var kit = FieldCatalog.Kits[i];
            var rowY = y + 96 + 43 * i;
            ui.Label(x, rowY, 121, 30, kit.Name);
            ui.Label(x + 124, rowY, 344, 30, kit.Contents);
            if (ui.Button(x + 476, rowY, 116, 30, $"Add {kit.Name}"))
                SendBatch(ui, kit.Name, kit.Items.Select(item => ItemCommand.Build(item.Id, item.Quantity)));
        }
        ui.Label(x, y + 368, 530, 24, "Kit amounts are added to the inventory. Game capacity limits apply.");
    }

    private void DrawPhoto(GameBindings ui, float x, float y)
    {
        DrawPair(ui, x, y + 95, "Free camera", "freecamera");
        DrawPair(ui, x, y + 132, "Show game HUD", "showhud", defaultOn: true);
        DrawPair(ui, x, y + 169, "Cave light", "cavelight");
        ui.Label(x, y + 228, 210, 26, "Simulation speed");
        DrawSpeed(ui, x, y + 258, "timescale", ("Quarter", "0.25"), ("Half", "0.5"), ("Normal", "1"), ("Double", "2"));
    }

    private void DrawWaypoints(GameBindings ui, float x, float y)
    {
        ui.Label(x, y + 97, 590, 25, "Four outdoor return points for the current single-player world.");
        for (int i = 0; i < waypoints.Length; i++)
        {
            var saved = waypoints[i];
            float rowY = y + 139 + i * 44;
            ui.Label(x, rowY, 190, 30, $"Slot {i + 1}: {(saved == null ? "empty" : "saved")}");
            if (ui.Button(x + 198, rowY, 132, 30, saved == null ? "Mark here" : "Replace mark"))
                SetWaypoint(ui, i);
            if (saved != null && ui.Button(x + 338, rowY, 128, 30, "Return"))
                ReturnToWaypoint(ui, i, saved);
            if (saved != null && ui.Button(x + 474, rowY, 118, 30, "Clear"))
            {
                waypoints[i] = null;
                status = $"Cleared waypoint {i + 1}.";
            }
        }
        ui.Label(x, y + 329, 590, 26, "Each mark is cleared when you leave the world.");
    }

    private void SetWaypoint(GameBindings ui, int index)
    {
        try
        {
            waypoints[index] = ui.CaptureWaypoint();
            status = $"Saved waypoint {index + 1}.";
        }
        catch (Exception error)
        {
            status = error.GetBaseException().Message;
        }
    }

    private void ReturnToWaypoint(GameBindings ui, int index, GameBindings.Waypoint waypoint)
    {
        try
        {
            ui.ReturnToWaypoint(waypoint);
            status = $"Returned to waypoint {index + 1}.";
            SetOpen(false);
        }
        catch (Exception error)
        {
            status = error.GetBaseException().Message;
        }
    }

    private void DrawButtons(GameBindings ui, float x, float y, params (string Label, string Command)[] actions)
    {
        for (int i = 0; i < actions.Length; i++)
        {
            if (ui.Button(x + i * 150, y, 142, 30, actions[i].Label))
                Send(ui, actions[i].Command);
        }
    }

    private void DrawPair(GameBindings ui, float x, float y, string label, string command, bool defaultOn = false)
    {
        ui.Label(x, y, 295, 30, label);
        if (ui.Button(x + 340, y, 120, 30, "On"))
            SetEffect(ui, command, "on", defaultOn ? "on" : "off");
        if (ui.Button(x + 472, y, 120, 30, "Off"))
            SetEffect(ui, command, "off", defaultOn ? "on" : "off");
    }

    private void DrawSpeed(GameBindings ui, float x, float y, string command, params (string Label, string Speed)[] choices)
    {
        for (int i = 0; i < choices.Length; i++)
        {
            if (ui.Button(x + i * 150, y, 142, 30, choices[i].Label))
                SetEffect(ui, command, choices[i].Speed, "1");
        }
    }

    private bool SetEffect(GameBindings ui, string command, string value, string restValue)
    {
        if (!Send(ui, $"{command} {value}"))
            return false;

        if (value == restValue)
            restoreCommands.Remove(command);
        else
            restoreCommands[command] = $"{command} {restValue}";
        return true;
    }

    private void SendNumber(GameBindings ui, string value, int min, int max, string command, string error)
    {
        if (int.TryParse(value, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int number) &&
            number >= min && number <= max)
            Send(ui, FormattableString.Invariant($"{command} {number}"));
        else
            status = error;
    }

    private bool Send(GameBindings ui, string command)
    {
        try
        {
            bool sent = ui.TrySend(command);
            status = sent ? $"Sent: {command}" : "Console unavailable. Load a solo world.";
            return sent;
        }
        catch (Exception error)
        {
            status = $"Could not send: {command}";
            log($"{status}: {error.GetBaseException().Message}");
            return false;
        }
    }

    private void SendBatch(GameBindings ui, string label, IEnumerable<string> commands)
    {
        int sent = 0;
        int total = 0;
        foreach (var command in commands)
        {
            total++;
            if (Send(ui, command))
                sent++;
        }
        status = $"{label}: {sent}/{total} commands sent.";
    }

    private void ResetEffects(GameBindings ui)
    {
        int total = restoreCommands.Count;
        foreach (var (key, command) in restoreCommands.ToArray())
        {
            if (Send(ui, command))
                restoreCommands.Remove(key);
        }
        status = total == 0 ? "No active effects from the menu." : $"Reset commands sent: {total - restoreCommands.Count}/{total}.";
    }
}
