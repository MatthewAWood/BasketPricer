namespace BasketPricer.Offers;

using BasketPricer.Interfaces;
using BasketPricer.Models;

public class GroupBuyNCheapestFree : IOffer
{
    private readonly int _buyQuantity;
    private readonly int _freeQuantity;
    private readonly List<string> _eligibleProducts;

    public GroupBuyNCheapestFree(int buyQuantity, int freeQuantity, IEnumerable<string> eligibleProducts)
    {
        if (buyQuantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(buyQuantity), "Buy quantity must be positive.");
        if (freeQuantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(freeQuantity), "Free quantity must be positive.");
        if (freeQuantity >= buyQuantity)
            throw new ArgumentException("Free quantity must be less than buy quantity.", nameof(freeQuantity));

        _buyQuantity = buyQuantity;
        _freeQuantity = freeQuantity;
        _eligibleProducts = eligibleProducts.ToList();
    }

    public string Description =>
        $"Buy {_buyQuantity}, get {_freeQuantity} cheapest free on: {string.Join(", ", _eligibleProducts)}";

    public IEnumerable<string> AffectedProducts => _eligibleProducts;

    public OfferResult CalculateDiscount(IReadOnlyDictionary<string, int> remainingItems, ICatalogue catalogue)
    {
        // Collect all eligible items as (product, price) tuples sorted by price descending
        var items = new List<(string Product, decimal Price)>();

        foreach (var product in _eligibleProducts)
        {
            if (!catalogue.Contains(product))
                continue;

            if (!remainingItems.TryGetValue(product, out var quantity) || quantity <= 0)
                continue;

            var price = catalogue.GetPrice(product);
            for (var i = 0; i < quantity; i++)
                items.Add((product, price));
        }

        // Sort by price descending so cheapest items end up at the end of each group
        items.Sort((a, b) => b.Price.CompareTo(a.Price));

        var discount = 0m;
        var consumed = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var totalItemsInGroups = 0;

        // Process in groups of _buyQuantity
        for (var i = 0; i + _buyQuantity <= items.Count; i += _buyQuantity)
        {
            // All items in this group are consumed
            for (var k = 0; k < _buyQuantity; k++)
            {
                var item = items[i + k];
                if (!consumed.ContainsKey(item.Product))
                    consumed[item.Product] = 0;
                consumed[item.Product]++;
            }

            // The cheapest items in the group are the last _freeQuantity items
            for (var j = 0; j < _freeQuantity; j++)
            {
                discount += items[i + _buyQuantity - 1 - j].Price;
            }

            totalItemsInGroups += _buyQuantity;
        }

        if (discount == 0m)
            return OfferResult.None;

        return new OfferResult(discount, consumed);
    }
}
