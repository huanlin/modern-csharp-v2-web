// 示範為什麼需要擴充方法

Console.WriteLine("=== 為什麼需要擴充方法 ===\n");

// --------------------------------------------------------------
// 1. 傳統靜態工具類別的痛點
// --------------------------------------------------------------
Console.WriteLine("1. 傳統靜態工具類別的痛點");
Console.WriteLine(new string('-', 40));

string s1 = "abcdefg";

// 傳統靜態工具類別的呼叫方式（巢狀呼叫）
string s2 = StringHelper.Capitalize(StringHelper.ReverseAscii(s1));

Console.WriteLine($"原始字串：{s1}");
Console.WriteLine($"反轉並首字母大寫（傳統方式）：{s2}");
Console.WriteLine("問題：巢狀呼叫導致執行順序與閱讀順序相反");

// --------------------------------------------------------------
// 2. 擴充方法的優勢
// --------------------------------------------------------------
Console.WriteLine("\n2. 擴充方法的優勢");
Console.WriteLine(new string('-', 40));

// 使用擴充方法的呼叫方式（方法鏈）
string s3 = s1.ReverseAscii().Capitalize();

Console.WriteLine($"反轉並首字母大寫（擴充方法）：{s3}");
Console.WriteLine("優點：閱讀順序自然，從左到右，符合思維習慣");

// --------------------------------------------------------------
// 3. 流暢介面（Fluent API）
// --------------------------------------------------------------
Console.WriteLine("\n3. 流暢介面（Fluent API）");
Console.WriteLine(new string('-', 40));

string processed = "hello world"
    .Capitalize()
    .ReverseAscii()
    .Truncate(8)
    .ReverseAscii();

Console.WriteLine($"處理結果：{processed}");
Console.WriteLine("優點：支援方法鏈（method chaining），程式碼更簡潔");

// --------------------------------------------------------------
// 4. 擴充 DateTime
// --------------------------------------------------------------
Console.WriteLine("\n4. 擴充 DateTime");
Console.WriteLine(new string('-', 40));

DateTime now = DateTime.Now;
string formatted = now.ToDateString('/');

Console.WriteLine($"當前日期：{now:yyyy-MM-dd}");
Console.WriteLine($"格式化後：{formatted}");

if (s2 != "Gfedcba" || s3 != s2)
    throw new InvalidOperationException("兩種寫法結果不一致。");
Console.WriteLine("\n=== 範例結束 ===");

// ============================================================
// 傳統靜態工具類別
// ============================================================
public static class StringHelper
{
    public static string ReverseAscii(string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        if (s.Any(c => c > 127))
            throw new ArgumentException("僅接受 ASCII 字元", nameof(s));

        char[] charArray = s.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    public static string Capitalize(string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        if (s.Length == 0) return s;
        return char.ToUpperInvariant(s[0]) + s[1..];
    }
}

public static class StringExtensions
{
    public static string ReverseAscii(this string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        if (s.Any(c => c > 127))
            throw new ArgumentException("僅接受 ASCII 字元", nameof(s));

        char[] charArray = s.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    public static string Capitalize(this string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        if (s.Length == 0) return s;
        return char.ToUpperInvariant(s[0]) + s[1..];
    }
    public static string Truncate(this string? value, int maxLength)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxLength);
        if (value is null) return string.Empty;
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}

public static class DateTimeExtensions
{
    public static string ToDateString(this DateTime aDate, char separator)
        => $"{aDate.Year}{separator}{aDate.Month:D2}{separator}{aDate.Day:D2}";
}
