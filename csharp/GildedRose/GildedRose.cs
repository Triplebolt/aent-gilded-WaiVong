using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    IList<Item> Items;

    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
    }

    public void UpdateQuality()
    {
        for (var i = 0; i < Items.Count; i++)
        {
            // Sulfuras is legendary: its Quality and SellIn never change.
            if (Items[i].Name == "Sulfuras, Hand of Ragnaros")
            {
                continue;
            }

            if (Items[i].Name == "Aged Brie")
            {
                UpdateAgedBrie(Items[i]);
                continue;
            }

            if (Items[i].Name == "Backstage passes to a TAFKAL80ETC concert")
            {
                UpdateBackstagePass(Items[i]);
                continue;
            }

            UpdateNormalItem(Items[i]);
        }
    }

    // Normal items lose 1 Quality per day, and twice as fast once past sell-by,
    // floored at 0.
    private static void UpdateNormalItem(Item item)
    {
        Decrease(item);
        item.SellIn = item.SellIn - 1;
        if (item.SellIn < 0)
        {
            Decrease(item);
        }
    }

    // Aged Brie increases in Quality as it ages (and again once past its sell-by),
    // capped at 50.
    private static void UpdateAgedBrie(Item item)
    {
        Increase(item);
        item.SellIn = item.SellIn - 1;
        if (item.SellIn < 0)
        {
            Increase(item);
        }
    }

    // Backstage passes rise faster as the concert nears (+2 at 10 days or fewer,
    // +3 at 5 or fewer), then drop to 0 once the concert has passed.
    private static void UpdateBackstagePass(Item item)
    {
        Increase(item);
        if (item.SellIn < 11)
        {
            Increase(item);
        }
        if (item.SellIn < 6)
        {
            Increase(item);
        }

        item.SellIn = item.SellIn - 1;
        if (item.SellIn < 0)
        {
            item.Quality = 0;
        }
    }

    private static void Increase(Item item)
    {
        if (item.Quality < 50)
        {
            item.Quality = item.Quality + 1;
        }
    }

    private static void Decrease(Item item)
    {
        if (item.Quality > 0)
        {
            item.Quality = item.Quality - 1;
        }
    }
}