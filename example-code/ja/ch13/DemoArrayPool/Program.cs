using System.Buffers;
using System.Text;

// UTF-8 の任意の分割をデコードせずバイト数を数える。
byte[] sampleData = Encoding.UTF8.GetBytes("Hello ArrayPool! 日本語");
using var stream = new MemoryStream(sampleData);
int total = ProcessStream(stream);
if (total != sampleData.Length)
    throw new InvalidOperationException(
        "ストリーム全体を読み取っていません");
Console.WriteLine($"読み取り合計: {total} bytes");

static int ProcessStream(Stream stream)
{
    const int requestedSize = 16;
    byte[] buffer = ArrayPool<byte>.Shared.Rent(requestedSize);
    int total = 0;
    try
    {
        int bytesRead;
        while (
            (bytesRead = stream.Read(buffer, 0, requestedSize)) > 0)
        {
            ReadOnlySpan<byte> chunk = buffer.AsSpan(0, bytesRead);
            Console.WriteLine(
                $"今回の読み取り: {chunk.Length} bytes");
            total += chunk.Length;
        }
        return total;
    }
    finally
    {
        ArrayPool<byte>.Shared.Return(buffer);
    }
}
