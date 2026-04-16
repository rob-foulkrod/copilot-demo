using CopilotDemo;

namespace CopilotDemo.Tests;

internal sealed class FakeConsoleIO : IConsoleIO
{
    private readonly Queue<string> _inputs;
    private readonly List<string> _output = [];

    public IReadOnlyList<string> Output => _output;

    public FakeConsoleIO(params string[] inputs)
    {
        _inputs = new Queue<string>(inputs);
    }

    public string? ReadLine() =>
        _inputs.Count > 0 ? _inputs.Dequeue() : null;

    public void WriteLine(string value = "") => _output.Add(value);
    public void Write(string value) => _output.Add(value);
    public void Clear() { }
}
