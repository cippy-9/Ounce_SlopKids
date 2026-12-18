using System;
using System.IO;
using System.Linq;
using PokoHex.Core;
using Xunit;

namespace PokoHex.Tests;

public static class RealSaveTests
{
    [Fact]
    public static void EditAndReopen()
    {
        var path = Environment.GetEnvironmentVariable("POKOHEX_SAVE_PATH");
        Assert.SkipUnless(Directory.Exists(path), "Set POKOHEX_SAVE_PATH to a save folder.");
        var save = SaveFolder.Read(path!);
        var common = save.Common;
        var before = (byte[])common.Data.Clone();
        var log = TestContext.Current.TestOutputHelper!;
        log.WriteLine($"version {common.Layout.Version:X8} name {common.PlayerName} coins {common.LifeCoins}");
        log.WriteLine($"items {common.Inventory.Count(z => !z.IsEmpty)} villagers {common.Villagers.Count(z => !z.IsEmpty)}");
        log.WriteLine($"skills {common.Abilities!.Skills.Count(z => z.Learned)} dive {common.Abilities.DiveUnlocked}");

        // Stored items and villager homes must make sense at the located offsets.
        var names = GameInfo.Strings.itemlist;
        Assert.All(common.Inventory.Where(z => !z.IsEmpty), z => Assert.True(z.ItemId < names.Length && z.Count > 0));

        common.PlayerName = "Ujian";
        common.LifeCoins = 123456;
        var slot = Array.FindIndex(common.Inventory, z => z.IsEmpty);
        common.Inventory[slot].Set(105, 7);
        // The last named item sits past the 2.0.1 Collection history, so this covers the longer 3.0.0 one.
        var newest = GameInfo.Strings.ItemDataSource.Max(z => z.Value);
        var other = Array.FindIndex(common.Inventory, slot + 1, z => z.IsEmpty);
        if (common.Layout.ObtainedItemsCount > newest)
        {
            common.Inventory[other].Set((ushort)newest, 1);
            Assert.NotEqual(0, common.Data[common.Layout.ObtainedItemsOffset + newest]);
        }
        var catalogue = common.Catalogue!;
        var added = Enum.GetValues<CatalogueType>()
            .SelectMany(type => CatalogueInfo.GetEntries(type).Where(z => ContentVersion.IsNewIn600(type, z.Value)).Select(z => (type, id: (int)z.Value)))
            .ToArray();
        var states = added.Select(z => catalogue.GetState(z.type, z.id)).ToArray();
        foreach (var type in Enum.GetValues<CatalogueType>())
            catalogue.UnlockAll(type);
        if (!common.Layout.Has600Content)
        {
            // An older save must not gain anything that 3.0.0 introduced.
            Assert.Equal(states, added.Select(z => catalogue.GetState(z.type, z.id)).ToArray());
            var free = Array.FindIndex(common.Inventory, slot + 1, z => z.IsEmpty);
            Assert.Throws<ArgumentException>(() => common.Inventory[free].Set(570, 1));
            Assert.True(common.Inventory[free].IsEmpty);
            log.WriteLine($"older save: {added.Length} newer catalogue entries left untouched, newer item refused");
        }

        foreach (var area in save.StageIds)
        {
            var stage = save.GetStage(area);
            log.WriteLine($"stage {area}: parts {stage.Parts.Length} chunks {stage.Chunks.Length} " +
                $"rooms {string.Join(", ", stage.Interiors.Select(z => z.Name))}");
            Assert.NotEmpty(stage.Parts);
            var moved = false;
            foreach (var part in stage.Parts.Where(z => stage.CanEdit(z)))
            {
                var direction = (part.Direction + 1) % 4;
                if (stage.GetEditError(part, part.Variation, part.X, part.Y, part.Z, direction) != null)
                    continue;
                stage.SetPart(part, part.Variation, part.X, part.Y, part.Z, direction);
                moved = true;
                break;
            }
            log.WriteLine($"stage {area}: rotated an object {moved}");
        }

        var photos = save.GetPhotoOps();
        var taken = photos.Screenshots.Entries.Count(z => !z.IsEmpty);
        var images = photos.Screenshots.Entries.Count(z => !photos.Screenshots.GetImage(z).IsEmpty);
        log.WriteLine($"photos {taken} images {images}");
        Assert.Equal(taken, images);
        var op = Enumerable.Range(1, 127).FirstOrDefault(photos.CanReset);
        if (op != 0)
        {
            photos.Reset(op);
            log.WriteLine($"reset photo op {op}");
        }

        var reopened = SaveFolder.ReadFiles(save.ExportFiles());
        Assert.Equal("Ujian", reopened.Common.PlayerName);
        Assert.Equal(123456, reopened.Common.LifeCoins);
        Assert.Equal((105, 7), (reopened.Common.Inventory[slot].ItemId, reopened.Common.Inventory[slot].Count));
        Assert.True(common.Data.AsSpan().SequenceEqual(reopened.Common.Data));
        log.WriteLine($"common bytes changed {before.Zip(common.Data).Count(z => z.First != z.Second)}");
        foreach (var area in save.StageIds)
            Assert.True(save.GetStage(area).Data.Span.SequenceEqual(reopened.GetStage(area).Data.Span));
    }
}
