namespace BasketPricer.Tests;

public class CatalogueTests
{
    [Fact]
    public void GetPrice_ReturnsCorrectPrice()
    {
        var catalogue = new Catalogue(new Dictionary<string, decimal>
        {
            { "Baked Beans", 0.99m },
            { "Biscuits", 1.20m }
        });

        Assert.Equal(0.99m, catalogue.GetPrice("Baked Beans"));
        Assert.Equal(1.20m, catalogue.GetPrice("Biscuits"));
    }

    [Fact]
    public void GetPrice_ThrowsForUnknownProduct()
    {
        var catalogue = new Catalogue(new Dictionary<string, decimal>
        {
            { "Baked Beans", 0.99m }
        });

        Assert.Throws<KeyNotFoundException>(() => catalogue.GetPrice("Unknown"));
    }

    [Fact]
    public void Contains_ReturnsTrueForExistingProduct()
    {
        var catalogue = new Catalogue(new Dictionary<string, decimal>
        {
            { "Baked Beans", 0.99m }
        });

        Assert.True(catalogue.Contains("Baked Beans"));
    }

    [Fact]
    public void Contains_ReturnsFalseForUnknownProduct()
    {
        var catalogue = new Catalogue(new Dictionary<string, decimal>
        {
            { "Baked Beans", 0.99m }
        });

        Assert.False(catalogue.Contains("Unknown"));
    }

    [Fact]
    public void GetPrice_IsCaseInsensitive()
    {
        var catalogue = new Catalogue(new Dictionary<string, decimal>
        {
            { "Baked Beans", 0.99m }
        });

        Assert.Equal(0.99m, catalogue.GetPrice("baked beans"));
    }
}
