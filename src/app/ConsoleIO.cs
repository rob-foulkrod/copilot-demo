namespace CopilotDemo;

internal sealed class ConsoleIO : IConsoleIO
{
    public string? ReadLine() => Console.ReadLine();
    public void WriteLine(string value = "") => Console.WriteLine(value);
    public void Write(string value) => Console.Write(value);
    public void Clear() => Console.Clear();
}
