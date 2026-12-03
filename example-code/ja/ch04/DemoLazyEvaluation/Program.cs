// デモ: 計算プロパティと遅延評価

// 未修正の等価性と with のキャッシュ問題（単一スレッド）
var a = new UncorrectedPoint(3, 4);
var b = new UncorrectedPoint(3, 4);
bool equalBefore = a == b;
_ = a.DistanceFromOrigin;
bool equalAfter = a == b;
var moved = a with { Y = 5 };
Console.WriteLine(
    $"未修正：読み取り前: {equalBefore}, " +
    $"読み取り後: {equalAfter}");
Console.WriteLine(
    $"新座標: ({moved.X}, {moved.Y}), " +
    $"距離: {moved.DistanceFromOrigin}");
if (!equalBefore || equalAfter || moved.DistanceFromOrigin != 5)
    throw new InvalidOperationException(
        "未修正の例の結果が予想と異なります。");

Console.WriteLine("=== 基本的な計算プロパティ ===");
var sp = new SimplePoint(3, 4);
Console.WriteLine($"SimplePoint: ({sp.X}, {sp.Y})");
Console.WriteLine($"距離: {sp.DistanceFromOrigin}");  // 毎回計算

Console.WriteLine();
Console.WriteLine("=== 遅延評価とキャッシュ ===");
var p1 = new CachedPoint(3, 4);
// 計算してキャッシュ
Console.WriteLine($"p1 DistanceFromOrigin: {p1.DistanceFromOrigin}");
// キャッシュ利用
Console.WriteLine($"p1 DistanceFromOrigin: {p1.DistanceFromOrigin}");

Console.WriteLine();
Console.WriteLine("=== with 式とキャッシュ無効化 ===");
var p2 = p1 with { Y = 5 };
Console.WriteLine($"p2: ({p2.X}, {p2.Y})");
Console.WriteLine(
    $"p2 DistanceFromOrigin: {p2.DistanceFromOrigin}");  // 再計算

Console.WriteLine();
Console.WriteLine("=== 元オブジェクトは不変 ===");
Console.WriteLine($"p1: ({p1.X}, {p1.Y})");
// 既存キャッシュ利用
Console.WriteLine($"p1 DistanceFromOrigin: {p1.DistanceFromOrigin}");

Console.WriteLine("=== キャッシュは等価性とハッシュを変えない ===");
var key = new CachedPoint(3, 4);
var samePoint = new CachedPoint(3, 4);
var points = new HashSet<CachedPoint> { key };
int hashBefore = key.GetHashCode();
_ = key.DistanceFromOrigin;
Console.WriteLine($"読み取り後も等価: {key == samePoint}");
Console.WriteLine(
    $"ハッシュは不変: {hashBefore == key.GetHashCode()}");
Console.WriteLine($"集合内で検索可能: {points.Contains(key)}");

if (p2.DistanceFromOrigin != Math.Sqrt(34) ||
    p1.DistanceFromOrigin != 5 || key != samePoint ||
    hashBefore != key.GetHashCode() || !points.Contains(key))
    throw new InvalidOperationException(
        "修正後のキャッシュの結果が予想と異なります。");

public sealed record UncorrectedPoint(double X, double Y)
{
    private double? _distanceCache;
    public double DistanceFromOrigin =>
        _distanceCache ??= Math.Sqrt(X * X + Y * Y);
}

// 基本的な計算プロパティ（アクセスごとに再計算）
public record SimplePoint(double X, double Y)
{
    public double DistanceFromOrigin => Math.Sqrt(X * X + Y * Y);
}

// 遅延評価とキャッシュ
public sealed record CachedPoint(double X, double Y)
{
    private double? _distanceCache;

    // 等価性とハッシュ コードは座標だけで決め、キャッシュを除外する。
    public bool Equals(CachedPoint? other) =>
        other is not null && X.Equals(other.X) && Y.Equals(other.Y);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    public double DistanceFromOrigin =>
        _distanceCache ??= Math.Sqrt(X * X + Y * Y);

    // カスタムコピーコンストラクター: キャッシュはコピーしない
    private CachedPoint(CachedPoint other) => (X, Y) = other;
}
