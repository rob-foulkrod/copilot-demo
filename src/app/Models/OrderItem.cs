namespace CopilotDemo.Models;

internal record OrderItem(Pizza Pizza, PizzaSize Size, IReadOnlyList<Topping> Toppings)
{
    public decimal LineTotal =>
        Math.Round(Pizza.BasePrice * Size.Multiplier() + Toppings.Sum(t => t.Price), 2);
}
