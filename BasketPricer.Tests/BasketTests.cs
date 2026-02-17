namespace BasketPricer.Tests;

public class BasketTests
{
    [Fact]
    public void NewBasket_IsEmpty()
    {
        var basket = new Basket();

        Assert.Empty(basket.Items);
    }

    [Fact]
    public void Add_SingleItem_AppearsInItems()
    {
        var basket = new Basket();
        basket.Add("Baked Beans");

        Assert.Single(basket.Items);
        Assert.Equal(1, basket.Items["Baked Beans"]);
    }

    [Fact]
    public void Add_MultipleOfSameItem_AccumulatesQuantity()
    {
        var basket = new Basket();
        basket.Add("Baked Beans", 2);
        basket.Add("Baked Beans", 3);

        Assert.Equal(5, basket.Items["Baked Beans"]);
    }

    [Fact]
    public void Add_DifferentItems_AllAppear()
    {
        var basket = new Basket();
        basket.Add("Baked Beans");
        basket.Add("Biscuits");

        Assert.Equal(2, basket.Items.Count);
    }

    [Fact]
    public void Add_ZeroQuantity_Throws()
    {
        var basket = new Basket();

        Assert.Throws<ArgumentOutOfRangeException>(() => basket.Add("Baked Beans", 0));
    }

    [Fact]
    public void Add_NegativeQuantity_Throws()
    {
        var basket = new Basket();

        Assert.Throws<ArgumentOutOfRangeException>(() => basket.Add("Baked Beans", -1));
    }
}
