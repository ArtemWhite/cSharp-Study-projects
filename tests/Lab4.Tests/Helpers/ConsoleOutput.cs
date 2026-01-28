namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.Helpers;

public class ConsoleOutput : IDisposable
{
    private readonly StringWriter _stringWriter;
    private readonly TextWriter _originalOutput;

    public ConsoleOutput()
    {
        _stringWriter = new StringWriter();
        _originalOutput = Console.Out;
        Console.SetOut(_stringWriter);
    }

    public string GetOutput()
    {
        _stringWriter.Flush();
        return _stringWriter.ToString();
    }

    public void Clear()
    {
        _stringWriter.GetStringBuilder().Clear();
    }

    public void Dispose()
    {
        Console.SetOut(_originalOutput);
        _stringWriter.Dispose();
    }
}