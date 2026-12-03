var buffer = new SampleBuffer<int>(new[] { 10, 20, 30 });
if (buffer.GetAt(2) != buffer[2] || buffer[2] != 30)
    throw new InvalidOperationException("索引結果不符預期。");

// 反例：延遲序列的索引可能重新列舉。
int produced = 0;
IEnumerable<int> numbers = TraceSequence();
Console.WriteLine(numbers[2]);
Console.WriteLine(numbers[2]);
if (produced != 6)
    throw new InvalidOperationException("重新列舉次數不符預期。");

IEnumerable<int> TraceSequence()
{
    for (int value = 1; value <= 10; value++)
    {
        produced++;
        Console.WriteLine($"產生：{value}");
        yield return value;
    }
}

public sealed class SampleBuffer<T>(IReadOnlyList<T> items)
{
    public T GetAt(int index) => items[index];
}

public static class BufferExtensions
{
    extension<T>(SampleBuffer<T> buffer)
    {
        public T this[int index] => buffer.GetAt(index);
    }
}

public static class SequenceIndexer
{
    extension(IEnumerable<int> sequence)
    {
        public int this[int index] => sequence.ElementAt(index);
    }
}
