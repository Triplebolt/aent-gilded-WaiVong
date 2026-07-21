using Xunit;
using System.Collections.Generic;
using GildedRoseKata;

namespace GildedRoseTests;

// Characterization ("golden") tests: these lock in what UpdateQuality does
// TODAY, derived by tracing the existing code — not what the spec prescribes.
// Every assertion below reflects current behavior and must pass against the
// unchanged implementation. If a future refactor changes any of these, that is
// a behavior change and must go through the deliberate golden-master flow.
public class CharacterizationTests
{
    // Runs one day of updates over a single item and returns it back.
    private static Item UpdateOnce(Item item)
    {
        var items = new List<Item> { item };
        new GildedRose(items).UpdateQuality();
        return items[0];
    }

    [Fact]
    public void NormalItem_DegradesByOne_BeforeSellBy()
    {
        var item = UpdateOnce(new Item { Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7 });

        Assert.Equal(4, item.SellIn);
        Assert.Equal(6, item.Quality);
    }

    [Fact]
    public void AgedBrie_IncreasesInQuality()
    {
        var item = UpdateOnce(new Item { Name = "Aged Brie", SellIn = 2, Quality = 0 });

        Assert.Equal(1, item.SellIn);
        Assert.Equal(1, item.Quality);
    }

    [Fact]
    public void Sulfuras_NeverChanges()
    {
        var item = UpdateOnce(new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80 });

        Assert.Equal(0, item.SellIn);    // SellIn is not decremented for Sulfuras
        Assert.Equal(80, item.Quality);  // Quality never moves
    }

    [Fact]
    public void BackstagePass_MoreThanTenDaysOut_IncreasesByOne()
    {
        var item = UpdateOnce(new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 15, Quality = 20 });

        Assert.Equal(14, item.SellIn);
        Assert.Equal(21, item.Quality);
    }

    [Fact]
    public void BackstagePass_TenDaysOrLess_IncreasesByTwo()
    {
        var item = UpdateOnce(new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 10, Quality = 20 });

        Assert.Equal(9, item.SellIn);
        Assert.Equal(22, item.Quality);
    }

    [Fact]
    public void BackstagePass_FiveDaysOrLess_IncreasesByThree()
    {
        var item = UpdateOnce(new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 5, Quality = 20 });

        Assert.Equal(4, item.SellIn);
        Assert.Equal(23, item.Quality);
    }

    [Fact]
    public void BackstagePass_AfterConcert_DropsToZero()
    {
        var item = UpdateOnce(new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 0, Quality = 20 });

        Assert.Equal(-1, item.SellIn);
        Assert.Equal(0, item.Quality);
    }

    [Fact]
    public void Quality_NeverGoesNegative()
    {
        // Past sell-by, a normal item would degrade twice; the >0 guard floors it at 0
        // rather than letting it reach -1.
        var item = UpdateOnce(new Item { Name = "+5 Dexterity Vest", SellIn = 0, Quality = 1 });

        Assert.Equal(-1, item.SellIn);
        Assert.Equal(0, item.Quality);
    }

    [Fact]
    public void Quality_DoesNotExceedFifty()
    {
        // An increasing item already at the cap stays at 50 (the increment is suppressed).
        var item = UpdateOnce(new Item { Name = "Aged Brie", SellIn = 5, Quality = 50 });

        Assert.Equal(4, item.SellIn);
        Assert.Equal(50, item.Quality);
    }
}
