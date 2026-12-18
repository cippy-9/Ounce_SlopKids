using System.IO;

namespace PokoHex.Core;

public sealed class SaveLayout
{
    public const int MainInventoryCount = 120;
    public static readonly SaveLayout Version70 = new(0x02000046, 0x3EF3DC, 0x3ECF92, 0x3ED7C1); // 1.0.4
    public static readonly SaveLayout Version381 = new(0x0200017D, 0x470CED, 0x46E0E5, 0x46ECEA, 1050, 0x79824, 0x405047, 0x220F04, 0x46D080, 0x467E5E, 0x426EFF, 0x4256FF, 0x3FCB4C, 0x3FEE74, 0x402ED9); // 2.0.1
    public static readonly SaveLayout Version600 = new(0x02000258, 0x47BAA5, 0x478A9A, 0x479AA2, 1050, 0x79824, 0x40F911, 0x227DEA, 0x477A35, 0x4727A7, 0x431848, 0x430048, 0x406E9E, 0x4091C6, 0x40D22B); // 3.0.0

    public uint Version { get; }
    public int DataSize { get; }
    public int HeaderSize => 0x130;
    public int PlayerNameOffset { get; }
    public int PlayerNameSize => 25;
    public int PlayerNameCount => 9;
    public int InventoryOffset { get; }
    public int InventoryCount => 130;

    public int VillagerCount { get; }
    public int VillagerHomeOffset { get; }
    public int PlayerAbilitiesOffset { get; }
    public int FunctionFlagsOffset { get; }
    public int LifeCoinsOffset { get; }
    public int PhotoHistoryOffset { get; }
    public int PhotoStyleOffset => PhotoHistoryOffset == 0 ? 0 : PhotoHistoryOffset + PhotoHistory.SIZE;
    public int PokedexOffset { get; }
    public int HabitatOffset { get; }
    public int RecipeOffset { get; }
    public int CookingOffset { get; }
    public int ObtainedItemsOffset { get; }
    public bool Has600Content => Version >= 0x02000258;
    // 3.0.0 raised the item Collection history from 4600 to 6000 entries.
    public int ObtainedItemsCount => Has600Content ? 6000 : 4600;
    private SaveLayout(uint version, int dataSize, int playerNameOffset, int inventoryOffset, int villagerCount = 0, int villagerHomeOffset = 0, int playerAbilitiesOffset = 0, int functionFlagsOffset = 0, int lifeCoinsOffset = 0, int photoHistoryOffset = 0,
        int pokedexOffset = 0, int habitatOffset = 0, int recipeOffset = 0, int cookingOffset = 0, int obtainedItemsOffset = 0)
    {
        Version = version;
        DataSize = dataSize;
        PlayerNameOffset = playerNameOffset;
        InventoryOffset = inventoryOffset;
        VillagerCount = villagerCount;
        VillagerHomeOffset = villagerHomeOffset;
        PlayerAbilitiesOffset = playerAbilitiesOffset;
        FunctionFlagsOffset = functionFlagsOffset;
        LifeCoinsOffset = lifeCoinsOffset;
        PhotoHistoryOffset = photoHistoryOffset;
        PokedexOffset = pokedexOffset;
        HabitatOffset = habitatOffset;
        RecipeOffset = recipeOffset;
        CookingOffset = cookingOffset;
        ObtainedItemsOffset = obtainedItemsOffset;
    }

    internal static SaveLayout GetLayout(uint version) => version switch
    {
        0x02000046 => Version70,
        0x0200017D => Version381,
        0x02000258 => Version600,
        _ => throw new InvalidDataException("This save version is not supported."),
    };
}
