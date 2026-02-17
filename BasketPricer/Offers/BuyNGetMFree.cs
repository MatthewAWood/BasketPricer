namespace BasketPricer.Offers;

using BasketPricer.Interfaces;
using BasketPricer.Models;

public class BuyNGetMFree : IOffer
{
    private readonly string _productName;
    private readonly int _buyQuantity;
    private readonly int _freeQuantity;

    public BuyNGetMFree(string productName, int buyQuantity, int freeQuantity)
    {
        if (buyQuantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(buyQuantity), "Buy quantity must be positive.");
        if (freeQuantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(freeQuantity), "Free quantity must be positive.");

        _productName = productName;
        _buyQuantity = buyQuantity;
        _freeQuantity = freeQuantity;
    }

    public string Description => $"{_productName}: buy {_buyQuantity} get {_freeQuantity} free";

    public IEnumerable<string> AffectedProducts => new[] { _productName };

    public OfferResult CalculateDiscount(IReadOnlyDictionary<string, int> remainingItems, ICatalogue catalogue)
    {
        if (!catalogue.Contains(_productName))
            return OfferResult.None;

        if (!remainingItems.TryGetValue(_productName, out var quantity) || quantity <= 0)
            return OfferResult.None;

        var groupSize = _buyQuantity + _freeQuantity;
        var completeSets = quantity / groupSize;

        if (completeSets == 0)
            return OfferResult.None;

        var price = catalogue.GetPrice(_productName);
        var discount = completeSets * _freeQuantity * price;
        var consumed = completeSets * groupSize;

        return new OfferResult(discount, new Dictionary<string, int> { { _productName, consumed } });
    }
}
