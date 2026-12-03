string?[] names = ["Alice", null, "Bob", null, "Charlie"];
IEnumerable<string> validNames = names.WhereNotNull();
var numbers = Enumerable.Range(1, 10);
foreach (var batch in numbers.Batch(3))
    Console.WriteLine(string.Join(", ", batch));

var sampled = Enumerable.Range(1, 12).TakeEvery(3);
Console.WriteLine(string.Join(", ", sampled));
if (!sampled.SequenceEqual(new[] { 1, 4, 7, 10 }) ||
    !numbers.TakeEvery(1).SequenceEqual(numbers) ||
    Array.Empty<int>().TakeEvery(3).Any() ||
    !validNames.SequenceEqual(new[] { "Alice", "Bob", "Charlie" }) ||
    !numbers.Batch(3).SelectMany(x => x).SequenceEqual(numbers))
    throw new InvalidOperationException(
        "LINQ 拡張の結果が予想と異なります。");

bool stepRejected = false, sizeRejected = false;
try { _ = numbers.TakeEvery(0); }
catch (ArgumentOutOfRangeException) { stepRejected = true; }
try { _ = numbers.Batch(0); }
catch (ArgumentOutOfRangeException) { sizeRejected = true; }
if (!stepRejected || !sizeRejected)
    throw new InvalidOperationException(
        "不正な引数は呼び出し時に拒否する必要があります。");

public static class LinqExtensions
{
    public static IEnumerable<T> WhereNotNull<T>(
        this IEnumerable<T?> source)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.OfType<T>();
    }

    public static IEnumerable<IEnumerable<T>> Batch<T>(
        this IEnumerable<T> source, int batchSize)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(batchSize);
        return Core(source, batchSize);

        static IEnumerable<IEnumerable<T>> Core(IEnumerable<T> src,
            int size)
        {
            var batch = new List<T>();
            foreach (T item in src)
            {
                batch.Add(item);
                if (batch.Count == size)
                {
                    yield return batch;
                    batch = new List<T>();
                }
            }
            if (batch.Count > 0)
                yield return batch;
        }
    }

    public static IEnumerable<T> TakeEvery<T>(
        this IEnumerable<T> source, int step)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step);

        return Core(source, step);

        static IEnumerable<T> Core(IEnumerable<T> src, int interval)
        {
            int remaining = 0;
            foreach (T item in src)
            {
                if (remaining == 0)
                {
                    yield return item;
                    remaining = interval - 1;
                }
                else
                {
                    remaining--;
                }
            }
        }
    }
}
