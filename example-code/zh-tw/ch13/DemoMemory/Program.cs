using System.Buffers;

byte[] data = [1, 2, 3, 4, 5];
await ProcessAsync(data);
if (data[0] != 255)
    throw new InvalidOperationException("借用視窗未修改原資料");

using (IMemoryOwner<byte> owner = MemoryPool<byte>.Shared.Rent(4096))
{
    Memory<byte> buffer = owner.Memory.Slice(0, 4096);
    buffer.Span.Clear();
    await ProcessAsync(buffer);
    if (buffer.Length != 4096 || buffer.Span[0] != 255)
        throw new InvalidOperationException("租借範圍或修改結果錯誤");
} // 所有使用 buffer 的作業均已結束，才歸還

await ProcessAsync(Memory<byte>.Empty);

static async Task ProcessAsync(Memory<byte> data)
{
    if (data.Length >= 3)
    {
        Span<byte> first = data.Span[..3];
        Console.WriteLine(
            $"前三個 byte: {first[0]}, {first[1]}, {first[2]}");
    }

    await Task.Delay(100); // 模擬非同步等待

    if (data.Length > 0)
    {
        Span<byte> current = data.Span;
        current[0] = 255;
    }
}
