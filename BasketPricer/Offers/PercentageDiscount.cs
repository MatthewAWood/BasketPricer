namespace BasketPricer.Offers;

using BasketPricer.Interfaces;
using BasketPricer.Models;

public class PercentageDiscount : IOffer
{
    private readonly string _productName;
    private readonly decimal _percentOff;

    public PercentageDiscount(string productName, decimal percentOff)
    {
        if (percentOff <= 0 || percentOff > 100)
            throw new ArgumentOutOfRangeException(nameof(percentOff), "Percent off must be between 0 (exclusive) and 100 (inclusive).");

        _productName = productName;
        _percentOff = percentOff;
    }

    public string Description => $"{_productName} {_percentOff}% off";

    public IEnumerable<string> AffectedProducts => new[] { _productName };

    public OfferResult CalculateDiscount(IReadOnlyDictionary<string, int> remainingItems, ICatalogue catalogue)
    {
        if (!catalogue.Contains(_productName))
            return OfferResult.None;

        if (!remainingItems.TryGetValue(_productName, out var quantity) || quantity <= 0)
            return OfferResult.None;

        var price = catalogue.GetPrice(_productName);
        var discount = Math.Round(price * quantity * _percentOff / 100m, 2, MidpointRounding.AwayFromZero);

        return new OfferResult(discount, new Dictionary<string, int> { { _productName, quantity } });
    }
}
