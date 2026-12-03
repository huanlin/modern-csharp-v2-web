// SearchValues<T> (.NET 8+) による反復検索の例

using System.Buffers;

Console.WriteLine("=== SearchValues<T> (.NET 8+) ===\n");

string text = "Hello World! This is a test.";
int vowels = VowelCounter.CountVowels(text);
Console.WriteLine($"文字列: \"{text}\"");
Console.WriteLine($"母音数: {vowels}");

foreach (string sample in new[] { "", "xyz", "AEiou", text })
{
    if (VowelCounter.CountVowels(
        sample) != VowelCounter.CountVowelsLegacy(sample))
        throw new InvalidOperationException(
        "検索結果が一致しません");
}

// ヘルパー クラス

public static class VowelCounter
{
    private static readonly char[] _vowelArray =
        "aeiouAEIOU".ToCharArray();
    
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

    // 再利用可能な検索値を作成
    private static readonly SearchValues<char> _vowels =
        SearchValues.Create("aeiouAEIOU");

    public static int CountVowels(ReadOnlySpan<char> text)
    {
        int count = 0;
        int pos = 0;
        int idx;

        // SearchValues で検索を最適化
        while ((idx = text.Slice(pos).IndexOfAny(_vowels)) >= 0)
        {
            count++;
            pos += idx + 1; // 次の文字へ移動
        }

        return count;
    }
}
