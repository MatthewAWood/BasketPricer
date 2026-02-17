namespace BasketPricer.Tests;

using BasketPricer.Interfaces;
using BasketPricer.Offers;

public class BasketPricerTests
{
    private readonly Catalogue _catalogue = new(new Dictionary<string, decimal>
    {
        { "Baked Beans", 0.99m },
        { "Biscuits", 1.20m },
        { "Sardines", 1.89m },
        { "Shampoo (Small)", 2.00m },
        { "Shampoo (Medium)", 2.50m },
        { "Shampoo (Large)", 3.50m }
    });

    private readonly DefaultBasketPricer _pricer = new();

    [Fact]
    public void EmptyBasket_ReturnsAllZeros()
    {
        var basket = new Basket();

        var result = _pricer.CalculatePrice(basket, _catalogue, Enumerable.Empty<IOffer>());

        Assert.Equal(0m, result.SubTotal);
        Assert.Equal(0m, result.Discount);
        Assert.Equal(0m, result.Total);
    }

    [Fact]
    public void BasketWithNoOffers_TotalEqualsSubTotal()
    {
        var basket = new Basket();
        basket.Add("Baked Beans", 2);
        basket.Add("Biscuits", 1);

        var result = _pricer.CalculatePrice(basket, _catalogue, Enumerable.Empty<IOffer>());

        Assert.Equal(3.18m, result.SubTotal);
        Assert.Equal(0m, result.Discount);
        Assert.Equal(3.18m, result.Total);
    }

    [Fact]
    public void ItemNotInCatalogue_Throws()
    {
        var basket = new Basket();
        basket.Add("Unknown Item");

        Assert.ThrowsAny<Exception>(() =>
            _pricer.CalculatePrice(basket, _catalogue, Enumerable.Empty<IOffer>()));
    }

    [Fact]
    public void DiscountCannotExceedSubTotal()
    {
        var catalogue = new Catalogue(new Dictionary<string, decimal>
        {
            { "Cheap Item", 0.10m }
        });
        var basket = new Basket();
        basket.Add("Cheap Item", 1);

        // An absurd offer that would give more discount than the item costs
        var offers = new IOffer[] { new PercentageDiscount("Cheap Item", 100m) };
        var result = _pricer.CalculatePrice(basket, catalogue, offers);

        Assert.True(result.Total >= 0m);
    }

    [Fact]
    public void OfferOnProductNotInCatalogue_ReturnsZeroDiscount()
    {
        var basket = new Basket();
        basket.Add("Baked Beans", 1);

        // Offer references a product not in the catalogue
        var offers = new IOffer[] { new PercentageDiscount("Nonexistent Product", 50m) };
        var result = _pricer.CalculatePrice(basket, _catalogue, offers);

        Assert.Equal(0.99m, result.SubTotal);
        Assert.Equal(0m, result.Discount);
        Assert.Equal(0.99m, result.Total);
    }

    [Fact]
    public void MultipleOffersOnSameProduct_LeftoversGetNextOffer()
    {
        var basket = new Basket();
        basket.Add("Sardines", 4);

        var offers = new IOffer[]
        {
            new PercentageDiscount("Sardines", 25m),  // on all 4: 1.89 * 4 * 0.25 = 1.89
            new BuyNGetMFree("Sardines", 2, 1)         // 4 / 3 = 1 set → 1.89, consumes 3
        };

        var result = _pricer.CalculatePrice(basket, _catalogue, offers);

        // Both give 1.89 on full basket — tie broken by fewer consumed (BuyNGetMFree consumes 3).
        // BuyNGetMFree applies first: 1.89 discount, consumes 3, leaves 1.
        // PercentageDiscount then gets 1 sardine: 1.89 * 0.25 = 0.47
        // Total discount: 1.89 + 0.47 = 2.36
        Assert.Equal(7.56m, result.SubTotal);
        Assert.Equal(2.36m, result.Discount);
        Assert.Equal(5.20m, result.Total);
    }

    [Fact]
    public void LeftoverItems_GetSubsequentOfferDiscount()
    {
        // 4 beans with buy-2-get-1-free AND 20% off
        // BuyNGetMFree consumes 3 beans (discount = 0.99), leaves 1
        // PercentageDiscount gets the remaining 1 bean: 0.99 * 0.20 = 0.198 → 0.20
        // Total discount: 0.99 + 0.20 = 1.19
        var basket = new Basket();
        basket.Add("Baked Beans", 4);

        var offers = new IOffer[]
        {
            new BuyNGetMFree("Baked Beans", 2, 1),
            new PercentageDiscount("Baked Beans", 20m)
        };

        var result = _pricer.CalculatePrice(basket, _catalogue, offers);

        Assert.Equal(3.96m, result.SubTotal);
        Assert.Equal(1.19m, result.Discount);
        Assert.Equal(2.77m, result.Total);
    }

    // ===== Integration tests from the brief =====

    [Fact]
    public void BriefExample_Basket1_BakedBeans4_Biscuits1()
    {
        // Basket 1: Baked Beans x 4, Biscuits x 1
        // Offers: Baked Beans buy 2 get 1 free, Sardines 25% off
        var basket = new Basket();
        basket.Add("Baked Beans", 4);
        basket.Add("Biscuits", 1);

        var offers = new IOffer[]
        {
            new BuyNGetMFree("Baked Beans", 2, 1),
            new PercentageDiscount("Sardines", 25m)
        };

        var result = _pricer.CalculatePrice(basket, _catalogue, offers);

        Assert.Equal(5.16m, result.SubTotal);
        Assert.Equal(0.99m, result.Discount);
        Assert.Equal(4.17m, result.Total);
    }

    [Fact]
    public void BriefExample_Basket2_BakedBeans2_Biscuits1_Sardines2()
    {
        // Basket 2: Baked Beans x 2, Biscuits x 1, Sardines x 2
        // Offers: Baked Beans buy 2 get 1 free, Sardines 25% off
        var basket = new Basket();
        basket.Add("Baked Beans", 2);
        basket.Add("Biscuits", 1);
        basket.Add("Sardines", 2);

        var offers = new IOffer[]
        {
            new BuyNGetMFree("Baked Beans", 2, 1),
            new PercentageDiscount("Sardines", 25m)
        };

        var result = _pricer.CalculatePrice(basket, _catalogue, offers);

        Assert.Equal(6.96m, result.SubTotal);
        Assert.Equal(0.95m, result.Discount);
        Assert.Equal(6.01m, result.Total);
    }

    [Fact]
    public void BriefExample_ShampooBasket()
    {
        // Shampoo (Large) x 3, Shampoo (Medium) x 1, Shampoo (Small) x 2
        // Offer: Buy 3, cheapest free among shampoos
        var basket = new Basket();
        basket.Add("Shampoo (Large)", 3);
        basket.Add("Shampoo (Medium)", 1);
        basket.Add("Shampoo (Small)", 2);

        var offers = new IOffer[]
        {
            new GroupBuyNCheapestFree(3, 1,
                new[] { "Shampoo (Large)", "Shampoo (Medium)", "Shampoo (Small)" })
        };

        var result = _pricer.CalculatePrice(basket, _catalogue, offers);

        Assert.Equal(17.00m, result.SubTotal);
        Assert.Equal(5.50m, result.Discount);
        Assert.Equal(11.50m, result.Total);
    }
}
