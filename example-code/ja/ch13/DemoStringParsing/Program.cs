// 従来の文字列解析と Span 解析の比較

Console.WriteLine("=== 文字列解析の比較 ===\n");

string input = "123,456,789";
Console.WriteLine($"入力文字列: \"{input}\"");

// 従来: Substring は中間文字列を生成
int val1 = LegacyParser.Parse(input);
Console.WriteLine($"ParseLegacy の結果: {val1}");

// モダン: Span で中間文字列の割り当てを省く
int val2 = ModernParser.Parse(input.AsSpan());
Console.WriteLine($"ParseModern の結果: {val2}");

if (val1 != 123 || val2 != val1)
    throw new InvalidOperationException(
        "解析結果が一致しません");

foreach (string invalid in new[] { "123", "x,456", ",456" })
{
    bool legacyRejected = false, modernRejected = false;
    try { _ = LegacyParser.Parse(invalid); }
    catch (Exception ex) when (
        ex is ArgumentOutOfRangeException or FormatException)
    { legacyRejected = true; }
    try { _ = ModernParser.Parse(invalid.AsSpan()); }
    catch (Exception ex) when (
        ex is ArgumentOutOfRangeException or FormatException)
    { modernRejected = true; }
    if (!legacyRejected || !modernRejected)
        throw new InvalidOperationException(
        "不正な入力は拒否される必要があります");
}

// ヘルパー クラス

public static class LegacyParser
{
    public static int Parse(string input)
    {
        int commaPos = input.IndexOf(',');
        // Substring は中間文字列を割り当てる
        string firstStr = input.Substring(0, commaPos);
        return int.Parse(firstStr);
    }
}

public static class ModernParser
{
    public static int Parse(ReadOnlySpan<char> input)
    {
        int commaPos = input.IndexOf(',');
        // Slice はコピーせずビューを作る
        ReadOnlySpan<char> firstSpan = input.Slice(0, commaPos);
        // int.Parse は ReadOnlySpan<char> に対応
        return int.Parse(firstSpan);
    }
}
