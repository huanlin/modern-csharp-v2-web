// 示範平行執行與逾時處理

Console.WriteLine("=== 平行執行與 Task 組合 ===\n");

// --------------------------------------------------------------
// 1. 循序執行 (效率較差)
// --------------------------------------------------------------
Console.WriteLine("1. 循序執行 (Sequential)");
Console.WriteLine(new string('-', 40));

var swatch = System.Diagnostics.Stopwatch.StartNew();

await DoTaskAsync("Task A", 1000);
await DoTaskAsync("Task B", 1000);

swatch.Stop();
Console.WriteLine($"循序執行總耗時: {swatch.ElapsedMilliseconds} ms");


// --------------------------------------------------------------
// 2. 平行執行 (Task.WhenAll)
// --------------------------------------------------------------
Console.WriteLine("\n2. 平行執行 (Task.WhenAll)");
Console.WriteLine(new string('-', 40));

swatch.Restart();

var t1 = DoTaskAsync("Task C", 1000);
var t2 = DoTaskAsync("Task D", 1000);

await Task.WhenAll(t1, t2);

swatch.Stop();
Console.WriteLine($"平行執行總耗時: {swatch.ElapsedMilliseconds} ms");


// 3. 停止等待不等於作業已完成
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
    throw new InvalidOperationException("逾時不應完成原作業。");

// 模擬原作業稍後失敗，並由擁有者觀察。
pendingSource.SetException(new InvalidOperationException("下載失敗"));
try { await dataTask; }
catch (InvalidOperationException ex) when (ex.Message == "下載失敗")
{
    Console.WriteLine("已觀察原作業的失敗");
}
if (await WaitForDataAsync(Task.FromResult("OK"), TimeSpan.FromSeconds(1)) != "OK")
    throw new InvalidOperationException("成功路徑錯誤");

// 4. 比較兩種完成處理策略；不假設同時完成的順序
using var cts = new CancellationTokenSource();
cts.Cancel();
Task<int>[] CreateTasks() =>
[
    Task.FromResult(10),
    Task.FromException<int>(new InvalidOperationException("測試失敗")),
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
if (count != 3) throw new InvalidOperationException("未處理全部作業");

// WhenAll：失敗優先於取消
Task all = Task.WhenAll(CreateTasks());
try { await all; }
catch
{
    if (!all.IsFaulted || all.Exception?.InnerExceptions.Count != 1)
        throw new InvalidOperationException("WhenAll 狀態錯誤");
}
if (!all.IsFaulted) throw new InvalidOperationException("WhenAll 應失敗");

async Task DoTaskAsync(string name, int delay)
{
    Console.WriteLine($"{name} 開始");
    await Task.Delay(delay);
    Console.WriteLine($"{name} 完成");
}

static async Task<string> WaitForDataAsync(
    Task<string> dataTask, TimeSpan timeout)
{
    using var timerCts = new CancellationTokenSource();
    Task timer = Task.Delay(timeout, timerCts.Token);

    Task winner = await Task.WhenAny(dataTask, timer);
    if (winner == timer)
        throw new TimeoutException("等待逾時");

    timerCts.Cancel(); // 已取得 dataTask，取消不再需要的計時器
    return await dataTask; // 取得結果或傳遞作業的例外
}

static async Task ReportAsync(Task<int> task)
{
    try
    {
        Console.WriteLine($"結果：{await task}");
    }
    catch (OperationCanceledException) when (task.IsCanceled)
    {
        Console.WriteLine("作業已取消");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"作業失敗：{ex.Message}");
    }
}
