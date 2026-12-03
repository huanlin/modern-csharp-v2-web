using System.Runtime.InteropServices;

Console.WriteLine("=== C# 15 メモリ安全性の構文 ===");

if (ReadLegacy() != 42 || ReadModern() != 42)
    throw new InvalidOperationException(
        "ポインターの読み取り結果が一致しません");

int* buffer = stackalloc int[3];
unsafe
{
    buffer[0] = 10;
    buffer[1] = 20;
    buffer[2] = 30;
}

int sum = unsafe(buffer[0] + buffer[1] + buffer[2]);
Console.WriteLine("ポインター バッファーの合計: " + sum);
Console.WriteLine("sizeof(decimal): " + sizeof(decimal));

NumberBits bits = new() { AsInt = 0x3F800000 };
Console.WriteLine(
    "明示的レイアウトのフィールドを float で表示: " + bits.AsFloat);

// シグネチャにポインターがなくても unsafe 契約が適用される。
Console.WriteLine(
    "ネイティブ操作の結果: " + unsafe(NativeOperations.ReadValue()));

static int ReadLegacy()
{
    int value = 42;
    unsafe
    {
        int* address = &value;
        return *address;
    }
}

static int ReadModern()
{
    int value = 42;
    int* address = &value;
    return unsafe(*address);
}

public static class NativeOperations
{
    public static unsafe int ReadValue()
    {
        unsafe
        {
            int value = 42;
            return *(&value);
        }
    }
}

[StructLayout(LayoutKind.Explicit)]
public struct NumberBits
{
    [FieldOffset(0)]
    public safe int AsInt;

    [FieldOffset(0)]
    public safe float AsFloat;
}
