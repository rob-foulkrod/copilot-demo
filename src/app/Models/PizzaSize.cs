namespace CopilotDemo.Models;

internal enum PizzaSize { Small, Medium, Large }

internal static class PizzaSizeExtensions
{
    public static decimal Multiplier(this PizzaSize size) => size switch
    {
        PizzaSize.Small  => 1.0m,
        PizzaSize.Medium => 1.5m,
        PizzaSize.Large  => 2.0m,
        _                => 1.0m,
    };
}
