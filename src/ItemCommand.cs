using System.Globalization;

namespace SonsFieldKit;

internal static class ItemCommand
{
    public static bool TryBuild(string itemId, string quantity, out string command)
    {
        command = "";
        if (!int.TryParse(itemId, NumberStyles.None, CultureInfo.InvariantCulture, out int id) ||
            id is < 1 or > 999999 ||
            !int.TryParse(quantity, NumberStyles.None, CultureInfo.InvariantCulture, out int count) ||
            count is < 1 or > 50)
            return false;

        command = Build(id, count);
        return true;
    }

    public static string Build(int id, int quantity) => FormattableString.Invariant($"additem {id} {quantity}");
}
