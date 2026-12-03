// 示範計算屬性與延遲求值

Console.WriteLine("=== 基本計算屬性 ===");
var sp = new SimplePoint(3, 4);
Console.WriteLine($"SimplePoint: ({sp.X}, {sp.Y})");
Console.WriteLine($"Distance: {sp.DistanceFromOrigin}");  // 每次都計算

Console.WriteLine();
Console.WriteLine("=== 延遲求值與快取 ===");
var p1 = new CachedPoint(3, 4);
Console.WriteLine($"p1 DistanceFromOrigin: {p1.DistanceFromOrigin}");  // 計算並快取
Console.WriteLine($"p1 DistanceFromOrigin: {p1.DistanceFromOrigin}");  // 使用快取

Console.WriteLine();
Console.WriteLine("=== with 表達式與快取失效 ===");
var p2 = p1 with { Y = 5 };
Console.WriteLine($"p2: ({p2.X}, {p2.Y})");
Console.WriteLine($"p2 DistanceFromOrigin: {p2.DistanceFromOrigin}");  // 重新計算

Console.WriteLine();
Console.WriteLine("=== 原始物件不變 ===");
Console.WriteLine($"p1: ({p1.X}, {p1.Y})");
Console.WriteLine($"p1 DistanceFromOrigin: {p1.DistanceFromOrigin}");  // 仍使用快取

Console.WriteLine();
Console.WriteLine("=== 快取不影響相等性與雜湊碼 ===");
var key = new CachedPoint(3, 4);
var samePoint = new CachedPoint(3, 4);
var points = new HashSet<CachedPoint> { key };
int hashBefore = key.GetHashCode();
_ = key.DistanceFromOrigin;
Console.WriteLine($"讀取快取後仍相等：{key == samePoint}"); // True
Console.WriteLine($"雜湊碼保持不變：{hashBefore == key.GetHashCode()}"); // True
Console.WriteLine($"集合仍找得到物件：{points.Contains(key)}"); // True

// 觀察未修正的 record 相等性及 with 快取問題（單執行緒）。
var a = new UncorrectedPoint(3, 4);
var b = new UncorrectedPoint(3, 4);
bool equalBefore = a == b;
_ = a.DistanceFromOrigin;
bool equalAfter = a == b;
var moved = a with { Y = 5 };
Console.WriteLine($"未修正：讀取快取前相等：{equalBefore}，之後：{equalAfter}");
Console.WriteLine($"未修正：新座標 ({moved.X}, {moved.Y})，距離：{moved.DistanceFromOrigin}");
if (!equalBefore || equalAfter || moved.DistanceFromOrigin != 5)
    throw new InvalidOperationException("未修正範例的結果不符預期。");

if (p2.DistanceFromOrigin != Math.Sqrt(34) || p1.DistanceFromOrigin != 5 ||
    key != samePoint || hashBefore != key.GetHashCode() || !points.Contains(key))
    throw new InvalidOperationException("修正後的快取行為不符預期。");

public sealed record UncorrectedPoint(double X, double Y)
{
    private double? _distanceCache;
    public double DistanceFromOrigin =>
        _distanceCache ??= Math.Sqrt(X * X + Y * Y);
}

// 基本的計算屬性（每次存取都重新計算）
public record SimplePoint(double X, double Y)
{
    public double DistanceFromOrigin => Math.Sqrt(X * X + Y * Y);
}

// 延遲求值與快取
public sealed record CachedPoint(double X, double Y)
{
    private double? _distanceCache;

    public double DistanceFromOrigin => _distanceCache ??= Math.Sqrt(X * X + Y * Y);

    // 相等性與雜湊碼只依據座標，不比較私有快取。
    public bool Equals(CachedPoint? other) =>
        other is not null && X.Equals(other.X) && Y.Equals(other.Y);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    // 自訂複製建構式，不複製快取
    private CachedPoint(CachedPoint other) => (X, Y) = other;
}
