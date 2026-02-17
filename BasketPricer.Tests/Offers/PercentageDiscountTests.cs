namespace BasketPricer.Tests.Offers;

using BasketPricer.Offers;

public class PercentageDiscountTests
{
    private readonly Catalogue _catalogue = new(new Dictionary<string, decimal>
    {
        { "Sardines", 1.89m },
        { "Baked Beans", 0.99m }
    });

    [Fact]
    public void CalculateDiscount_AppliesPercentageToMatchingItems()
    {
        var basket = new Basket();
        basket.Add("Sardines", 2);

        var offer = new PercentageDiscount("Sardines", 25m);
        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        // 1.89 * 2 * 0.25 = 0.945, rounded to 0.95
        Assert.Equal(0.95m, result.Discount);
        Assert.Equal(2, result.ConsumedQuantities["Sardines"]);
    }

    [Fact]
    public void CalculateDiscount_ReturnsZero_WhenProductNotInBasket()
    {
        var basket = new Basket();
        basket.Add("Baked Beans");

        var offer = new PercentageDiscount("Sardines", 25m);
        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        Assert.Equal(0m, result.Discount);
    }

    [Fact]
    public void CalculateDiscount_ReturnsZero_WhenProductNotInCatalogue()
    {
        var catalogue = new Catalogue(new Dictionary<string, decimal>
        {
            { "Baked Beans", 0.99m }
        });
        var basket = new Basket();
        basket.Add("Sardines");

        var offer = new PercentageDiscount("Sardines", 25m);
        var result = offer.CalculateDiscount(basket.Items, catalogue);

        Assert.Equal(0m, result.Discount);
    }

    [Fact]
    public void CalculateDiscount_SingleItem()
    {
        var basket = new Basket();
        basket.Add("Sardines", 1);

        var offer = new PercentageDiscount("Sardines", 25m);
        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        // 1.89 * 0.25 = 0.4725, rounded to 0.47
        Assert.Equal(0.47m, result.Discount);
        Assert.Equal(1, result.ConsumedQuantities["Sardines"]);
    }

    [Fact]
    public void Constructor_ThrowsForInvalidPercentage()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PercentageDiscount("Sardines", 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PercentageDiscount("Sardines", -10m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PercentageDiscount("Sardines", 101m));
    }

    [Fact]
    public void Description_IsHumanReadable()
    {
        var offer = new PercentageDiscount("Sardines", 25m);

        Assert.Equal("Sardines 25% off", offer.Description);
    }

    [Fact]
    public void AffectedProducts_ContainsProductName()
    {
        var offer = new PercentageDiscount("Sardines", 25m);

        Assert.Single(offer.AffectedProducts, "Sardines");
    }
}
