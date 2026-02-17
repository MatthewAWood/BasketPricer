namespace BasketPricer.Interfaces;

using BasketPricer.Models;

public interface IOffer
{
    OfferResult CalculateDiscount(IReadOnlyDictionary<string, int> remainingItems, ICatalogue catalogue);
    IEnumerable<string> AffectedProducts { get; }
    string Description { get; }
}
