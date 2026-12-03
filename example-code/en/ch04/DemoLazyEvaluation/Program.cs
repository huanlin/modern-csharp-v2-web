// Demo: Computed Properties and Lazy Evaluation

// Observe the equality and cache-copying problems with the uncorrected record (single thread).
var a = new UncorrectedPoint(3, 4);
var b = new UncorrectedPoint(3, 4);
bool equalBefore = a == b;
_ = a.DistanceFromOrigin;
bool equalAfter = a == b;
var moved = a with { Y = 5 };
Console.WriteLine(
    $"Uncorrected: equal before: {equalBefore}, " +
    $"after: {equalAfter}");
Console.WriteLine(
    $"New coordinates: ({moved.X}, {moved.Y}), " +
    $"distance: {moved.DistanceFromOrigin}");
if (!equalBefore || equalAfter || moved.DistanceFromOrigin != 5)
    throw new InvalidOperationException(
        "Unexpected uncorrected results.");

Console.WriteLine("=== Basic Computed Property ===");
var sp = new SimplePoint(3, 4);
Console.WriteLine($"SimplePoint: ({sp.X}, {sp.Y})");
Console.WriteLine($"Distance: {sp.DistanceFromOrigin}");  // Calculated every time

Console.WriteLine();
Console.WriteLine("=== Lazy Evaluation and Caching ===");
var p1 = new CachedPoint(3, 4);
Console.WriteLine($"p1 DistanceFromOrigin: {p1.DistanceFromOrigin}");  // Calculates and caches
Console.WriteLine($"p1 DistanceFromOrigin: {p1.DistanceFromOrigin}");  // Uses cache

Console.WriteLine();
Console.WriteLine("=== with Expression and Cache Invalidation ===");
var p2 = p1 with { Y = 5 };
Console.WriteLine($"p2: ({p2.X}, {p2.Y})");
Console.WriteLine($"p2 DistanceFromOrigin: {p2.DistanceFromOrigin}");  // Recalculates

Console.WriteLine();
Console.WriteLine("=== Original Object Remains Unchanged ===");
Console.WriteLine($"p1: ({p1.X}, {p1.Y})");
Console.WriteLine($"p1 DistanceFromOrigin: {p1.DistanceFromOrigin}");  // Still uses cache

Console.WriteLine("=== Cache does not affect equality or hashing ===");
var key = new CachedPoint(3, 4);
var samePoint = new CachedPoint(3, 4);
var points = new HashSet<CachedPoint> { key };
int hashBefore = key.GetHashCode();
_ = key.DistanceFromOrigin;
Console.WriteLine($"Still equal: {key == samePoint}");
Console.WriteLine($"Hash unchanged: {hashBefore == key.GetHashCode()}");
Console.WriteLine($"Still found: {points.Contains(key)}");

if (p2.DistanceFromOrigin != Math.Sqrt(34) ||
    p1.DistanceFromOrigin != 5 || key != samePoint ||
    hashBefore != key.GetHashCode() || !points.Contains(key))
    throw new InvalidOperationException(
        "Unexpected corrected cache behavior.");

public sealed record UncorrectedPoint(double X, double Y)
{
    private double? _distanceCache;
    public double DistanceFromOrigin =>
        _distanceCache ??= Math.Sqrt(X * X + Y * Y);
}

// Basic computed property (recalculates on every access)
public record SimplePoint(double X, double Y)
{
    public double DistanceFromOrigin => Math.Sqrt(X * X + Y * Y);
}

// Lazy evaluation and caching
public sealed record CachedPoint(double X, double Y)
{
    private double? _distanceCache;

    // Equality and hashing depend on coordinates, not the private cache.
    public bool Equals(CachedPoint? other) =>
        other is not null && X.Equals(other.X) && Y.Equals(other.Y);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    public double DistanceFromOrigin => _distanceCache ??= Math.Sqrt(X * X + Y * Y);

    // Custom copy constructor: does not copy the cache
    private CachedPoint(CachedPoint other) => (X, Y) = other;
}
