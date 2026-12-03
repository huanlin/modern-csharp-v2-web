// イテレーターの引数検証が行われるタイミングを確認する
int[] numbers = [1, 2, 3, 4];
var delayed = numbers.GetEvenNumbersDeferred(4, 1);
Console.WriteLine("クエリを作成した");
bool delayedRejected = false;
try
{
    foreach (int n in delayed)
        Console.WriteLine(n);
}
catch (ArgumentException)
{
    delayedRejected = true;
    Console.WriteLine("列挙時に不正な範囲を拒否");
}
bool immediateRejected = false;
try { _ = numbers.GetEvenNumbers(4, 1); }
catch (ArgumentException) { immediateRejected = true; }
if (!delayedRejected || !immediateRejected ||
    !numbers.GetEvenNumbers(1, 4).SequenceEqual(new[] { 2, 4 }))
    throw new InvalidOperationException(
        "検証時期または結果が予想と異なります。");

public static class EnumerableExtensions
{
    public static IEnumerable<int> GetEvenNumbersDeferred(
        this IEnumerable<int> source, int start, int end)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (start > end)
            throw new ArgumentException(
                "start は end 以下でなければなりません");

        foreach (int item in source)
            if (item >= start && item <= end && item % 2 == 0)
                yield return item;
    }

    public static IEnumerable<int> GetEvenNumbers(
        this IEnumerable<int> source, int start, int end)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (start > end)
            throw new ArgumentException(
                "start は end 以下でなければなりません");

        return Core(source, start, end);

        static IEnumerable<int> Core(IEnumerable<int> src, int s,
            int e)
        {
            foreach (int item in src)
                if (item >= s && item <= e && item % 2 == 0)
                    yield return item;
        }
    }
}
