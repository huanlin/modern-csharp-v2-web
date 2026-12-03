// 示範不可變集合（Immutable Collections）
using System.Collections.Immutable;

Console.WriteLine("=== 唯讀介面與底層可變集合 ===");
List<int> mutable = [1, 2, 3];
IReadOnlyList<int> readOnlyView = mutable;
mutable.Add(4);
Console.WriteLine($"唯讀介面仍看到新增元素：{readOnlyView.Count}"); // 4

Console.WriteLine("=== ImmutableList 基本用法 ===");
var list1 = ImmutableList.Create(1, 2, 3);
var list2 = list1.Add(4);

Console.WriteLine($"list1: {string.Join(", ", list1)}");  // 1, 2, 3 (不變)
Console.WriteLine($"list2: {string.Join(", ", list2)}");  // 1, 2, 3, 4 (新的)

Console.WriteLine();
Console.WriteLine("=== Builder 模式（效能優化）===");
var builder = ImmutableList.CreateBuilder<int>();
for (int i = 1; i <= 5; i++)
{
    builder.Add(i * 10);
}
var list3 = builder.ToImmutable();
Console.WriteLine($"list3: {string.Join(", ", list3)}");
builder.Add(60);
if (readOnlyView.Count != 4 || list1.Count != 3 || list2.Count != 4 ||
    list3.Count != 5 || builder.Count != 6)
    throw new InvalidOperationException("集合版本的行為不符預期。");

Console.WriteLine();
Console.WriteLine("=== ImmutableArray vs ImmutableList ===");
var array1 = ImmutableArray.Create(1, 2, 3);
var array2 = array1.Add(4);

Console.WriteLine($"array1: {string.Join(", ", array1)}");
Console.WriteLine($"array2: {string.Join(", ", array2)}");

Console.WriteLine();
Console.WriteLine("=== 效能特性說明 ===");
Console.WriteLine("ImmutableArray: 依索引讀取 O(1), 修改 O(N)");
Console.WriteLine("ImmutableList:  更新通常為 O(log N), 讀取成本視操作而定");
Console.WriteLine("選擇建議: 讀多寫少用 ImmutableArray, 頻繁修改用 ImmutableList");

Console.WriteLine();
Console.WriteLine("=== ImmutableDictionary 示範 ===");
var dict1 = ImmutableDictionary<string, int>.Empty
    .Add("Alice", 30)
    .Add("Bob", 25);
var dict2 = dict1.SetItem("Alice", 31);

Console.WriteLine($"dict1[Alice]: {dict1["Alice"]}");  // 30
Console.WriteLine($"dict2[Alice]: {dict2["Alice"]}");  // 31
