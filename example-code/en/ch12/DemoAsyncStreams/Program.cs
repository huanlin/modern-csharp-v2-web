using System.Runtime.CompilerServices;
using System.Diagnostics;

int cleanupCount = 0;
var clock = Stopwatch.StartNew();
var batch = await GetBatchAsync();
Console.WriteLine($"Batch received: {clock.ElapsedMilliseconds} ms");
clock.Restart();
var values = new List<int>();
await foreach (int number in GenerateSequenceAsync())
{
    values.Add(number);
    Console.WriteLine($"Received {number}: {clock.ElapsedMilliseconds} ms");
}
if (!values.SequenceEqual(batch) || cleanupCount != 1)
    throw new InvalidOperationException("Unexpected full enumeration result");

await foreach (int number in GenerateSequenceAsync()) { break; }
if (cleanupCount != 2) throw new InvalidOperationException("Missing cleanup after break");

using var cts = new CancellationTokenSource();
bool canceled = false;
try
{
    await foreach (int n in GenerateSequenceAsync().WithCancellation(cts.Token))
        cts.Cancel(); // Cancel after the first item; no timer dependency
}
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{
    canceled = true;
}
if (!canceled || cleanupCount != 3)
    throw new InvalidOperationException("Unexpected cancellation or cleanup result");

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
        Console.WriteLine("Enumeration ended; clean up source");
    }
}
