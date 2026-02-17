namespace BasketPricer.Tests.Offers;

using BasketPricer.Offers;

public class BuyNGetMFreeTests
{
    private readonly Catalogue _catalogue = new(new Dictionary<string, decimal>
    {
        { "Baked Beans", 0.99m }
    });

    [Fact]
    public void CalculateDiscount_OneCompleteSet()
    {
        var basket = new Basket();
        basket.Add("Baked Beans", 3);

        var offer = new BuyNGetMFree("Baked Beans", 2, 1);
        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        // 1 set of 3 → 1 free → 0.99
        Assert.Equal(0.99m, result.Discount);
        Assert.Equal(3, result.ConsumedQuantities["Baked Beans"]);
    }

    [Fact]
    public void CalculateDiscount_FourItems_OneSet()
    {
        var basket = new Basket();
        basket.Add("Baked Beans", 4);

        var offer = new BuyNGetMFree("Baked Beans", 2, 1);
        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        // 4 / 3 = 1 complete set → 1 free → 0.99, consumes 3
        Assert.Equal(0.99m, result.Discount);
        Assert.Equal(3, result.ConsumedQuantities["Baked Beans"]);
    }

    [Fact]
    public void CalculateDiscount_SixItems_TwoSets()
    {
        var basket = new Basket();
        basket.Add("Baked Beans", 6);

        var offer = new BuyNGetMFree("Baked Beans", 2, 1);
        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        // 6 / 3 = 2 complete sets → 2 free → 1.98
        Assert.Equal(1.98m, result.Discount);
        Assert.Equal(6, result.ConsumedQuantities["Baked Beans"]);
    }

    [Fact]
    public void CalculateDiscount_NineItems_ThreeSets()
    {
        var basket = new Basket();
        basket.Add("Baked Beans", 9);

        var offer = new BuyNGetMFree("Baked Beans", 2, 1);
        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        // 9 / 3 = 3 complete sets → 3 free → 2.97
        Assert.Equal(2.97m, result.Discount);
        Assert.Equal(9, result.ConsumedQuantities["Baked Beans"]);
    }

    [Fact]
    public void CalculateDiscount_SingleItem_NoDiscount()
    {
        var basket = new Basket();
        basket.Add("Baked Beans", 1);

        var offer = new BuyNGetMFree("Baked Beans", 2, 1);
        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        Assert.Equal(0m, result.Discount);
    }

    [Fact]
    public void CalculateDiscount_TwoItems_NoDiscount()
    {
        var basket = new Basket();
        basket.Add("Baked Beans", 2);

        var offer = new BuyNGetMFree("Baked Beans", 2, 1);
        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        Assert.Equal(0m, result.Discount);
    }

    [Fact]
    public void CalculateDiscount_ProductNotInBasket_ReturnsZero()
    {
        var basket = new Basket();

        var offer = new BuyNGetMFree("Baked Beans", 2, 1);
        var result = offer.CalculateDiscount(basket.Items, _catalogue);

        Assert.Equal(0m, result.Discount);
    }

    [Fact]
    public void CalculateDiscount_ProductNotInCatalogue_ReturnsZero()
    {
        var catalogue = new Catalogue(new Dictionary<string, decimal>());
        var basket = new Basket();
        basket.Add("Baked Beans", 3);

        var offer = new BuyNGetMFree("Baked Beans", 2, 1);
        var result = offer.CalculateDiscount(basket.Items, catalogue);

        Assert.Equal(0m, result.Discount);
    }

    [Fact]
    public void Constructor_ThrowsForInvalidQuantities()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BuyNGetMFree("Beans", 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BuyNGetMFree("Beans", 2, 0));
    }

    [Fact]
    public void Description_IsHumanReadable()
    {
        var offer = new BuyNGetMFree("Baked Beans", 2, 1);

        Assert.Equal("Baked Beans: buy 2 get 1 free", offer.Description);
    }
}
