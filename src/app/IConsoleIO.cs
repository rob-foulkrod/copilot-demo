namespace CopilotDemo;

internal interface IConsoleIO
{
    string? ReadLine();
    void WriteLine(string value = "");
    void Write(string value);
    void Clear();
}
