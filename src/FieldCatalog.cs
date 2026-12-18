namespace SonsFieldKit;

internal static class FieldCatalog
{
    internal readonly record struct Item(string Name, int Id, string Category);
    internal readonly record struct Kit(string Name, string Contents, (int Id, int Quantity)[] Items);

    public static readonly Item[] Items =
    {
        new("Meds", 437, "Survival"), new("MRE", 438, "Survival"), new("Energy drink", 439, "Survival"),
        new("Energy bar", 441, "Survival"), new("Canned food", 434, "Survival"), new("Health Mix +", 456, "Survival"),
        new("Energy Mix +", 462, "Survival"), new("Aloe vera", 451, "Survival"),
        new("Stick", 392, "Building"), new("Rock", 393, "Building"), new("Stone", 640, "Building"),
        new("Rope", 403, "Building"), new("Cloth", 415, "Building"), new("Duct tape", 419, "Building"),
        new("Wire", 418, "Building"), new("Tarp", 504, "Building"), new("Solar panel", 634, "Building"),
        new("Light bulb", 635, "Building"),
        new("Batteries", 527, "Exploration"), new("Flare", 440, "Exploration"),
        new("Flashlight", 471, "Exploration"), new("GPS locator", 529, "Exploration"),
        new("Rope gun", 522, "Exploration"), new("Zipline rope", 523, "Exploration"),
        new("Rebreather", 444, "Exploration"), new("Air tank", 469, "Exploration"),
        new("Cooking pot", 517, "Exploration"), new("Foldable glider", 626, "Exploration"),
        new("Repair tool", 422, "Gear"), new("Modern axe", 356, "Gear"), new("Pickaxe", 663, "Gear"),
        new("Winter jacket", 500, "Gear"), new("Wetsuit", 499, "Gear"), new("Bone armor", 494, "Gear"),
        new("Carbon fiber arrow", 373, "Gear"), new("Crossbow bolt", 368, "Gear"),
        new("9mm ammo", 362, "Gear"), new("Buckshot ammo", 364, "Gear")
    };

    public static readonly Kit[] Kits =
    {
        new("First aid", "3 meds, 2 Health Mix +, 3 energy drinks", new[] { (437, 3), (456, 2), (439, 3) }),
        new("Camp setup", "1 tarp, 6 sticks, 3 rope, 4 duct tape", new[] { (504, 1), (392, 6), (403, 3), (419, 4) }),
        new("Cave supplies", "1 flashlight, 4 batteries, 4 flares, 3 meds", new[] { (471, 1), (527, 4), (440, 4), (437, 3) }),
        new("Diving", "1 rebreather, 3 air tanks, 1 wetsuit", new[] { (444, 1), (469, 3), (499, 1) }),
        new("Solar lighting", "2 panels, 6 bulbs, 12 wire", new[] { (634, 2), (635, 6), (418, 12) }),
        new("Ammo", "20 rounds of 9mm, 12 buckshot, 8 bolts", new[] { (362, 20), (364, 12), (368, 8) })
    };

    public static Item[] FindItems(string query, string category)
    {
        query = query.Trim().TrimStart('#');
        return Items.Where(item =>
            (category == "All" || item.Category == category) &&
            (item.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             item.Id.ToString(System.Globalization.CultureInfo.InvariantCulture).Contains(query, StringComparison.Ordinal)))
            .ToArray();
    }
}
