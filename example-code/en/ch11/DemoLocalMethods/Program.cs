// Observe iterator validation timing
int[] numbers = [1, 2, 3, 4];
var delayed = numbers.GetEvenNumbersDeferred(4, 1);
Console.WriteLine("Query created");
bool delayedRejected = false;
try
{
    foreach (int n in delayed)
        Console.WriteLine(n);
}
catch (ArgumentException)
{
    delayedRejected = true;
    Console.WriteLine("Invalid range rejected during enumeration");
}
bool immediateRejected = false;
try { _ = numbers.GetEvenNumbers(4, 1); }
catch (ArgumentException) { immediateRejected = true; }
if (!delayedRejected || !immediateRejected ||
    !numbers.GetEvenNumbers(1, 4).SequenceEqual(new[] { 2, 4 }))
    throw new InvalidOperationException("Unexpected validation timing or query result.");

public static class EnumerableExtensions
{
    public static IEnumerable<int> GetEvenNumbersDeferred(
        this IEnumerable<int> source, int start, int end)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (start > end)
            throw new ArgumentException("start must not exceed end");

        foreach (int item in source)
            if (item >= start && item <= end && item % 2 == 0)
                yield return item;
    }

    public static IEnumerable<int> GetEvenNumbers(
        this IEnumerable<int> source, int start, int end)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (start > end)
            throw new ArgumentException("start must not exceed end");

        return Core(source, start, end);

        static IEnumerable<int> Core(IEnumerable<int> src, int s, int e)
        {
            foreach (int item in src)
                if (item >= s && item <= e && item % 2 == 0)
                    yield return item;
        }
    }
}
