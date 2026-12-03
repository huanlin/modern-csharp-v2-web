// デモ: 進捗報告（IProgress<T>）

Console.WriteLine("=== 進捗報告の仕組み ===\n");

// Progress<T> を作成し、進捗更新時のコールバックを定義
// UI スレッドで作成すると UI コンテキストを捕捉します。
var progress = new Progress<int>(percent => 
{
    Console.Write(
        $"\r現在の進捗: {percent}%   ");  // \r で行頭に戻り上書き表示
});

Console.WriteLine("実行開始...");

await ProcessAsync(progress);

Console.WriteLine(
    "\n\n操作完了（未実行の通知が残る場合があります）!");

// ============================================================
// 長時間処理のシミュレーション
// ============================================================

async Task ProcessAsync(IProgress<int> progress)
{
    // CPU 負荷の高い処理をバックグラウンドへオフロード
    await Task.Run(() =>
    {
        for (int i = 0; i <= 100; i += 10)
        {
            // 進捗を報告
            // progress が null の場合、Report は呼び出されない
            progress?.Report(i);
            
            // 処理時間をシミュレーション
            Thread.Sleep(500);
        }
    });
}
