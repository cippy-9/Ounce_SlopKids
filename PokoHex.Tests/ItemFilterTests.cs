using System;
using System.Linq;
using PokoHex.Core;
using Xunit;

namespace PokoHex.Tests;

public static class ItemFilterTests
{
    private static readonly ItemInfo[] Items = GameInfo.GetStrings("en").ItemDataSource.Where(z => z.Value != 0).ToArray();

    [Fact]
    public static void EveryItemBelongsToOneCategory()
    {
        var categories = Enum.GetValues<ItemFilter>().Where(z => z >= ItemFilter.Seeds).ToArray();
        Assert.All(categories, filter => Assert.Contains(Items, z => ItemFilters.Matches(filter, z.Value)));
        Assert.All(Items, z => Assert.Single(categories, filter => ItemFilters.Matches(filter, z.Value)));
        Assert.True(Items.Count(z => ItemFilters.GetCategory(z.Value) == ItemFilter.Other) < 100);
        Assert.Equal(334, Items.Count(z => ItemFilters.Matches(ItemFilter.New600, z.Value)));
    }

    [Fact]
    public static void CategoriesFollowTheGameData()
    {
        Assert.All(Items.Where(z => z.Text.StartsWith('♪')), z => Assert.Equal(ItemFilter.Music, ItemFilters.GetCategory(z.Value)));
        Assert.All(Items.Where(z => z.Text.EndsWith(" seeds")), z => Assert.Equal(ItemFilter.Seeds, ItemFilters.GetCategory(z.Value)));
        // Same name, different items: one is a material and the other is a decoration.
        Assert.Equal(ItemFilter.Materials, ItemFilters.GetCategory(570));
        Assert.Equal(ItemFilter.Decor, ItemFilters.GetCategory(4754));
        // A held item, not something to plant.
        var miracle = Items.First(z => z.Text == "Miracle Seed");
        Assert.NotEqual(ItemFilter.Seeds, ItemFilters.GetCategory(miracle.Value));
    }
}
