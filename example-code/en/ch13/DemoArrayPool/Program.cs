using System.Buffers;
using System.Text;

// Count bytes without decoding arbitrary UTF-8 chunks.
byte[] sampleData = Encoding.UTF8.GetBytes("Hello ArrayPool! café — test");
using var stream = new MemoryStream(sampleData);
int total = ProcessStream(stream);
if (total != sampleData.Length)
    throw new InvalidOperationException("Incomplete stream read");
Console.WriteLine($"Total bytes read: {total} bytes");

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
            Console.WriteLine($"Chunk read: {chunk.Length} bytes");
            total += chunk.Length;
        }
        return total;
    }
    finally
    {
        ArrayPool<byte>.Shared.Return(buffer);
    }
}
