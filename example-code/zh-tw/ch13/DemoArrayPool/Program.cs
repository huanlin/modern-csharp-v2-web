using System.Buffers;
using System.Text;

// 使用位元組計數，不將任意切開的 UTF-8 區段各自解碼。
byte[] sampleData = Encoding.UTF8.GetBytes("Hello ArrayPool! 中文測試");
using var stream = new MemoryStream(sampleData);
int total = ProcessStream(stream);
if (total != sampleData.Length)
    throw new InvalidOperationException("未讀取完整資料");
Console.WriteLine($"讀取總量：{total} bytes");

static int ProcessStream(Stream stream)
{
    const int requestedSize = 16;
    byte[] buffer = ArrayPool<byte>.Shared.Rent(requestedSize);
    int total = 0;
    try
    {
        int bytesRead;
        while ((bytesRead = stream.Read(buffer, 0, requestedSize)) > 0)
        {
            ReadOnlySpan<byte> chunk = buffer.AsSpan(0, bytesRead);
            Console.WriteLine($"本次讀取：{chunk.Length} bytes");
            total += chunk.Length;
        }
        return total;
    }
    finally
    {
        ArrayPool<byte>.Shared.Return(buffer);
    }
}
