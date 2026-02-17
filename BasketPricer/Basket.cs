namespace BasketPricer;

using BasketPricer.Interfaces;

public class Basket : IBasket
{
    private readonly Dictionary<string, int> _items = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyDictionary<string, int> Items => _items;

    public void Add(string productName, int quantity = 1)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");

        if (_items.ContainsKey(productName))
            _items[productName] += quantity;
        else
            _items[productName] = quantity;
    }
}
