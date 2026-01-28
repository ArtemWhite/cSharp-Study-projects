namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Services;

public static class FlagExtract
{
    public static ParserFlags Extract(string[] parts, int startIndex = 0)
    {
        var parsed = new ParserFlags();

        for (int i = startIndex; i < parts.Length; i++)
        {
            string current = parts[i];

            if (current.StartsWith('-'))
            {
                string flagName = current;

                if (i + 1 < parts.Length && !parts[i + 1].StartsWith('-'))
                {
                    parsed.AddFlag(flagName, parts[i + 1]);
                    i++;
                }
                else
                {
                    parsed.AddFlag(flagName, "true");
                }
            }
            else
            {
                parsed.AddPositionalArg(current);
            }
        }

        return parsed;
    }
}