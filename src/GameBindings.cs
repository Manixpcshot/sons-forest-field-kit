using System.Reflection;

namespace SonsFieldKit;

// RedLoader generates these IL2CPP wrappers from the installed game at startup.
// Resolve only the members used by the panel so the release carries no game DLLs.
internal sealed class GameBindings
{
    private readonly Func<bool> isInWorld;
    private readonly Func<bool> isNetworkRunning;
    private readonly Func<int> screenWidth;
    private readonly Func<int> screenHeight;
    private readonly PropertyInfo consoleInstance;
    private readonly MethodInfo sendCommand;
    private readonly ConstructorInfo rect;
    private readonly MethodInfo box;
    private readonly MethodInfo label;
    private readonly MethodInfo button;
    private readonly MethodInfo textField;
    private readonly MethodInfo getKeyDown;
    private readonly MethodInfo getInputState;
    private readonly MethodInfo setInputState;
    private readonly Action<bool> setGhostPlayer;
    private readonly object consoleInput;
    private readonly object f5;
    private readonly object escape;

    public GameBindings()
    {
        var localPlayer = GameType("Sons", "TheForest.Utils.LocalPlayer");
        var bolt = GameType("bolt", "BoltNetwork");
        var console = GameType("Sons", "TheForest.DebugConsole");
        isInWorld = Getter<bool>(localPlayer, "IsInWorld");
        isNetworkRunning = Getter<bool>(bolt, "isRunning");
        consoleInstance = console.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)
            ?? throw new MissingMemberException(console.FullName, "Instance");
        sendCommand = RequireMethod(console, "SendCommand", typeof(string));
        var inputState = GameType("Sons.Input", "TheForest.Utils.InputState");
        var inputSystem = GameType("Sons.Input", "Sons.Input.InputSystem");
        consoleInput = Enum.Parse(inputState, "Console");
        getInputState = RequireMethod(inputSystem, "GetState", inputState);
        setInputState = RequireMethod(inputSystem, "SetState", inputState, typeof(bool));
        var actors = GameType("Sons.Ai.Vail", "Sons.Ai.Vail.VailActorManager");
        setGhostPlayer = RequireMethod(actors, "SetGhostPlayer", typeof(bool)).CreateDelegate<Action<bool>>();

        var screen = GameType("UnityEngine.CoreModule", "UnityEngine.Screen");
        screenWidth = Getter<int>(screen, "width");
        screenHeight = Getter<int>(screen, "height");
        var gui = GameType("UnityEngine.IMGUIModule", "UnityEngine.GUI");
        var rectType = GameType("UnityEngine.CoreModule", "UnityEngine.Rect");
        rect = rectType.GetConstructor(new[] { typeof(float), typeof(float), typeof(float), typeof(float) })
            ?? throw new MissingMethodException(rectType.FullName, ".ctor(float, float, float, float)");
        box = RequireMethod(gui, "Box", rectType, typeof(string));
        label = RequireMethod(gui, "Label", rectType, typeof(string));
        button = RequireMethod(gui, "Button", rectType, typeof(string));
        textField = RequireMethod(gui, "TextField", rectType, typeof(string), typeof(int));

        var keyCode = GameType("UnityEngine.CoreModule", "UnityEngine.KeyCode");
        f5 = Enum.Parse(keyCode, "F5");
        escape = Enum.Parse(keyCode, "Escape");
        getKeyDown = RequireMethod(GameType("UnityEngine.InputLegacyModule", "UnityEngine.Input"), "GetKeyDown", keyCode);
    }

    public bool IsSoloWorld => isInWorld() && !isNetworkRunning();
    public int ScreenWidth => screenWidth();
    public int ScreenHeight => screenHeight();
    public bool PressedF5() => KeyDown(f5);
    public bool PressedEscape() => KeyDown(escape);
    public bool ConsoleInputActive => getInputState.Invoke(null, new[] { consoleInput }) is true;
    public void SetConsoleInput(bool active) => setInputState.Invoke(null, new[] { consoleInput, (object)active });

    public bool TrySend(string command)
    {
        if (!IsSoloWorld)
            return false;
        if (command is "aighostplayer on" or "aighostplayer off")
        {
            setGhostPlayer(command == "aighostplayer on");
            return true;
        }
        if (consoleInstance.GetValue(null) is not { } console)
            return false;
        sendCommand.Invoke(console, new object[] { command });
        return true;
    }

    public void Box(float x, float y, float width, float height, string text) =>
        Draw(box, x, y, width, height, text);

    public void Label(float x, float y, float width, float height, string text) =>
        Draw(label, x, y, width, height, text);

    public bool Button(float x, float y, float width, float height, string text) =>
        Draw(button, x, y, width, height, text) is true;

    public string TextField(float x, float y, float width, float height, string text, int maxLength) =>
        (string?)textField.Invoke(null, new[] { CreateRect(x, y, width, height), text, (object)maxLength }) ?? text;

    private object? Draw(MethodInfo method, float x, float y, float width, float height, string text) =>
        method.Invoke(null, new[] { CreateRect(x, y, width, height), text });

    private object CreateRect(float x, float y, float width, float height) =>
        rect.Invoke(new object[] { x, y, width, height });

    private bool KeyDown(object key) => getKeyDown.Invoke(null, new[] { key }) is true;

    private static Func<T> Getter<T>(Type type, string name) =>
        (type.GetProperty(name, BindingFlags.Public | BindingFlags.Static)?.GetMethod
            ?? throw new MissingMemberException(type.FullName, name)).CreateDelegate<Func<T>>();

    private static MethodInfo RequireMethod(Type type, string name, params Type[] parameters) =>
        type.GetMethod(name, parameters) ?? throw new MissingMethodException(type.FullName, name);

    private static Type GameType(string assembly, string fullName) =>
        Assembly.Load(new AssemblyName(assembly)).GetType(fullName, throwOnError: true)!;
}
