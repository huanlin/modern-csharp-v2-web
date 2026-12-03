// 射影値、再列挙、実体化を観察する
List<int> numbers = [1, 2, 3];
int calls = 0;
var query = numbers.Select(n =>
{
    calls++;  // 実行回数の観察用
    return n * 10;
});

foreach (int value in query)
    Console.Write($"{value} ");
Console.WriteLine($"｜計算回数: {calls}");

numbers.Add(4);

foreach (int value in query)
    Console.Write($"{value} ");
Console.WriteLine($"｜計算回数: {calls}");
if (calls != 7)
    throw new InvalidOperationException(
        "再列挙の結果が予想と異なります。");

var results = query.ToList();
numbers.Add(5);

foreach (int value in results)
    Console.Write($"{value} ");
Console.WriteLine($"｜計算回数: {calls}");
if (calls != 11 || !results.SequenceEqual(new[] { 10, 20, 30, 40 }))
    throw new InvalidOperationException(
        "実体化の結果が予想と異なります。");

// Count は件数を直接取得する場合があり、
// セレクターの実行は保証されない。
int beforeCount = calls;
Console.WriteLine(
    $"Count: {query.Count()}、追加の計算回数: {calls - beforeCount}");
