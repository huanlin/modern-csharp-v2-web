// 並行実行とタイムアウト処理の例

Console.WriteLine("=== 並行実行と Task の合成 ===\n");

// --------------------------------------------------------------
// 1. 逐次実行
// --------------------------------------------------------------
Console.WriteLine("1. 逐次実行");
Console.WriteLine(new string('-', 40));

var swatch = System.Diagnostics.Stopwatch.StartNew();

await DoTaskAsync("Task A", 1000);
await DoTaskAsync("Task B", 1000);

swatch.Stop();
Console.WriteLine($"逐次実行時間: {swatch.ElapsedMilliseconds} ms");


// --------------------------------------------------------------
// 2. 並行実行 (Task.WhenAll)
// --------------------------------------------------------------
Console.WriteLine("\n2. 並行実行 (Task.WhenAll)");
Console.WriteLine(new string('-', 40));

swatch.Restart();

var t1 = DoTaskAsync("Task C", 1000);
var t2 = DoTaskAsync("Task D", 1000);

await Task.WhenAll(t1, t2);

swatch.Stop();
Console.WriteLine($"並行実行時間: {swatch.ElapsedMilliseconds} ms");


// 3. 待機をやめても操作は完了しない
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
    throw new InvalidOperationException(
        "タイムアウトで元の操作が完了してはいけません。");

// 後で失敗する操作を模擬し、所有者が確認する。
pendingSource.SetException(
    new InvalidOperationException("ダウンロード失敗"));
try { await dataTask; }
catch (InvalidOperationException ex) when (
    ex.Message == "ダウンロード失敗")
{
    Console.WriteLine("元の操作の失敗を確認");
}
if (await WaitForDataAsync(Task.FromResult("OK"),
    TimeSpan.FromSeconds(1)) != "OK")
    throw new InvalidOperationException(
        "成功経路が予想と異なります");

// 4. 完了処理の比較。同時完了時の順序には依存しない
using var cts = new CancellationTokenSource();
cts.Cancel();
Task<int>[] CreateTasks() =>
[
    Task.FromResult(10),
    Task.FromException<int>(
        new InvalidOperationException("テスト失敗")),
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
if (count != 3) throw new InvalidOperationException(
        "全操作が処理されませんでした");

// WhenAll：失敗はキャンセルより優先
Task all = Task.WhenAll(CreateTasks());
try { await all; }
catch
{
    if (!all.IsFaulted || all.Exception?.InnerExceptions.Count != 1)
        throw new InvalidOperationException(
        "WhenAll の状態が予想と異なります");
}
if (!all.IsFaulted) throw new InvalidOperationException(
        "WhenAll は失敗するはずです");

async Task DoTaskAsync(string name, int delay)
{
    Console.WriteLine($"{name} 開始");
    await Task.Delay(delay);
    Console.WriteLine($"{name} 完了");
}

static async Task<string> WaitForDataAsync(
    Task<string> dataTask, TimeSpan timeout)
{
    using var timerCts = new CancellationTokenSource();
    Task timer = Task.Delay(timeout, timerCts.Token);

    Task winner = await Task.WhenAny(dataTask, timer);
    if (winner == timer)
        throw new TimeoutException("待機がタイムアウト");

    timerCts.Cancel(); // dataTask が完了したのでタイマーをキャンセル
    return await dataTask; // 結果を取得するか例外を伝播
}

static async Task ReportAsync(Task<int> task)
{
    try
    {
        Console.WriteLine($"結果: {await task}");
    }
    catch (OperationCanceledException) when (task.IsCanceled)
    {
        Console.WriteLine("操作をキャンセル");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"操作失敗: {ex.Message}");
    }
}
