namespace BasketPricer.Models;

public record OfferResult(decimal Discount, IReadOnlyDictionary<string, int> ConsumedQuantities)
{
    public static readonly OfferResult None = new(0m, new Dictionary<string, int>());
}
