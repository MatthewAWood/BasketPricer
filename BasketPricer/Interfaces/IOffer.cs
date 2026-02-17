namespace BasketPricer.Interfaces;

public interface IOffer
{
    decimal CalculateDiscount(IBasket basket, ICatalogue catalogue);
    IEnumerable<string> AffectedProducts { get; }
    string Description { get; }
}
