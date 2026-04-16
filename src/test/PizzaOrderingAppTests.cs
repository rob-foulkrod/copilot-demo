namespace CopilotDemo.Tests;

public class PizzaOrderingAppTests
{
    [Fact]
    public void Run_ExitImmediately_PrintsGoodbye()
    {
        var io = new FakeConsoleIO("0");
        var app = new PizzaOrderingApp(io);

        app.Run();

        Assert.Contains(io.Output, line => line.Contains("Goodbye!"));
    }

    [Fact]
    public void Run_InvalidOption_PrintsInvalidMessage()
    {
        var io = new FakeConsoleIO("9", "0");
        var app = new PizzaOrderingApp(io);

        app.Run();

        Assert.Contains(io.Output, line => line.Contains("Invalid option"));
    }

    [Fact]
    public void Run_ViewMenu_DisplaysPizzaNames()
    {
        var io = new FakeConsoleIO("1", "0");
        var app = new PizzaOrderingApp(io);

        app.Run();

        Assert.Contains(io.Output, line => line.Contains("Margherita"));
        Assert.Contains(io.Output, line => line.Contains("Pepperoni"));
    }

    [Fact]
    public void Run_ViewMenu_DisplaysToppingNames()
    {
        var io = new FakeConsoleIO("1", "0");
        var app = new PizzaOrderingApp(io);

        app.Run();

        Assert.Contains(io.Output, line => line.Contains("Extra Cheese"));
    }

    [Theory]
    [InlineData("2", "Start Order")]
    [InlineData("3", "View Order")]
    [InlineData("4", "Checkout")]
    public void Run_StubOption_PrintsComingSoon(string option, string label)
    {
        var io = new FakeConsoleIO(option, "0");
        var app = new PizzaOrderingApp(io);

        app.Run();

        Assert.Contains(io.Output, line => line.Contains("coming soon"));
        _ = label; // used only for test name clarity
    }

    [Fact]
    public void HandleMainMenuInput_MultipleInvalidOptions_EachPrintsInvalidMessage()
    {
        var io = new FakeConsoleIO();
        var app = new PizzaOrderingApp(io);

        app.HandleMainMenuInput("x");
        app.HandleMainMenuInput("99");

        Assert.Equal(2, io.Output.Count(line => line.Contains("Invalid option")));
    }
}
