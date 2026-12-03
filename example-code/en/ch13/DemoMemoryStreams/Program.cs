using System.Buffers;
using System.Text;

ReadOnlyMemory<byte> bytes = Encoding.UTF8.GetBytes("Hello");
string legacy;
using (var oldInput = new MemoryStream(bytes.ToArray(), writable: false))
using (var reader = new StreamReader(oldInput))
    legacy = reader.ReadToEnd();
using (var input = new ReadOnlyMemoryStream(bytes))
using (var reader = new StreamReader(input))
{
    string modern = reader.ReadToEnd();
    if (modern != "Hello" || legacy != modern)
        throw new InvalidOperationException("Adapter results differ");
    Console.WriteLine(modern);
}

byte[] destination = new byte[8];
using (var output = new WritableMemoryStream(destination.AsMemory()))
{
    output.Write("ABC"u8);
    Console.WriteLine(Encoding.UTF8.GetString(
        destination.AsSpan(0, checked((int)output.Position))));
}

// Use two segments without flattening the entire sequence.
var first = new ByteSegment("Hello "u8.ToArray());
var last = first.Append("sequence"u8.ToArray());
var sequence = new ReadOnlySequence<byte>(first, 0, last, last.Memory.Length);
using (var input = new ReadOnlySequenceStream(sequence))
using (var reader = new StreamReader(input))
    Console.WriteLine(reader.ReadToEnd());

using (var input = new StringStream("Café text", Encoding.UTF8))
using (var reader = new StreamReader(input, Encoding.UTF8))
    Console.WriteLine(reader.ReadToEnd());

sealed class ByteSegment : ReadOnlySequenceSegment<byte>
{
    public ByteSegment(ReadOnlyMemory<byte> memory) => Memory = memory;

    public ByteSegment Append(ReadOnlyMemory<byte> memory)
    {
        var next = new ByteSegment(memory);
        next.RunningIndex = RunningIndex + Memory.Length;
        Next = next;
        return next;
    }
}
