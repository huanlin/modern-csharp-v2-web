using System.Runtime.CompilerServices;
using System.Diagnostics;

int cleanupCount = 0;
var clock = Stopwatch.StartNew();
var batch = await GetBatchAsync();
Console.WriteLine($"整批收到：{clock.ElapsedMilliseconds} ms");
clock.Restart();
var values = new List<int>();
await foreach (int number in GenerateSequenceAsync())
{
    values.Add(number);
    Console.WriteLine($"收到 {number}：{clock.ElapsedMilliseconds} ms");
}
if (!values.SequenceEqual(batch) || cleanupCount != 1)
    throw new InvalidOperationException("完整列舉結果錯誤");

await foreach (int number in GenerateSequenceAsync()) { break; }
if (cleanupCount != 2) throw new InvalidOperationException("break 後未清理");

using var cts = new CancellationTokenSource();
bool canceled = false;
try
{
    await foreach (int n in GenerateSequenceAsync().WithCancellation(cts.Token))
        cts.Cancel(); // 首筆之後取消，不依賴計時精度
}
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{
    canceled = true;
}
if (!canceled || cleanupCount != 3)
    throw new InvalidOperationException("取消或清理結果錯誤");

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
        Console.WriteLine("列舉結束，清理來源");
    }
}
