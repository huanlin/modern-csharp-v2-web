// Demonstrate stackalloc and collection expressions
using System.Runtime.InteropServices;

Console.WriteLine("=== stackalloc and collection expressions ===\n");

// --------------------------------------------------------------
// 1. Basic stackalloc
// --------------------------------------------------------------
Console.WriteLine("1. stackalloc array allocation");
Console.WriteLine(new string('-', 40));

// Traditional syntax (C# 7.2+)
Span<int> numbers = stackalloc int[] { 1, 2, 3, 4, 5 };
Console.WriteLine($"Numbers[0]: {numbers[0]}");

// Modify
numbers[0] = 99;
Console.WriteLine($"After change, Numbers[0]: {numbers[0]}");

// --------------------------------------------------------------
// 2. Collection Expressions (C# 12)
// --------------------------------------------------------------
Console.WriteLine("\n2. Collection Expressions (C# 12)");
Console.WriteLine(new string('-', 40));

// This concise syntax is lowered according to compiler implementation.
// It is not guaranteed to be equivalent to explicit stackalloc.
Span<int> data = [10, 20, 30, 40, 50];

Console.WriteLine($"Data[0]: {data[0]}");

// --------------------------------------------------------------
// 3. Loop initialization
// --------------------------------------------------------------
Console.WriteLine("\n3. Dynamic initialization (loop)");
Console.WriteLine(new string('-', 40));

// For small scratch buffers only
int length = 5;
Span<int> buffer = stackalloc int[length];

for (int i = 0; i < length; i++)
{
    buffer[i] = i * i;
}

Console.WriteLine($"Buffer: [{string.Join(", ", buffer.ToArray())}]");

// --------------------------------------------------------------
// 4. Native memory interoperability (advanced)
// --------------------------------------------------------------
Console.WriteLine("\n4. Native memory (unsafe)");
Console.WriteLine(new string('-', 40));

// To use unsafe blocks for pointer operations,
// set in .csproj <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
unsafe
{
    // If a pointer is necessary; Span is usually sufficient.
    int* ptr = stackalloc int[3];
    ptr[0] = 100;
    ptr[1] = 200;
    ptr[2] = 300;
    
    Console.WriteLine($"Pointer[1]: {ptr[1]}");
}

if (SumSquares(0) != 0 || SumSquares(5) != 30 ||
    SumSquares(129) != 707264)
    throw new InvalidOperationException("Unexpected scratch buffer result");

Console.WriteLine("\n=== Example end ===");

static int SumSquares(int size)
{
    ArgumentOutOfRangeException.ThrowIfNegative(size);

    // Example threshold, not a universal safe limit
    const int maxStackElements = 128;
    Span<int> buffer = size <= maxStackElements
        ? stackalloc int[size]
        : new int[size];

    int sum = 0;
    for (int i = 0; i < size; i++)
    {
        buffer[i] = checked(i * i);
        sum = checked(sum + buffer[i]);
    }
    return sum;
}
