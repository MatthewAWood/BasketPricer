namespace BasketPricer.Offers;

using BasketPricer.Interfaces;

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

    public decimal CalculateDiscount(IBasket basket, ICatalogue catalogue)
    {
        if (!catalogue.Contains(_productName))
            return 0m;

        if (!basket.Items.TryGetValue(_productName, out var quantity))
            return 0m;

        var groupSize = _buyQuantity + _freeQuantity;
        var completeSets = quantity / groupSize;
        var price = catalogue.GetPrice(_productName);

        return completeSets * _freeQuantity * price;
    }
}
