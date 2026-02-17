namespace BasketPricer.Interfaces;

public interface IBasket
{
    void Add(string productName, int quantity = 1);
    IReadOnlyDictionary<string, int> Items { get; }
}
