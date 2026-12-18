using System.Collections.Generic;

namespace PokoHex.Core;

// Entries that first appeared in 3.0.0. An older game does not know these IDs, so they must not enter an older save.
public static class ContentVersion
{
    private static readonly HashSet<ushort> Items = Load("added_600_items.bin");
    private static readonly HashSet<ushort> Pokedex = Load("added_600_dex.bin");
    private static readonly HashSet<ushort> Habitats = Load("added_600_habitats.bin");
    private static readonly HashSet<ushort> Recipes = Load("added_600_recipes.bin");
    private static readonly HashSet<ushort> Cooking = Load("added_600_cooking.bin");

    public static bool IsNewIn600(ushort item) => Items.Contains(item);

    public static bool IsNewIn600(CatalogueType type, int index) => index is >= 0 and <= ushort.MaxValue && (type switch
    {
        CatalogueType.Pokedex => Pokedex,
        CatalogueType.Habitats => Habitats,
        CatalogueType.Crafting => Recipes,
        CatalogueType.Cooking => Cooking,
        _ => null,
    })?.Contains((ushort)index) == true;

    private static HashSet<ushort> Load(string name) => [.. ResourceUtil.GetBinaryResourceAsUshort(name)];
}
