using CopilotDemo.Models;

namespace CopilotDemo.Tests;

public class OrderTests
{
    private static readonly Pizza _pizza = new("Test Pizza", 10.00m, "Test");
    private static readonly Topping _topping = new("Extra Cheese", 1.50m);

    [Fact]
    public void LineTotal_SmallWithNoToppings_IsBasePrice()
    {
        var item = new OrderItem(_pizza, PizzaSize.Small, []);
        Assert.Equal(10.00m, item.LineTotal);
    }

    [Fact]
    public void LineTotal_MediumWithNoToppings_IsBasePriceTimesMediumMultiplier()
    {
        var item = new OrderItem(_pizza, PizzaSize.Medium, []);
        Assert.Equal(15.00m, item.LineTotal);
    }

    [Fact]
    public void LineTotal_LargeWithNoToppings_IsBasePriceTimesLargeMultiplier()
    {
        var item = new OrderItem(_pizza, PizzaSize.Large, []);
        Assert.Equal(20.00m, item.LineTotal);
    }

    [Fact]
    public void LineTotal_SmallWithOneTopping_AddsToppingPrice()
    {
        var item = new OrderItem(_pizza, PizzaSize.Small, [_topping]);
        Assert.Equal(11.50m, item.LineTotal);
    }

    [Fact]
    public void LineTotal_SmallWithMultipleToppings_SumsAllToppings()
    {
        var toppings = new[] { _topping, new Topping("Bacon", 1.50m), new Topping("Mushrooms", 1.00m) };
        var item = new OrderItem(_pizza, PizzaSize.Small, toppings);
        Assert.Equal(14.00m, item.LineTotal);
    }

    [Fact]
    public void Order_EmptyOrder_TotalIsZero()
    {
        var order = new Order();
        Assert.Equal(0m, order.Total);
    }

    [Fact]
    public void Order_SingleItem_TotalMatchesLineTotal()
    {
        var order = new Order();
        var item = new OrderItem(_pizza, PizzaSize.Small, []);
        order.AddItem(item);
        Assert.Equal(10.00m, order.Total);
    }

    [Fact]
    public void Order_MultipleItems_TotalSumsLineTotals()
    {
        var order = new Order();
        order.AddItem(new OrderItem(_pizza, PizzaSize.Small, []));
        order.AddItem(new OrderItem(_pizza, PizzaSize.Medium, [_topping]));
        // 10.00 + (15.00 + 1.50) = 26.50
        Assert.Equal(26.50m, order.Total);
    }
}
