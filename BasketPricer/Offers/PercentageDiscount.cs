namespace BasketPricer.Offers;

using BasketPricer.Interfaces;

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

    public decimal CalculateDiscount(IBasket basket, ICatalogue catalogue)
    {
        if (!catalogue.Contains(_productName))
            return 0m;

        if (!basket.Items.TryGetValue(_productName, out var quantity))
            return 0m;

        var price = catalogue.GetPrice(_productName);
        return Math.Round(price * quantity * _percentOff / 100m, 2, MidpointRounding.AwayFromZero);
    }
}
