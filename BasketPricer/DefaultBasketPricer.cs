namespace BasketPricer;

using BasketPricer.Interfaces;
using BasketPricer.Models;

public class DefaultBasketPricer : IBasketPricer
{
    private record OfferSelection(IOffer Offer, OfferResult Result);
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

    /// <summary>
    /// Iterative greedy algorithm: each round picks the highest-value offer,
    /// subtracts its consumed items, and repeats until no offer yields a discount.
    /// Ties are broken by fewest items consumed to leave more for subsequent offers.
    /// </summary>
    private static decimal CalculateBestDiscounts(IBasket basket, ICatalogue catalogue, IEnumerable<IOffer> offers)
    {
        var remainingItems = new Dictionary<string, int>(basket.Items, StringComparer.OrdinalIgnoreCase);
        var productToOffers = BuildOfferIndex(offers);
        var usedOffers = new HashSet<IOffer>();
        var totalDiscount = 0m;

        var candidates = FindCandidateOffers(remainingItems, productToOffers, usedOffers);
        var best = FindBestOffer(candidates, remainingItems, catalogue);

        while (best != null)
        {
            ApplyOffer(best.Offer, best.Result, remainingItems);
            totalDiscount += best.Result.Discount;
            usedOffers.Add(best.Offer);

            candidates = FindCandidateOffers(remainingItems, productToOffers, usedOffers);
            best = FindBestOffer(candidates, remainingItems, catalogue);
        }

        return totalDiscount;
    }

    /// <summary>
    /// Builds a reverse index mapping each product name to the set of offers that affect it,
    /// so we only evaluate offers relevant to the current basket contents.
    /// </summary>
    private static Dictionary<string, HashSet<IOffer>> BuildOfferIndex(IEnumerable<IOffer> offers)
    {
        var index = new Dictionary<string, HashSet<IOffer>>(StringComparer.OrdinalIgnoreCase);
        foreach (var offer in offers)
        {
            foreach (var product in offer.AffectedProducts)
            {
                if (!index.TryGetValue(product, out var set))
                {
                    set = new HashSet<IOffer>();
                    index[product] = set;
                }
                set.Add(offer);
            }
        }
        return index;
    }

    /// <summary>
    /// Returns the subset of unused offers that have at least one affected product
    /// still present in the remaining items.
    /// </summary>
    private static HashSet<IOffer> FindCandidateOffers(
        Dictionary<string, int> remainingItems,
        Dictionary<string, HashSet<IOffer>> productToOffers,
        HashSet<IOffer> usedOffers)
    {
        var candidates = new HashSet<IOffer>();
        foreach (var product in remainingItems.Keys)
        {
            if (productToOffers.TryGetValue(product, out var set))
            {
                foreach (var offer in set)
                {
                    if (!usedOffers.Contains(offer))
                        candidates.Add(offer);
                }
            }
        }
        return candidates;
    }

    /// <summary>
    /// Evaluates each candidate offer and returns the one with the highest discount.
    /// On equal discounts, prefers the offer consuming fewer items.
    /// </summary>
    private static OfferSelection? FindBestOffer(
        HashSet<IOffer> candidates,
        Dictionary<string, int> remainingItems,
        ICatalogue catalogue)
    {
        OfferSelection? best = null;

        foreach (var offer in candidates)
        {
            var result = offer.CalculateDiscount(remainingItems, catalogue);

            if (result.Discount <= 0)
                continue;

            if (result.ConsumedQuantities.Count == 0)
                throw new InvalidOperationException(
                    $"Offer '{offer.Description}' returned a discount of {result.Discount} but consumed no items.");

            if (best == null
                || result.Discount > best.Result.Discount
                || (result.Discount == best.Result.Discount
                    && result.ConsumedQuantities.Values.Sum() < best.Result.ConsumedQuantities.Values.Sum()))
            {
                best = new OfferSelection(offer, result);
            }
        }

        return best;
    }

    /// <summary>
    /// Subtracts the offer's consumed quantities from the remaining items.
    /// Throws if the offer attempts to consume more than what is available.
    /// </summary>
    private static void ApplyOffer(
        IOffer offer,
        OfferResult result,
        Dictionary<string, int> remainingItems)
    {
        foreach (var (product, consumed) in result.ConsumedQuantities)
        {
            if (!remainingItems.TryGetValue(product, out var remaining) || consumed > remaining)
                throw new InvalidOperationException(
                    $"Offer '{offer.Description}' tried to consume {consumed} of '{product}' but only {(remainingItems.TryGetValue(product, out var r) ? r : 0)} remain.");

            remainingItems[product] = remaining - consumed;
            if (remainingItems[product] == 0)
                remainingItems.Remove(product);
        }
    }
}
