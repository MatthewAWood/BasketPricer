namespace BasketPricer.Tests.Offers;

using BasketPricer.Offers;

public class GroupBuyNCheapestFreeTests
{
    private readonly Catalogue _catalogue = new(new Dictionary<string, decimal>
    {
        { "Shampoo (Large)", 3.50m },
        { "Shampoo (Medium)", 2.50m },
        { "Shampoo (Small)", 2.00m }
    });

    [Fact]
    public void CalculateDiscount_BriefExample_SixItems()
    {
        // Shampoo (Large) x 3, Shampoo (Medium) x 1, Shampoo (Small) x 2
        var basket = new Basket();
        basket.Add("Shampoo (Large)", 3);
        basket.Add("Shampoo (Medium)", 1);
        basket.Add("Shampoo (Small)", 2);

        var offer = new GroupBuyNCheapestFree(3, 1,
            new[] { "Shampoo (Large)", "Shampoo (Medium)", "Shampoo (Small)" });

        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        // Sorted descending: 3.50, 3.50, 3.50, 2.50, 2.00, 2.00
        // Group 1: 3.50, 3.50, 3.50 → cheapest free = 3.50
        // Group 2: 2.50, 2.00, 2.00 → cheapest free = 2.00
        // Total discount = 5.50
        Assert.Equal(5.50m, result.Discount);
        Assert.Equal(3, result.ConsumedQuantities["Shampoo (Large)"]);
        Assert.Equal(1, result.ConsumedQuantities["Shampoo (Medium)"]);
        Assert.Equal(2, result.ConsumedQuantities["Shampoo (Small)"]);
    }

    [Fact]
    public void CalculateDiscount_ExactlyOneGroup()
    {
        var basket = new Basket();
        basket.Add("Shampoo (Large)", 1);
        basket.Add("Shampoo (Medium)", 1);
        basket.Add("Shampoo (Small)", 1);

        var offer = new GroupBuyNCheapestFree(3, 1,
            new[] { "Shampoo (Large)", "Shampoo (Medium)", "Shampoo (Small)" });

        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        // 3.50, 2.50, 2.00 → cheapest free = 2.00
        Assert.Equal(2.00m, result.Discount);
        Assert.Equal(1, result.ConsumedQuantities["Shampoo (Large)"]);
        Assert.Equal(1, result.ConsumedQuantities["Shampoo (Medium)"]);
        Assert.Equal(1, result.ConsumedQuantities["Shampoo (Small)"]);
    }

    [Fact]
    public void CalculateDiscount_InsufficientItems_NoDiscount()
    {
        var basket = new Basket();
        basket.Add("Shampoo (Large)", 1);
        basket.Add("Shampoo (Small)", 1);

        var offer = new GroupBuyNCheapestFree(3, 1,
            new[] { "Shampoo (Large)", "Shampoo (Medium)", "Shampoo (Small)" });

        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        Assert.Equal(0m, result.Discount);
    }

    [Fact]
    public void CalculateDiscount_NoEligibleItemsInBasket_ReturnsZero()
    {
        var basket = new Basket();

        var offer = new GroupBuyNCheapestFree(3, 1,
            new[] { "Shampoo (Large)", "Shampoo (Medium)", "Shampoo (Small)" });

        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        Assert.Equal(0m, result.Discount);
    }

    [Fact]
    public void CalculateDiscount_RemainderItemsNotDiscounted()
    {
        var basket = new Basket();
        basket.Add("Shampoo (Large)", 2);
        basket.Add("Shampoo (Medium)", 2);

        var offer = new GroupBuyNCheapestFree(3, 1,
            new[] { "Shampoo (Large)", "Shampoo (Medium)", "Shampoo (Small)" });

        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        // Sorted: 3.50, 3.50, 2.50, 2.50
        // Group 1: 3.50, 3.50, 2.50 → cheapest free = 2.50
        // Remainder: 2.50 (not enough for another group)
        Assert.Equal(2.50m, result.Discount);
        // Only 3 items consumed (2 Large + 1 Medium), 1 Medium left over
        Assert.Equal(2, result.ConsumedQuantities["Shampoo (Large)"]);
        Assert.Equal(1, result.ConsumedQuantities["Shampoo (Medium)"]);
    }

    [Fact]
    public void CalculateDiscount_ProductNotInCatalogue_Ignored()
    {
        var catalogue = new Catalogue(new Dictionary<string, decimal>
        {
            { "Shampoo (Large)", 3.50m }
        });
        var basket = new Basket();
        basket.Add("Shampoo (Large)", 3);

        var offer = new GroupBuyNCheapestFree(3, 1,
            new[] { "Shampoo (Large)", "Shampoo (Medium)", "Shampoo (Small)" });

        var result = offer.CalculateDiscount(basket.Items, catalogue);

        // 3.50, 3.50, 3.50 → cheapest free = 3.50
        Assert.Equal(3.50m, result.Discount);
        Assert.Equal(3, result.ConsumedQuantities["Shampoo (Large)"]);
    }

    [Fact]
    public void Constructor_ThrowsForInvalidArguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new GroupBuyNCheapestFree(0, 1, new[] { "A" }));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new GroupBuyNCheapestFree(3, 0, new[] { "A" }));
        Assert.Throws<ArgumentException>(() =>
            new GroupBuyNCheapestFree(3, 3, new[] { "A" }));
    }

    [Fact]
    public void AffectedProducts_ReturnsAllEligibleProducts()
    {
        var offer = new GroupBuyNCheapestFree(3, 1,
            new[] { "Shampoo (Large)", "Shampoo (Medium)", "Shampoo (Small)" });

        Assert.Equal(3, offer.AffectedProducts.Count());
        Assert.Contains("Shampoo (Large)", offer.AffectedProducts);
        Assert.Contains("Shampoo (Medium)", offer.AffectedProducts);
        Assert.Contains("Shampoo (Small)", offer.AffectedProducts);
    }
}
