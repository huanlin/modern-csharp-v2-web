// Demo: Immutable Collections
using System.Collections.Immutable;

Console.WriteLine(
    "=== Read-only view of a mutable collection ===");
List<int> mutable = [1, 2, 3];
IReadOnlyList<int> readOnlyView = mutable;
mutable.Add(4);
Console.WriteLine(
    $"Read-only view sees the added element: {readOnlyView.Count}"); // 4

Console.WriteLine("=== ImmutableList Basic Usage ===");
var list1 = ImmutableList.Create(1, 2, 3);
var list2 = list1.Add(4);

Console.WriteLine($"list1: {string.Join(", ", list1)}");  // 1, 2, 3 (unchanged)
Console.WriteLine($"list2: {string.Join(", ", list2)}");  // 1, 2, 3, 4 (new)

Console.WriteLine();
Console.WriteLine("=== Builder Pattern (Performance Optimization) ===");
var builder = ImmutableList.CreateBuilder<int>();
for (int i = 1; i <= 5; i++)
{
    builder.Add(i * 10);
}
var list3 = builder.ToImmutable();
Console.WriteLine($"list3: {string.Join(", ", list3)}");
builder.Add(60);
if (readOnlyView.Count != 4 || list1.Count != 3 ||
    list2.Count != 4 || list3.Count != 5 || builder.Count != 6)
    throw new InvalidOperationException(
        "Unexpected collection version behavior.");

Console.WriteLine();
Console.WriteLine("=== ImmutableArray vs ImmutableList ===");
var array1 = ImmutableArray.Create(1, 2, 3);
var array2 = array1.Add(4);

Console.WriteLine($"array1: {string.Join(", ", array1)}");
Console.WriteLine($"array2: {string.Join(", ", array2)}");

Console.WriteLine();
Console.WriteLine("=== Performance Characteristics ===");
Console.WriteLine("ImmutableArray: O(1) indexed read, O(N) write");
Console.WriteLine("ImmutableList:  updates are typically O(log N); read cost depends on the operation");
Console.WriteLine("Selection Hint: Use ImmutableArray for frequent reads, ImmutableList for frequent updates.");

Console.WriteLine();
Console.WriteLine("=== ImmutableDictionary Demo ===");
var dict1 = ImmutableDictionary<string, int>.Empty
    .Add("Alice", 30)
    .Add("Bob", 25);
var dict2 = dict1.SetItem("Alice", 31);

Console.WriteLine($"dict1[Alice]: {dict1["Alice"]}");  // 30
Console.WriteLine($"dict2[Alice]: {dict2["Alice"]}");  // 31
