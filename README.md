# BasketPricer

A shopping basket pricing library for a supermarket. Given a basket, catalogue and set of offers, it calculates the sub-total, discount and total price.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Running Tests

```bash
dotnet test
```

## Usage

```csharp
// Set up a catalogue
var catalogue = new Catalogue(new Dictionary<string, decimal>
{
    { "Baked Beans", 0.99m },
    { "Sardines", 1.89m },
    { "Shampoo (Small)", 2.00m }
});

// Build a basket
var basket = new Basket();
basket.Add("Baked Beans", 4);
basket.Add("Sardines", 2);

// Define offers
var offers = new IOffer[]
{
    new BuyNGetMFree("Baked Beans", 2, 1),
    new PercentageDiscount("Sardines", 25m),
    new GroupBuyNCheapestFree(3, 1, new[] { "Shampoo (Small)", "Shampoo (Medium)", "Shampoo (Large)" })
};

// Price the basket
var pricer = new DefaultBasketPricer();
PricingResult result = pricer.CalculatePrice(basket, catalogue, offers);

// result.SubTotal, result.Discount, result.Total
```

## Design

The library is built around four interfaces:

- **IBasket** — a mutable collection of products and quantities.
- **ICatalogue** — maps product names to prices.
- **IOffer** — a pricing rule that calculates a discount and reports which items it consumed.
- **IBasketPricer** — the entry point that combines all three to produce a `PricingResult`.

### Offer Types

| Offer | Description |
|-------|-------------|
| `PercentageDiscount` | Applies a percentage discount to a single product. |
| `BuyNGetMFree` | Buy N, get M free on a single product (e.g. buy 2 get 1 free). |
| `GroupBuyNCheapestFree` | Buy N items from a group of products, get the cheapest M free. |

### Discount Resolution

When multiple offers compete for the same products, the pricer uses an iterative greedy algorithm:

1. Evaluate applicable offers against the remaining items in the basket.
2. Select the offer giving the highest discount (ties broken by fewest items consumed).
3. Subtract that offer's consumed items from the remaining pool.
4. Repeat until no offer produces a discount.

This means leftover items not consumed by one offer remain available for subsequent offers.

## Project Structure

```
BasketPricer/
  Interfaces/          IBasket, ICatalogue, IOffer, IBasketPricer
  Models/              PricingResult, OfferResult
  Offers/              PercentageDiscount, BuyNGetMFree, GroupBuyNCheapestFree
  DefaultBasketPricer.cs

BasketPricer.Tests/
  Offers/              Unit tests for each offer type
  BasketPricerTests.cs Integration tests including brief examples
```
