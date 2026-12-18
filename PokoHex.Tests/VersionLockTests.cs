using System;
using System.Linq;
using PokoHex.Core;
using Xunit;

namespace PokoHex.Tests;

public static class VersionLockTests
{
    private const ushort OldItem = 404;
    private const ushort NewItem = 570;

    [Fact]
    public static void ListsNameOnlyNewEntries()
    {
        var strings = GameInfo.GetStrings("en");
        Assert.Equal(334, strings.ItemDataSource.Count(z => ContentVersion.IsNewIn600(z.Value)));
        foreach (var (type, count) in new[] { (CatalogueType.Pokedex, 23), (CatalogueType.Habitats, 20), (CatalogueType.Crafting, 74), (CatalogueType.Cooking, 1) })
            Assert.Equal(count, CatalogueInfo.GetEntries(type).Count(z => ContentVersion.IsNewIn600(type, z.Value)));
        Assert.False(ContentVersion.IsNewIn600(OldItem));
        Assert.True(ContentVersion.IsNewIn600(NewItem));
    }

    [Fact]
    public static void OlderSaveRefusesNewItem()
    {
        var raw = new byte[Item.SIZE];
        var item = new Item(raw, allow600: false);
        item.Set(OldItem, 3);
        var before = (byte[])raw.Clone();
        Assert.Throws<ArgumentException>(() => item.Set(NewItem, 1));
        Assert.Throws<ArgumentException>(() => item.RawValue = NewItem);
        Assert.Throws<ArgumentException>(() => item.ItemId = NewItem);
        Assert.Equal(before, raw);

        var current = new Item(new byte[Item.SIZE]);
        current.Set(NewItem, 1);
        Assert.Equal(NewItem, current.ItemId);
    }

    [Fact]
    public static void ItemAlreadyInSlotStaysEditable()
    {
        var raw = new byte[Item.SIZE];
        new Item(raw).Set(NewItem, 1);
        var item = new Item(raw, allow600: false);
        item.Set(NewItem, 9);
        Assert.Equal((NewItem, 9), (item.ItemId, item.Count));
        item.Set(0, 0);
        Assert.True(item.IsEmpty);
    }

    [Theory]
    [InlineData(CatalogueType.Pokedex)]
    [InlineData(CatalogueType.Habitats)]
    [InlineData(CatalogueType.Crafting)]
    [InlineData(CatalogueType.Cooking)]
    public static void OlderCatalogueSkipsNewEntries(CatalogueType type)
    {
        var catalogue = new Catalogue(new byte[Catalogue.PokedexCount], new byte[Catalogue.HabitatCount * Catalogue.HabitatSize],
            new byte[Catalogue.RecipeCount * Catalogue.RecipeSize], new byte[Catalogue.CookingCount], allow600: false);
        var added = CatalogueInfo.GetEntries(type).Where(z => ContentVersion.IsNewIn600(type, z.Value)).Select(z => (int)z.Value).ToArray();
        Assert.NotEmpty(added);
        Assert.DoesNotContain(catalogue.GetEntries(type), z => added.Contains(z.Value));
        Assert.Throws<ArgumentException>(() => catalogue.Unlock(type, added[0]));
        catalogue.UnlockAll(type);
        Assert.All(added, id => Assert.Equal(0, catalogue.GetState(type, id)));
        Assert.All(catalogue.GetEntries(type), z => Assert.Equal(2, catalogue.GetState(type, z.Value)));
    }
}
