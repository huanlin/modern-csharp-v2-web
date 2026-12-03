// Demonstrate SearchValues<T> (.NET 8+) for repeated searches

using System.Buffers;

Console.WriteLine("=== SearchValues<T> (.NET 8+) ===\n");

string text = "Hello World! This is a test.";
int vowels = VowelCounter.CountVowels(text);
Console.WriteLine($"String: \"{text}\"");
Console.WriteLine($"Vowel count: {vowels}");

foreach (string sample in new[] { "", "xyz", "AEiou", text })
{
    if (VowelCounter.CountVowels(sample) != VowelCounter.CountVowelsLegacy(sample))
        throw new InvalidOperationException("Search results differ");
}

// Helper class

public static class VowelCounter
{
    private static readonly char[] _vowelArray = "aeiouAEIOU".ToCharArray();
    
    public static int CountVowelsLegacy(ReadOnlySpan<char> text)
    {
        int count = 0;
        int pos = 0;
        int idx;
        while ((idx = text.Slice(pos).IndexOfAny(_vowelArray)) >= 0)
        {
            count++;
            pos += idx + 1;
        }
        return count;
    }

    // Create reusable search values
    private static readonly SearchValues<char> _vowels = SearchValues.Create("aeiouAEIOU");

    public static int CountVowels(ReadOnlySpan<char> text)
    {
        int count = 0;
        int pos = 0;
        int idx;

        // Use SearchValues for optimized search
        while ((idx = text.Slice(pos).IndexOfAny(_vowels)) >= 0)
        {
            count++;
            pos += idx + 1; // Move to next character
        }

        return count;
    }
}
