namespace PokoHex.Core;

// Values from Seeds onwards are stored in item_category.bin, so their order must not change.
public enum ItemFilter : byte
{
    All,
    New600,
    Seeds,
    Kits,
    Music,
    Wearables,
    Furniture,
    Decor,
    Blocks,
    Building,
    Lights,
    Nature,
    Food,
    Materials,
    Gifts,
    Recipes,
    KeyItems,
    Other,
}

public static class ItemFilters
{
    // One byte per item ID, built from the category fields of the 3.0.0 item table.
    private static readonly byte[] Categories = ResourceUtil.GetBinaryResource("item_category.bin");

    public static ItemFilter GetCategory(ushort id) =>
        id < Categories.Length && Categories[id] != 0 ? (ItemFilter)Categories[id] : ItemFilter.Other;

    public static bool Matches(ItemFilter filter, ushort id) => filter switch
    {
        ItemFilter.All => true,
        ItemFilter.New600 => ContentVersion.IsNewIn600(id),
        _ => id != 0 && GetCategory(id) == filter,
    };
}
