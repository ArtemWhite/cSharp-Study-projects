namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Services;

public class ParserFlags
{
    private Dictionary<string, string?> Flags { get; }

    private List<string> PositionalArgs { get; }

    public ParserFlags()
    {
        Flags = new Dictionary<string, string?>();
        PositionalArgs = new List<string>();
    }

    public void AddFlag(string name, string value)
    {
        Flags[name.ToLowerInvariant()] = value;
    }

    public void AddPositionalArg(string arg)
    {
        PositionalArgs.Add(arg);
    }

    public string GetFlagValue(string flagName, string defaultValue = "")
    {
        string key = flagName.ToLowerInvariant();
        return Flags.TryGetValue(key, out string? value) && value != null ? value : defaultValue;
    }

    public int GetIntFlag(string flagName, int defaultValue = 0)
    {
        string value = GetFlagValue(flagName);
        if (int.TryParse(value, out int result))
            return result;
        return defaultValue;
    }

    public bool HasFlag(string flagName)
    {
        return Flags.ContainsKey(flagName.ToLowerInvariant());
    }

    public string GetPositional(int index)
    {
        if (index < 0 || index >= PositionalArgs.Count)
            throw new ArgumentException($"Positional argument at index {index} not found");
        return PositionalArgs[index];
    }

    public int PositionalCount => PositionalArgs.Count;
}