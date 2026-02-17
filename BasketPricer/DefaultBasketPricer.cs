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
        var offerList = offers.ToList();

        // Calculate each offer's discount
        var offerDiscounts = offerList
            .Select(offer => new
            {
                Offer = offer,
                Discount = offer.CalculateDiscount(basket, catalogue),
                Products = new HashSet<string>(offer.AffectedProducts, StringComparer.OrdinalIgnoreCase)
            })
            .Where(x => x.Discount > 0)
            .OrderByDescending(x => x.Discount) //Largest discounts first
            .ToList();

        // Track which products have already been claimed by a winning offer
        var claimedProducts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var totalDiscount = 0m;

        //Iterate over the available discounts, largest to smallest, and mark a product as claimed once it has had the best discount applied.
        foreach (var entry in offerDiscounts)
        {
            // If any of this offer's products are already claimed, skip it
            if (entry.Products.Any(p => claimedProducts.Contains(p)))
                continue;

            totalDiscount += entry.Discount;
            foreach (var product in entry.Products)
                claimedProducts.Add(product);
        }

        return totalDiscount;
    }
}
