namespace BasketPricer.Interfaces;

using BasketPricer.Models;

public interface IBasketPricer
{
    PricingResult CalculatePrice(IBasket basket, ICatalogue catalogue, IEnumerable<IOffer> offers);
}
