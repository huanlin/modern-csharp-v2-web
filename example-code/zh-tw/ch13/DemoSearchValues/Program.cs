// 示範 SearchValues<T> (.NET 8+) 最佳化重複搜尋

using System.Buffers;

Console.WriteLine("=== SearchValues<T> (.NET 8+) ===\n");

string text = "Hello World! This is a test.";
int vowels = VowelCounter.CountVowels(text);
Console.WriteLine($"字串: \"{text}\"");
Console.WriteLine($"母音數量: {vowels}");

foreach (string sample in new[] { "", "xyz", "AEiou", text })
{
    if (VowelCounter.CountVowels(sample) != VowelCounter.CountVowelsLegacy(sample))
        throw new InvalidOperationException("搜尋結果不一致");
}

// 輔助類別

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

    // 建立可重複使用的搜尋值
    private static readonly SearchValues<char> _vowels = SearchValues.Create("aeiouAEIOU");

    public static int CountVowels(ReadOnlySpan<char> text)
    {
        int count = 0;
        int pos = 0;
        int idx;

        // 使用 SearchValues 最佳化搜尋
        while ((idx = text.Slice(pos).IndexOfAny(_vowels)) >= 0)
        {
            count++;
            pos += idx + 1; // 移動到下一個字元
        }

        return count;
    }
}
