// 示範 defensive copy：readonly 方法呼叫非 readonly 方法

var point = new Point { X = 3, Y = 4 };
point.PrintInfo();

struct Point
{
    public int X;
    public int Y;

    public readonly void PrintInfo()
    {
        Console.WriteLine($"Point: ({X}, {Y})");
        // 刻意保留防禦性複製，僅在這一行抑制教學用警告。
        // 移除下列 pragma 指示詞，即可觀察 CS8656。
#pragma warning disable CS8656
        LogState();
#pragma warning restore CS8656
    }

    private void LogState()
    {
        Console.WriteLine($"Current state: X={X}, Y={Y}");
    }
}
