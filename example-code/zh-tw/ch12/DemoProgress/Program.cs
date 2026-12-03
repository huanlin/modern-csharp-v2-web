// 示範進度報告 (IProgress<T>)

Console.WriteLine("=== 進度報告機制 ===\n");

// 建立 Progress<T> 物件，並定義當進度更新時要執行的 Callback
// 在 UI 執行緒建構時，Progress 會捕獲 UI context；Console 預設沒有。
var progress = new Progress<int>(percent => 
{
    Console.Write($"\r目前進度: {percent}%   "); // \r 回到行首覆蓋輸出
});

Console.WriteLine("開始執行...");

await ProcessAsync(progress);

Console.WriteLine("\n\n作業完成（已排程的通知可能仍未執行）！");

// ============================================================
// 模擬長時間工作
// ============================================================

async Task ProcessAsync(IProgress<int> progress)
{
    // 模擬 CPU 密集工作丟到背景
    await Task.Run(() =>
    {
        for (int i = 0; i <= 100; i += 10)
        {
            // 回報進度
            // 如果 progress 為 null，這行就不會執行 (安全)
            progress?.Report(i);
            
            // 模擬工作耗時
            Thread.Sleep(500);
        }
    });
}
