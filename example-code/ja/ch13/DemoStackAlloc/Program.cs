// stackalloc とコレクション式の例
using System.Runtime.InteropServices;

Console.WriteLine("=== stackalloc とコレクション式 ===\n");

// --------------------------------------------------------------
// 1. stackalloc の基本
// --------------------------------------------------------------
Console.WriteLine("1. stackalloc 配列の割り当て");
Console.WriteLine(new string('-', 40));

// 従来の構文 (C# 7.2+)
Span<int> numbers = stackalloc int[] { 1, 2, 3, 4, 5 };
Console.WriteLine($"Numbers[0]: {numbers[0]}");

// 変更
numbers[0] = 99;
Console.WriteLine($"変更後の Numbers[0]: {numbers[0]}");

// --------------------------------------------------------------
// 2. コレクション式（C# 12）
// --------------------------------------------------------------
Console.WriteLine("\n2. Collection Expressions (C# 12)");
Console.WriteLine(new string('-', 40));

// 簡潔な構文だが どのようなコードへ変換されるかはコンパイラの実装による。
// 明示的な stackalloc と同じだという保証はない。
Span<int> data = [10, 20, 30, 40, 50];

Console.WriteLine($"Data[0]: {data[0]}");

// --------------------------------------------------------------
// 3. ループ初期化
// --------------------------------------------------------------
Console.WriteLine("\n3. 動的初期化 (ループ)");
Console.WriteLine(new string('-', 40));

// 小さな作業領域のみ
int length = 5;
Span<int> buffer = stackalloc int[length];

for (int i = 0; i < length; i++)
{
    buffer[i] = i * i;
}

Console.WriteLine($"Buffer: [{string.Join(", ", buffer.ToArray())}]");

// --------------------------------------------------------------
// 4. ネイティブ メモリ相互運用 (発展)
// --------------------------------------------------------------
Console.WriteLine("\n4. ネイティブ メモリ (unsafe)");
Console.WriteLine(new string('-', 40));

// ポインター操作に unsafe ブロックを使うには、
//  .csproj に設定する <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
unsafe
{
    // ポインターが必要な場合。通常は Span で十分。
    int* ptr = stackalloc int[3];
    ptr[0] = 100;
    ptr[1] = 200;
    ptr[2] = 300;
    
    Console.WriteLine($"Pointer[1]: {ptr[1]}");
}

if (SumSquares(0) != 0 || SumSquares(5) != 30 ||
    SumSquares(129) != 707264)
    throw new InvalidOperationException(
        "作業領域の結果が予想と異なります");

Console.WriteLine("\n=== 例の終了 ===");

static int SumSquares(int size)
{
    ArgumentOutOfRangeException.ThrowIfNegative(size);

    // 例のしきい値であり、普遍的な安全上限ではない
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
