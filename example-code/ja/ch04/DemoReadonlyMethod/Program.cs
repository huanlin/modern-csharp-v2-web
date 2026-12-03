// デモ: readonly メソッドが non-readonly メソッドを呼び出すときの
// defensive copy

var point = new Point { X = 3, Y = 4 };
point.PrintInfo();

struct Point
{
    public int X;
    public int Y;

    public readonly void PrintInfo()
    {
        Console.WriteLine($"点: ({X}, {Y})");
        // pragma を外すと CS8656 を確認できる。
#pragma warning disable CS8656
        LogState();
#pragma warning restore CS8656
    }

    private void LogState()
    {
        Console.WriteLine($"現在の状態: X={X}, Y={Y}");
    }
}
