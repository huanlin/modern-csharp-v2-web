// 示範 Span<T> 零複製切片 (Zero-copy Slicing)

Console.WriteLine("=== 零複製切片 (Zero-allocation Slicing) ===\n");

int[] array = { 1, 2, 3, 4, 5 };
int[] copy = array.Skip(1).Take(3).ToArray();
copy[0] = 99;
if (array[1] != 2)
    throw new InvalidOperationException("副本不應修改來源");

Span<int> span = array.AsSpan();
Span<int> slice = span.Slice(1, 3); // 指向 [2, 3, 4]

Console.WriteLine($"原始陣列[1]: {array[1]}"); // 2

// 修改 Span 會直接影響原陣列
slice[0] = 99;
Console.WriteLine($"修改 slice[0] 為 99 後，原始陣列[1]: {array[1]}"); // 99

if (array[1] != 99) throw new InvalidOperationException("視窗應修改來源");
