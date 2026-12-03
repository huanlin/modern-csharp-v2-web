// デモ: Immutable Collections
using System.Collections.Immutable;

Console.WriteLine(
    "=== 読み取り専用インターフェイスと可変コレクション ===");
List<int> mutable = [1, 2, 3];
IReadOnlyList<int> readOnlyView = mutable;
mutable.Add(4);
Console.WriteLine(
    $"読み取り専用ビューの要素数: {readOnlyView.Count}"); // 4

Console.WriteLine("=== ImmutableList の基本 ===");
var list1 = ImmutableList.Create(1, 2, 3);
var list2 = list1.Add(4);

Console.WriteLine(
    $"list1: {string.Join(", ", list1)}");  // 1, 2, 3（不変）
Console.WriteLine(
    $"list2: {string.Join(", ", list2)}");  // 1, 2, 3, 4（新規）

Console.WriteLine();
Console.WriteLine("=== Builder パターン（性能最適化） ===");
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
        "コレクションの結果が予想と異なります。");

Console.WriteLine();
Console.WriteLine("=== ImmutableArray と ImmutableList ===");
var array1 = ImmutableArray.Create(1, 2, 3);
var array2 = array1.Add(4);

Console.WriteLine($"array1: {string.Join(", ", array1)}");
Console.WriteLine($"array2: {string.Join(", ", array2)}");

Console.WriteLine();
Console.WriteLine("=== 性能特性 ===");
Console.WriteLine(
    "ImmutableArray: インデックス読み取り O(1), 書き込み O(N)");
Console.WriteLine("ImmutableList:  更新は通常 O(log N)、読み取りコストは操作によって異なる");
Console.WriteLine("目安: 読み取り中心なら ImmutableArray、更新が多いなら ImmutableList");

Console.WriteLine();
Console.WriteLine("=== ImmutableDictionary の例 ===");
var dict1 = ImmutableDictionary<string, int>.Empty
    .Add("Alice", 30)
    .Add("Bob", 25);
var dict2 = dict1.SetItem("Alice", 31);

Console.WriteLine($"dict1[Alice]: {dict1["Alice"]}");  // 30
Console.WriteLine($"dict2[Alice]: {dict2["Alice"]}");  // 31
