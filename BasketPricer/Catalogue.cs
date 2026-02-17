namespace BasketPricer;

using BasketPricer.Interfaces;

public class Catalogue : ICatalogue
{
    private readonly Dictionary<string, decimal> _prices;

    public Catalogue(Dictionary<string, decimal> prices)
    {
        _prices = new Dictionary<string, decimal>(prices, StringComparer.OrdinalIgnoreCase);
    }

    public decimal GetPrice(string productName)
    {
        if (!_prices.TryGetValue(productName, out var price))
            throw new KeyNotFoundException($"Product '{productName}' not found in catalogue.");

        return price;
    }

    public bool Contains(string productName) => _prices.ContainsKey(productName);
}
