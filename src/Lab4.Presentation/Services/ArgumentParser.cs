using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Services.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Services;

public static class ArgumentParser
{
    public static string[] SplitArguments(string commandLine)
    {
        var args = new List<string>();
        bool inQuotes = false;
        var current = new MyStringBuilder();

        foreach (char c in commandLine)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ' ' && !inQuotes)
            {
                if (current.Length > 0)
                {
                    args.Add(current.ToString());
                    current.Clear();
                }
            }
            else
            {
                current.Append(c.ToString());
            }
        }

        if (current.Length > 0)
            args.Add(current.ToString());

        return args.ToArray();
    }
}