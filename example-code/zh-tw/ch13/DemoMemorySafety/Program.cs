using System.Runtime.InteropServices;

Console.WriteLine("=== C# 15 記憶體安全語法 ===");

if (ReadLegacy() != 42 || ReadModern() != 42)
    throw new InvalidOperationException("兩種指標讀取方式結果不同");

int* buffer = stackalloc int[3];
unsafe
{
    buffer[0] = 10;
    buffer[1] = 20;
    buffer[2] = 30;
}

int sum = unsafe(buffer[0] + buffer[1] + buffer[2]);
Console.WriteLine("指標緩衝區總和：" + sum);
Console.WriteLine("sizeof(decimal)：" + sizeof(decimal));

NumberBits bits = new() { AsInt = 0x3F800000 };
Console.WriteLine("以 float 顯示明確配置欄位：" + bits.AsFloat);

// 方法簽章沒有指標，unsafe 契約仍要求呼叫端表明安全邊界。
Console.WriteLine("原生操作結果：" + unsafe(NativeOperations.ReadValue()));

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
