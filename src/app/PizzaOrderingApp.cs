using CopilotDemo.Models;

namespace CopilotDemo;

internal sealed class PizzaOrderingApp(IConsoleIO io)
{
    private bool _running = true;

    public void Run()
    {
        _running = true;
        while (_running)
        {
            ShowMainMenu();
            var input = io.ReadLine()?.Trim();
            HandleMainMenuInput(input);
        }
    }

    internal void HandleMainMenuInput(string? input)
    {
        switch (input)
        {
            case "1": ShowMenu();       break;
            case "2": StartOrder();     break;
            case "3": ViewOrder();      break;
            case "4": Checkout();       break;
            case "0": Exit();           break;
            default:
                io.WriteLine("Invalid option. Please try again.");
                break;
        }
    }

    private void ShowMainMenu()
    {
        io.WriteLine();
        io.WriteLine("=== Pizza Ordering System ===");
        io.WriteLine("1. View Menu");
        io.WriteLine("2. Start Order");
        io.WriteLine("3. View Order");
        io.WriteLine("4. Checkout");
        io.WriteLine("0. Exit");
        io.Write("Select an option: ");
    }

    private void ShowMenu()
    {
        io.WriteLine();
        io.WriteLine("--- Our Pizzas ---");
        for (int i = 0; i < PizzaMenu.Pizzas.Count; i++)
        {
            var p = PizzaMenu.Pizzas[i];
            io.WriteLine($"{i + 1}. {p.Name} - ${p.BasePrice:F2}  |  {p.Description}");
        }

        io.WriteLine();
        io.WriteLine("--- Toppings ---");
        foreach (var t in PizzaMenu.Toppings)
            io.WriteLine($"  {t.Name} (+${t.Price:F2})");
    }

    private void StartOrder()
    {
        io.WriteLine("[Start Order - coming soon]");
    }

    private void ViewOrder()
    {
        io.WriteLine("[View Order - coming soon]");
    }

    private void Checkout()
    {
        io.WriteLine("[Checkout - coming soon]");
    }

    private void Exit()
    {
        io.WriteLine("Goodbye!");
        _running = false;
    }
}
