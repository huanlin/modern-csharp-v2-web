// 觀察實際投影值、重複列舉及具體化
List<int> numbers = [1, 2, 3];
int calls = 0;
var query = numbers.Select(n =>
{
    calls++;  // 只用於觀察執行次數
    return n * 10;
});

foreach (int value in query)
    Console.Write($"{value} ");
Console.WriteLine($"｜計算次數：{calls}");

numbers.Add(4);

foreach (int value in query)
    Console.Write($"{value} ");
Console.WriteLine($"｜計算次數：{calls}");
if (calls != 7)
    throw new InvalidOperationException("重複列舉結果不符預期。");

var results = query.ToList();
numbers.Add(5);

foreach (int value in results)
    Console.Write($"{value} ");
Console.WriteLine($"｜計算次數：{calls}");
if (calls != 11 || !results.SequenceEqual(new[] { 10, 20, 30, 40 }))
    throw new InvalidOperationException("具體化結果不符預期。");

// Count 可能直接取得數量；不假設 selector 一定執行。
int beforeCount = calls;
Console.WriteLine($"Count：{query.Count()}，額外計算次數：{calls - beforeCount}");
