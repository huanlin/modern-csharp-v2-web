// 示範傳統字串解析 vs. 使用 Span 避免中間字串

Console.WriteLine("=== 字串解析比較 (Allocating vs Non-Allocating) ===\n");

string input = "123,456,789";
Console.WriteLine($"輸入字串: \"{input}\"");

// 傳統方式：Substring 會產生新的字串物件 (Allocation)
int val1 = LegacyParser.Parse(input);
Console.WriteLine($"ParseLegacy 結果: {val1}");

// 現代方式：使用 Span，避免中間字串配置
int val2 = ModernParser.Parse(input.AsSpan());
Console.WriteLine($"ParseModern 結果: {val2}");

if (val1 != 123 || val2 != val1)
    throw new InvalidOperationException("解析結果不一致");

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
        throw new InvalidOperationException("應拒絕不合格式的輸入");
}

// 輔助類別

public static class LegacyParser
{
    public static int Parse(string input)
    {
        int commaPos = input.IndexOf(',');
        // Substring 會產生新的字串物件 (Allocation)
        string firstStr = input.Substring(0, commaPos);
        return int.Parse(firstStr);
    }
}

public static class ModernParser
{
    public static int Parse(ReadOnlySpan<char> input)
    {
        int commaPos = input.IndexOf(',');
        // Slice 只是建立一個視窗 (Zero Allocation)
        ReadOnlySpan<char> firstSpan = input.Slice(0, commaPos);
        // int.Parse 支援 ReadOnlySpan<char>
        return int.Parse(firstSpan);
    }
}
