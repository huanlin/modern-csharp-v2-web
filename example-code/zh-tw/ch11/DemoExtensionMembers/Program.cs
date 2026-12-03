// 示範 C# 14 擴充成員（Extension Members）
// 需要 C# 14

Console.WriteLine("=== C# 14 擴充成員 ===\n");

// --------------------------------------------------------------
// 1. 擴充屬性
// --------------------------------------------------------------
Console.WriteLine("1. 擴充屬性");
Console.WriteLine(new string('-', 40));

string text = "hello";
Console.WriteLine($"text = \"{text}\"");
Console.WriteLine($"text.IsEmpty = {text.IsEmpty}");

string empty = "";
Console.WriteLine($"empty = \"\"");
Console.WriteLine($"empty.IsEmpty = {empty.IsEmpty}");

// --------------------------------------------------------------
// 2. DateTime 擴充屬性
// --------------------------------------------------------------
Console.WriteLine("\n2. DateTime 擴充屬性");
Console.WriteLine(new string('-', 40));

var today = DateTime.Today;
Console.WriteLine($"今天：{today:yyyy-MM-dd}");
Console.WriteLine($"IsWeekend = {today.IsWeekend}");
Console.WriteLine($"FirstDayOfMonth = {today.FirstDayOfMonth:yyyy-MM-dd}");
Console.WriteLine($"LastDayOfMonth = {today.LastDayOfMonth:yyyy-MM-dd}");

// 測試週末
var saturday = today.AddDays(-(int)today.DayOfWeek + 6);
Console.WriteLine($"\n週六：{saturday:yyyy-MM-dd}");
Console.WriteLine($"IsWeekend = {saturday.IsWeekend}");

// --------------------------------------------------------------
// 3. 擴充方法（新語法）
// --------------------------------------------------------------
Console.WriteLine("\n3. 擴充方法（新語法）");
Console.WriteLine(new string('-', 40));

string reversed = "Hello".ReverseAscii();
Console.WriteLine($"\"Hello\".ReverseAscii() = \"{reversed}\"");

string sortable = DateTime.Now.ToSortableDateTimeString();
Console.WriteLine($"DateTime.Now.ToSortableDateTimeString() = \"{sortable}\"");

// --------------------------------------------------------------
// 4. 集合擴充
// --------------------------------------------------------------
Console.WriteLine("\n4. 集合擴充");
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
    throw new InvalidOperationException("月份邊界不符預期。");
Console.WriteLine("\n=== 範例結束 ===");

// ============================================================
// C# 14 擴充成員定義
// ============================================================

public static class StringExtensions
{
    extension(string s)
    {
        // 擴充屬性（避免與 string.IsNullOrEmpty 方法衝突，改名為 IsEmpty）
        public bool IsEmpty => s.Length == 0;

        // 擴充方法
        public string ReverseAscii()
        {
            ArgumentNullException.ThrowIfNull(s);
            if (s.Any(c => c > 127))
                throw new ArgumentException("僅接受 ASCII 字元", nameof(s));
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
        // 擴充屬性：判斷是否為週末
        public bool IsWeekend => dt.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

        // 擴充屬性：取得該月的第一天
        public DateTime FirstDayOfMonth => new DateTime(dt.Year, dt.Month, 1, 0, 0, 0, dt.Kind);

        // 擴充屬性：取得該月的最後一天
        public DateTime LastDayOfMonth => new DateTime(dt.Year, dt.Month, DateTime.DaysInMonth(dt.Year, dt.Month), 0, 0, 0, dt.Kind);

        // 擴充方法：格式化為可排序的日期時間字串
        public string ToSortableDateTimeString() => dt.ToString("s");
    }
}

public static class EnumerableExtensions
{
    // 擴充實例成員
    extension<TSource>(IEnumerable<TSource> source)
    {
        public bool IsEmpty => !Enumerable.Any(source);
    }
}

