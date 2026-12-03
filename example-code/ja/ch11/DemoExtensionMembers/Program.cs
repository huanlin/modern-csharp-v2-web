// デモ: C# 14 拡張メンバー
// C# 14 が必要

Console.WriteLine("=== C# 14 拡張メンバー ===\n");

// --------------------------------------------------------------
// 1. 拡張プロパティ
// --------------------------------------------------------------
Console.WriteLine("1. 拡張プロパティ");
Console.WriteLine(new string('-', 40));

string text = "こんにちは";
Console.WriteLine($"text = \"{text}\"");
Console.WriteLine($"text.IsEmpty = {text.IsEmpty}");

string empty = "";
Console.WriteLine("empty = \"\"");
Console.WriteLine($"empty.IsEmpty = {empty.IsEmpty}");

// --------------------------------------------------------------
// 2. DateTime 拡張プロパティ
// --------------------------------------------------------------
Console.WriteLine("\n2. DateTime 拡張プロパティ");
Console.WriteLine(new string('-', 40));

var today = DateTime.Today;
Console.WriteLine($"今日: {today:yyyy-MM-dd}");
Console.WriteLine($"IsWeekend = {today.IsWeekend}");
Console.WriteLine(
    $"FirstDayOfMonth = {today.FirstDayOfMonth:yyyy-MM-dd}");
Console.WriteLine(
    $"LastDayOfMonth = {today.LastDayOfMonth:yyyy-MM-dd}");

// 週末の確認
var saturday = today.AddDays(-(int)today.DayOfWeek + 6);
Console.WriteLine($"\n土曜日: {saturday:yyyy-MM-dd}");
Console.WriteLine($"IsWeekend = {saturday.IsWeekend}");

// --------------------------------------------------------------
// 3. 拡張メソッド（新構文）
// --------------------------------------------------------------
Console.WriteLine("\n3. 拡張メソッド（新構文）");
Console.WriteLine(new string('-', 40));

string reversed = "Hello".ReverseAscii();
Console.WriteLine($"\"Hello\".ReverseAscii() = \"{reversed}\"");

string sortable = DateTime.Now.ToSortableDateTimeString();
Console.WriteLine(
    $"DateTime.Now.ToSortableDateTimeString() = \"{sortable}\"");

// --------------------------------------------------------------
// 4. コレクション拡張
// --------------------------------------------------------------
Console.WriteLine("\n4. コレクション拡張");
Console.WriteLine(new string('-', 40));

var numbers = new[] { 1, 2, 3 };
Console.WriteLine($"numbers.IsEmpty = {numbers.IsEmpty}");

var emptyList = new List<int>();
Console.WriteLine($"emptyList.IsEmpty = {emptyList.IsEmpty}");

var leap = new DateTime(2024, 2, 15, 12, 0, 0, DateTimeKind.Utc);
if (leap.LastDayOfMonth.Day != 29 || leap.FirstDayOfMonth.Day != 1 ||
    leap.LastDayOfMonth.Kind != DateTimeKind.Utc ||
    new DateTime(2025, 2, 1).LastDayOfMonth.Day != 28 ||
    DateTime.MaxValue.LastDayOfMonth != new DateTime(9999, 12, 31))
    throw new InvalidOperationException(
        "月の境界が予想と異なります。");

Console.WriteLine("\n=== 例の終了 ===");

// ============================================================
// C# 14 拡張メンバー定義
// ============================================================

public static class StringExtensions
{
    extension(string s)
    {
        // 拡張プロパティ（string.IsNullOrEmpty
        // メソッドとの衝突を避けるため IsEmpty に改名）
        public bool IsEmpty => s.Length == 0;

        // 拡張メソッド
        public string ReverseAscii()
        {
            ArgumentNullException.ThrowIfNull(s);
            if (s.Any(c => c > 127))
                throw new ArgumentException(
                    "ASCII 文字のみ受け付けます", nameof(s));
            var chars = s.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }
    }
}

public static class DateTimeExtensions
{
    extension(DateTime dt)
    {
        // 拡張プロパティ: 週末かどうかを判定
        public bool IsWeekend =>
            dt.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

        // 拡張プロパティ: 月初日を取得
        public DateTime FirstDayOfMonth => new DateTime(dt.Year,
            dt.Month, 1, 0, 0, 0, dt.Kind);

        // 月末日
        public DateTime LastDayOfMonth => new DateTime(
            dt.Year, dt.Month,
                DateTime.DaysInMonth(dt.Year, dt.Month),
            0, 0, 0, dt.Kind);

        // 拡張メソッド: 並べ替えしやすい日時文字列に変換
        public string ToSortableDateTimeString() => dt.ToString("s");
    }
}

public static class EnumerableExtensions
{
    // 拡張インスタンスメンバー
    extension<TSource>(IEnumerable<TSource> source)
    {
        public bool IsEmpty => !Enumerable.Any(source);
    }
}
