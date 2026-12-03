using System.Buffers;

byte[] data = [1, 2, 3, 4, 5];
await ProcessAsync(data);
if (data[0] != 255)
    throw new InvalidOperationException(
        "借用ビューが元のデータを変更していません");

using (IMemoryOwner<byte> owner = MemoryPool<byte>.Shared.Rent(4096))
{
    Memory<byte> buffer = owner.Memory.Slice(0, 4096);
    buffer.Span.Clear();
    await ProcessAsync(buffer);
    if (buffer.Length != 4096 || buffer.Span[0] != 255)
        throw new InvalidOperationException(
        "レンタル範囲または変更結果が予想と異なります");
} // buffer を使う操作がすべて完了してから返却

await ProcessAsync(Memory<byte>.Empty);

static async Task ProcessAsync(Memory<byte> data)
{
    if (data.Length >= 3)
    {
        Span<byte> first = data.Span[..3];
        Console.WriteLine(
            $"最初の 3 バイト: {first[0]}, {first[1]}, {first[2]}");
    }

    await Task.Delay(100); // 非同期の待機を模擬

    if (data.Length > 0)
    {
        Span<byte> current = data.Span;
        current[0] = 255;
    }
}
