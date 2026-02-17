namespace BasketPricer.Interfaces;

public interface ICatalogue
{
    decimal GetPrice(string productName);
    bool Contains(string productName);
}
