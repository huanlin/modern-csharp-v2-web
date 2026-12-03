using System.Runtime.CompilerServices;
using System.Diagnostics;

int cleanupCount = 0;
var clock = Stopwatch.StartNew();
var batch = await GetBatchAsync();
Console.WriteLine($"一括受信: {clock.ElapsedMilliseconds} ms");
clock.Restart();
var values = new List<int>();
await foreach (int number in GenerateSequenceAsync())
{
    values.Add(number);
    Console.WriteLine(
        $"{number} を受信: {clock.ElapsedMilliseconds} ms");
}
if (!values.SequenceEqual(batch) || cleanupCount != 1)
    throw new InvalidOperationException(
        "全列挙の結果が予想と異なります");

await foreach (int number in GenerateSequenceAsync()) { break; }
if (cleanupCount != 2) throw new InvalidOperationException(
        "break 後にクリーンアップされませんでした");

using var cts = new CancellationTokenSource();
bool canceled = false;
try
{
    await foreach (
        int n in GenerateSequenceAsync().WithCancellation(cts.Token))
        cts.Cancel(
            );  // 最初の要素の後でキャンセルし、時間に依存しない
}
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{
    canceled = true;
}
if (!canceled || cleanupCount != 3)
    throw new InvalidOperationException(
        "キャンセルまたはクリーンアップの結果が予想と異なります");

static async Task<List<int>> GetBatchAsync()
{
    var result = new List<int>();
    for (int i = 0; i < 5; i++)
    {
        await Task.Delay(100);
        result.Add(i);
    }
    return result;
}

async IAsyncEnumerable<int> GenerateSequenceAsync(
    [EnumeratorCancellation] CancellationToken token = default)
{
    try
    {
        for (int i = 0; i < 5; i++)
        {
            await Task.Delay(100, token);
            yield return i;
        }
    }
    finally
    {
        cleanupCount++;
        Console.WriteLine("列挙終了、入力をクリーンアップ");
    }
}
