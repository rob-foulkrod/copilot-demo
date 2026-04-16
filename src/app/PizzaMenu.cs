using CopilotDemo.Models;

namespace CopilotDemo;

internal static class PizzaMenu
{
    public static IReadOnlyList<Pizza> Pizzas { get; } =
    [
        new("Margherita",    8.99m,  "Classic tomato sauce and mozzarella"),
        new("Pepperoni",     10.99m, "Tomato sauce, mozzarella, and pepperoni"),
        new("BBQ Chicken",   11.99m, "BBQ sauce, grilled chicken, red onion"),
        new("Veggie",        9.99m,  "Tomato sauce, mozzarella, seasonal vegetables"),
        new("Meat Lovers",   12.99m, "Pepperoni, sausage, bacon, ham"),
    ];

    public static IReadOnlyList<Topping> Toppings { get; } =
    [
        new("Extra Cheese",  1.50m),
        new("Mushrooms",     1.00m),
        new("Olives",        1.00m),
        new("Jalapeños",     0.75m),
        new("Bacon",         1.50m),
        new("Pineapple",     0.75m),
    ];
}
