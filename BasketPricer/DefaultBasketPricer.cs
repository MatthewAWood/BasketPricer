namespace BasketPricer;

using BasketPricer.Interfaces;
using BasketPricer.Models;

public class DefaultBasketPricer : IBasketPricer
{
    public PricingResult CalculatePrice(IBasket basket, ICatalogue catalogue, IEnumerable<IOffer> offers)
    {
        var subTotal = 0m;
        foreach (var (product, quantity) in basket.Items)
        {
            subTotal += catalogue.GetPrice(product) * quantity;
        }

        var discount = CalculateBestDiscounts(basket, catalogue, offers);

        // Discount cannot exceed sub-total (total never negative)
        discount = Math.Min(discount, subTotal);

        var total = subTotal - discount;

        return new PricingResult(subTotal, discount, total);
    }

    private static decimal CalculateBestDiscounts(IBasket basket, ICatalogue catalogue, IEnumerable<IOffer> offers)
    {
        var remainingItems = new Dictionary<string, int>(basket.Items, StringComparer.OrdinalIgnoreCase);
        var availableOffers = offers.ToList();
        var totalDiscount = 0m;

        while (availableOffers.Count > 0)
        {
            IOffer? bestOffer = null;
            OfferResult? bestResult = null;

            foreach (var offer in availableOffers)
            {
                var result = offer.CalculateDiscount(remainingItems, catalogue);

                if (result.Discount <= 0)
                    continue;

                // Defensive: discount > 0 but no consumed quantities
                if (result.ConsumedQuantities.Count == 0)
                    throw new InvalidOperationException(
                        $"Offer '{offer.Description}' returned a discount of {result.Discount} but consumed no items.");

                if (bestResult == null
                    || result.Discount > bestResult.Discount
                    || (result.Discount == bestResult.Discount
                        && result.ConsumedQuantities.Values.Sum() < bestResult.ConsumedQuantities.Values.Sum()))
                {
                    bestOffer = offer;
                    bestResult = result;
                }
            }

            if (bestOffer == null || bestResult == null)
                break;

            // Apply the best offer: subtract consumed quantities
            foreach (var (product, consumed) in bestResult.ConsumedQuantities)
            {
                if (!remainingItems.TryGetValue(product, out var remaining) || consumed > remaining)
                    throw new InvalidOperationException(
                        $"Offer '{bestOffer.Description}' tried to consume {consumed} of '{product}' but only {(remainingItems.TryGetValue(product, out var r) ? r : 0)} remain.");

                remainingItems[product] = remaining - consumed;
                if (remainingItems[product] == 0)
                    remainingItems.Remove(product);
            }

            totalDiscount += bestResult.Discount;
            availableOffers.Remove(bestOffer);
        }

        return totalDiscount;
    }
}
