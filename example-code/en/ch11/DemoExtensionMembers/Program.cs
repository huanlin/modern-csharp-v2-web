// Demo: C# 14 Extension Members
// Requires C# 14

Console.WriteLine("=== C# 14 Extension Members ===\n");

// --------------------------------------------------------------
// 1. Extension Properties
// --------------------------------------------------------------
Console.WriteLine("1. Extension Properties");
Console.WriteLine(new string('-', 40));

string text = "hello";
Console.WriteLine($"text = \"{text}\"");
Console.WriteLine($"text.IsEmpty = {text.IsEmpty}");

string empty = "";
Console.WriteLine($"empty = \"\"");
Console.WriteLine($"empty.IsEmpty = {empty.IsEmpty}");

// --------------------------------------------------------------
// 2. DateTime Extension Properties
// --------------------------------------------------------------
Console.WriteLine("\n2. DateTime Extension Properties");
Console.WriteLine(new string('-', 40));

var today = DateTime.Today;
Console.WriteLine($"Today: {today:yyyy-MM-dd}");
Console.WriteLine($"IsWeekend = {today.IsWeekend}");
Console.WriteLine($"FirstDayOfMonth = {today.FirstDayOfMonth:yyyy-MM-dd}");
Console.WriteLine($"LastDayOfMonth = {today.LastDayOfMonth:yyyy-MM-dd}");

// Test Weekend
var saturday = today.AddDays(-(int)today.DayOfWeek + 6);
Console.WriteLine($"\nSaturday: {saturday:yyyy-MM-dd}");
Console.WriteLine($"IsWeekend = {saturday.IsWeekend}");

// --------------------------------------------------------------
// 3. Extension Methods (New Syntax)
// --------------------------------------------------------------
Console.WriteLine("\n3. Extension Methods (New Syntax)");
Console.WriteLine(new string('-', 40));

string reversed = "Hello".ReverseAscii();
Console.WriteLine($"\"Hello\".ReverseAscii() = \"{reversed}\"");

string sortable = DateTime.Now.ToSortableDateTimeString();
Console.WriteLine($"DateTime.Now.ToSortableDateTimeString() = \"{sortable}\"");

// --------------------------------------------------------------
// 4. Collection Extensions
// --------------------------------------------------------------
Console.WriteLine("\n4. Collection Extensions");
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
    throw new InvalidOperationException("Unexpected month boundary.");

Console.WriteLine("\n=== Example End ===");

// ============================================================
// C# 14 Extension Member Definitions
// ============================================================

public static class StringExtensions
{
    extension(string s)
    {
        // Extension Property (Use IsEmpty to distinguish this property from string.IsNullOrEmpty)
        public bool IsEmpty => s.Length == 0;

        // Extension Method
        public string ReverseAscii()
        {
            ArgumentNullException.ThrowIfNull(s);
            if (s.Any(c => c > 127))
                throw new ArgumentException("ASCII characters only", nameof(s));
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
        // Extension Property: Checks if it's a weekend
        public bool IsWeekend => dt.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

        // Extension Property: Gets the first day of the month
        public DateTime FirstDayOfMonth => new DateTime(dt.Year, dt.Month, 1, 0, 0, 0, dt.Kind);

        // Last day of the month
        public DateTime LastDayOfMonth => new DateTime(
            dt.Year, dt.Month, DateTime.DaysInMonth(dt.Year, dt.Month),
            0, 0, 0, dt.Kind);

        // Extension Method: Formats as a sortable date-time string
        public string ToSortableDateTimeString() => dt.ToString("s");
    }
}

public static class EnumerableExtensions
{
    // Extension Instance Members
    extension<TSource>(IEnumerable<TSource> source)
    {
        public bool IsEmpty => !Enumerable.Any(source);
    }
}

