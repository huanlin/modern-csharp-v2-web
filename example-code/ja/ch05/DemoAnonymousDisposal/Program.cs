// デモ: 匿名破棄パターン

Console.WriteLine("=== 匿名破棄パターン例 ===\n");

// --------------------------------------------------------------
// 1. 基本的な匿名破棄
// --------------------------------------------------------------
Console.WriteLine("1. 基本的な匿名破棄");
Console.WriteLine(new string('-', 40));

Console.WriteLine("アクション実行前...");
using (Disposable.Create(
    () => Console.WriteLine("クリーンアップ: 実行完了")))
{
    Console.WriteLine("  実行中...");
}
Console.WriteLine();

// --------------------------------------------------------------
// 2. イベント処理の一時停止と再開
// --------------------------------------------------------------
Console.WriteLine("2. イベントマネージャーの例");
Console.WriteLine(new string('-', 40));

var eventManager = new EventManager();
int received = 0;
eventManager.Changed += (_, _) => received++;
eventManager.Changed += (_, _) =>
    Console.WriteLine("  Changed 通知を受信");

Console.WriteLine("通常のイベント発火:");
eventManager.RaiseEvent("イベント 1");
eventManager.RaiseEvent("イベント 2");

Console.WriteLine("\nSuspendEvents でイベント停止:");
using (eventManager.SuspendEvents())
{
eventManager.RaiseEvent("イベント 3（発火しない）");
eventManager.RaiseEvent("イベント 4（発火しない）");
}

Console.WriteLine("\n復帰後のイベント発火:");
eventManager.RaiseEvent("イベント 5");

// --------------------------------------------------------------
// 3. ネストした停止
// --------------------------------------------------------------
Console.WriteLine("\n3. ネストした停止");
Console.WriteLine(new string('-', 40));

using (eventManager.SuspendEvents())
{
    Console.WriteLine("  1段目の停止");
    using (eventManager.SuspendEvents())
    {
        Console.WriteLine("  2段目の停止");
        eventManager.RaiseEvent("発火しない");
    }
    Console.WriteLine("  2段目を抜けても1段目停止中");
    eventManager.RaiseEvent("まだ発火しない");
}
Console.WriteLine("  完全に停止解除");
eventManager.RaiseEvent("これは発火する");

// --------------------------------------------------------------
// 4. タイマー例
// --------------------------------------------------------------
Console.WriteLine("\n4. タイマー例");
Console.WriteLine(new string('-', 40));

using (Timer.Start("長時間処理をシミュレート"))
{
    Thread.Sleep(100);
}

using (Timer.Start("別の処理"))
{
    Thread.Sleep(50);
}

// --------------------------------------------------------------
// 5. 一時的な状態切り替え
// --------------------------------------------------------------
Console.WriteLine("\n5. 一時状態の切り替え");
Console.WriteLine(new string('-', 40));

var worker = new StateWorker();
Console.WriteLine($"初期状態: {worker.State}");

using (worker.TemporarilySetState("処理中"))
{
    Console.WriteLine($"一時状態: {worker.State}");
    worker.DoWork();
}

Console.WriteLine($"復元後の状態: {worker.State}");

// --------------------------------------------------------------
// 6. 例外時でもクリーンアップ
// --------------------------------------------------------------
Console.WriteLine("\n6. 例外時のクリーンアップ");
Console.WriteLine(new string('-', 40));

try
{
    using (Disposable.Create(
        () => Console.WriteLine("  例外時でもクリーンアップ実行")))
    {
        Console.WriteLine("  例外を送出します...");
        throw new InvalidOperationException("テスト例外");
    }
}
catch (InvalidOperationException)
{
    Console.WriteLine("  例外を捕捉");
}

if (received != 4)
    throw new InvalidOperationException(
        "通知の停止または再開の結果が予想と異なります。");

int cleanupCalls = 0;
Disposable? failing = null;
failing = Disposable.Create(() =>
{
    cleanupCalls++;
    failing!.Dispose(); // 再入時に処理を繰り返さない
    throw new InvalidOperationException("テスト用クリーンアップ失敗");
});
try { failing.Dispose(); }
catch (InvalidOperationException ex)
    when (ex.Message == "テスト用クリーンアップ失敗") { }
failing.Dispose();
if (cleanupCalls != 1)
    throw new InvalidOperationException(
        "クリーンアップを繰り返してはいけません。");

Console.WriteLine("\n=== 例の終了 ===");

// ============================================================
// Disposable ヘルパー
// ============================================================

/// <summary>
/// 匿名 IDisposable の汎用実装
/// デリゲートでクリーンアップ処理を定義できる
/// </summary>
public sealed class Disposable : IDisposable
{
    private Action? _onDispose;

    public static Disposable Create(Action onDispose)
    {
        ArgumentNullException.ThrowIfNull(onDispose);
        return new Disposable(onDispose);
    }

    public static readonly Disposable Empty =
        new Disposable(() => { });

    private Disposable(Action onDispose)
        => _onDispose = onDispose;

    public void Dispose()
    {
        var action = _onDispose;
        _onDispose =
            null;  // 再入や例外後の再実行を防ぐため、先にクリア
        action?.Invoke();
    }
}

// ============================================================
// 利用例クラス
// ============================================================

/// <summary>
/// イベント処理の停止/再開をサポートする EventManager
/// </summary>
public class EventManager
{
    private int _suspendCount = 0;
    public event EventHandler? Changed;

    public IDisposable SuspendEvents()
    {
        var scope = Disposable.Create(() => _suspendCount--);
        _suspendCount++;
        return scope;
    }

    public void RaiseEvent(string eventName)
    {
        if (_suspendCount == 0)
        {
            Console.WriteLine($"  イベント発火: {eventName}");
            Changed?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            // 停止中は何もしない
        }
    }
}

/// <summary>
/// 匿名破棄を使った簡易タイマー
/// </summary>
public class Timer
{
    public static IDisposable Start(string operationName)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        Console.WriteLine($"  開始: {operationName}");

        return Disposable.Create(() =>
        {
            stopwatch.Stop();
            Console.WriteLine($"  終了: {operationName}（経過 {stopwatch.ElapsedMilliseconds} ms）");
        });
    }
}

/// <summary>
/// 一時的な状態切り替えをサポートするワーカー
/// </summary>
public class StateWorker
{
    public string State { get; private set; } = "待機中";

    public IDisposable TemporarilySetState(string temporaryState)
    {
        string originalState = State;
        State = temporaryState;

        return Disposable.Create(() =>
        {
            State = originalState;
        });
    }

    public void DoWork()
    {
        Console.WriteLine($"  作業中（現在状態: {State}）");
    }
}
