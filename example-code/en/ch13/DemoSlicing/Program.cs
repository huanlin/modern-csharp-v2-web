// Demonstrate Span<T> zero-copy slicing

Console.WriteLine("=== Zero-copy slicing ===\n");

int[] array = { 1, 2, 3, 4, 5 };
int[] copy = array.Skip(1).Take(3).ToArray();
copy[0] = 99;
if (array[1] != 2)
    throw new InvalidOperationException("Copy must not modify source");

Span<int> span = array.AsSpan();
Span<int> slice = span.Slice(1, 3); // Views [2, 3, 4]

Console.WriteLine($"Original array[1]: {array[1]}"); // 2

// Writing through Span changes the original array
slice[0] = 99;
Console.WriteLine($"Original array[1] after setting slice[0] to 99: {array[1]}"); // 99

if (array[1] != 99) throw new InvalidOperationException("View must modify source");
