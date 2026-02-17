namespace BasketPricer.Offers;

using BasketPricer.Interfaces;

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

    public decimal CalculateDiscount(IBasket basket, ICatalogue catalogue)
    {
        // Collect all eligible items as individual units sorted by price descending
        var items = new List<decimal>();

        foreach (var product in _eligibleProducts)
        {
            if (!catalogue.Contains(product))
                continue;

            if (!basket.Items.TryGetValue(product, out var quantity))
                continue;

            var price = catalogue.GetPrice(product);
            for (var i = 0; i < quantity; i++)
                items.Add(price);
        }

        // Sort by price descending so cheapest items end up at the end of each group
        items.Sort((a, b) => b.CompareTo(a));

        var discount = 0m;

        // Process in groups of _buyQuantity
        for (var i = 0; i + _buyQuantity <= items.Count; i += _buyQuantity)
        {
            // The cheapest items in the group are the last _freeQuantity items
            for (var j = 0; j < _freeQuantity; j++)
            {
                discount += items[i + _buyQuantity - 1 - j];
            }
        }

        return discount;
    }
}
