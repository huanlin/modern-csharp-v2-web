// Compare traditional parsing with Span parsing

Console.WriteLine("=== String parsing comparison ===\n");

string input = "123,456,789";
Console.WriteLine($"Input string: \"{input}\"");

// Traditional: Substring creates an intermediate string
int val1 = LegacyParser.Parse(input);
Console.WriteLine($"ParseLegacy result: {val1}");

// Modern: Span avoids intermediate string allocation
int val2 = ModernParser.Parse(input.AsSpan());
Console.WriteLine($"ParseModern result: {val2}");

if (val1 != 123 || val2 != val1)
    throw new InvalidOperationException("Parsing results differ");

foreach (string invalid in new[] { "123", "x,456", ",456" })
{
    bool legacyRejected = false, modernRejected = false;
    try { _ = LegacyParser.Parse(invalid); }
    catch (Exception ex) when (ex is ArgumentOutOfRangeException or FormatException)
    { legacyRejected = true; }
    try { _ = ModernParser.Parse(invalid.AsSpan()); }
    catch (Exception ex) when (ex is ArgumentOutOfRangeException or FormatException)
    { modernRejected = true; }
    if (!legacyRejected || !modernRejected)
        throw new InvalidOperationException("Invalid input must be rejected");
}

// Helper class

public static class LegacyParser
{
    public static int Parse(string input)
    {
        int commaPos = input.IndexOf(',');
        // Substring allocates an intermediate string
        string firstStr = input.Substring(0, commaPos);
        return int.Parse(firstStr);
    }
}

public static class ModernParser
{
    public static int Parse(ReadOnlySpan<char> input)
    {
        int commaPos = input.IndexOf(',');
        // Slice creates a view without copying
        ReadOnlySpan<char> firstSpan = input.Slice(0, commaPos);
        // int.Parse supports ReadOnlySpan<char>
        return int.Parse(firstSpan);
    }
}
