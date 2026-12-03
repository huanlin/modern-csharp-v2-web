// Demonstrate concurrent operations and timeout handling

Console.WriteLine("=== Concurrency and Task composition ===\n");

// --------------------------------------------------------------
// 1. Sequential execution
// --------------------------------------------------------------
Console.WriteLine("1. Sequential execution");
Console.WriteLine(new string('-', 40));

var swatch = System.Diagnostics.Stopwatch.StartNew();

await DoTaskAsync("Task A", 1000);
await DoTaskAsync("Task B", 1000);

swatch.Stop();
Console.WriteLine($"Sequential elapsed time: {swatch.ElapsedMilliseconds} ms");


// --------------------------------------------------------------
// 2. Concurrent execution (Task.WhenAll)
// --------------------------------------------------------------
Console.WriteLine("\n2. Concurrent execution (Task.WhenAll)");
Console.WriteLine(new string('-', 40));

swatch.Restart();

var t1 = DoTaskAsync("Task C", 1000);
var t2 = DoTaskAsync("Task D", 1000);

await Task.WhenAll(t1, t2);

swatch.Stop();
Console.WriteLine($"Concurrent elapsed time: {swatch.ElapsedMilliseconds} ms");


// 3. Stopping a wait does not complete the operation
var pendingSource = new TaskCompletionSource<string>(
    TaskCreationOptions.RunContinuationsAsynchronously);
Task<string> dataTask = pendingSource.Task;
bool timedOut = false;
try
{
    await WaitForDataAsync(dataTask, TimeSpan.Zero);
}
catch (TimeoutException)
{
    timedOut = true;
}
if (!timedOut || dataTask.IsCompleted)
    throw new InvalidOperationException("Timeout must not complete the original operation.");

// Simulate and observe a later operation failure.
pendingSource.SetException(new InvalidOperationException("Download failed"));
try { await dataTask; }
catch (InvalidOperationException ex) when (ex.Message == "Download failed")
{
    Console.WriteLine("Original operation failure observed");
}
if (await WaitForDataAsync(Task.FromResult("OK"), TimeSpan.FromSeconds(1)) != "OK")
    throw new InvalidOperationException("Unexpected success path");

// 4. Compare completion strategies without assuming tie order
using var cts = new CancellationTokenSource();
cts.Cancel();
Task<int>[] CreateTasks() =>
[
    Task.FromResult(10),
    Task.FromException<int>(new InvalidOperationException("Test failure")),
    Task.FromCanceled<int>(cts.Token)
];

var remaining = new List<Task<int>>(CreateTasks());
while (remaining.Count > 0)
{
    Task<int> done = await Task.WhenAny(remaining);
    remaining.Remove(done);
    await ReportAsync(done);
}

int count = 0;
await foreach (Task<int> done in Task.WhenEach(CreateTasks()))
{
    await ReportAsync(done);
    count++;
}
if (count != 3) throw new InvalidOperationException("Not all operations were processed");

// WhenAll: Fault takes precedence over cancellation
Task all = Task.WhenAll(CreateTasks());
try { await all; }
catch
{
    if (!all.IsFaulted || all.Exception?.InnerExceptions.Count != 1)
        throw new InvalidOperationException("Unexpected WhenAll state");
}
if (!all.IsFaulted) throw new InvalidOperationException("WhenAll should be faulted");

async Task DoTaskAsync(string name, int delay)
{
    Console.WriteLine($"{name} started");
    await Task.Delay(delay);
    Console.WriteLine($"{name} completed");
}

static async Task<string> WaitForDataAsync(
    Task<string> dataTask, TimeSpan timeout)
{
    using var timerCts = new CancellationTokenSource();
    Task timer = Task.Delay(timeout, timerCts.Token);

    Task winner = await Task.WhenAny(dataTask, timer);
    if (winner == timer)
        throw new TimeoutException("Wait timed out");

    timerCts.Cancel(); // Cancel the timer after dataTask completes
    return await dataTask; // Get result or propagate failure
}

static async Task ReportAsync(Task<int> task)
{
    try
    {
        Console.WriteLine($"Result: {await task}");
    }
    catch (OperationCanceledException) when (task.IsCanceled)
    {
        Console.WriteLine("Operation canceled");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Operation failed: {ex.Message}");
    }
}
