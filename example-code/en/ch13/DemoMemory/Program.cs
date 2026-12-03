using System.Buffers;

byte[] data = [1, 2, 3, 4, 5];
await ProcessAsync(data);
if (data[0] != 255)
    throw new InvalidOperationException("Borrowed view did not modify original data");

using (IMemoryOwner<byte> owner = MemoryPool<byte>.Shared.Rent(4096))
{
    Memory<byte> buffer = owner.Memory.Slice(0, 4096);
    buffer.Span.Clear();
    await ProcessAsync(buffer);
    if (buffer.Length != 4096 || buffer.Span[0] != 255)
        throw new InvalidOperationException("Unexpected rental range or modification result");
} // Return only after all operations using the buffer finish

await ProcessAsync(Memory<byte>.Empty);

static async Task ProcessAsync(Memory<byte> data)
{
    if (data.Length >= 3)
    {
        Span<byte> first = data.Span[..3];
        Console.WriteLine(
            $"First three bytes: {first[0]}, {first[1]}, {first[2]}");
    }

    await Task.Delay(100); // Simulate asynchronous waiting

    if (data.Length > 0)
    {
        Span<byte> current = data.Span;
        current[0] = 255;
    }
}
