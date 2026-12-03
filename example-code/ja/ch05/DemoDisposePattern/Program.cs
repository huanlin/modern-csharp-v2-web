// デモ: 標準的な Dispose パターン

Console.WriteLine("=== 標準 Dispose パターン例 ===\n");

string path = Path.GetTempFileName();
try
{
    File.WriteAllText(path, "テスト内容");
    using var reader = new TextFileReader(path);
    if (reader.ReadAll() != "テスト内容")
        throw new InvalidOperationException(
            "読み込み結果が予想と異なります。");
    reader.Dispose();
    reader.Dispose();
    bool rejected = false;
    try { reader.ReadAll(); }
    catch (ObjectDisposedException) { rejected = true; }
    if (!rejected)
        throw new InvalidOperationException(
            "破棄後の読み込みは拒否する必要があります。");
}
finally
{
    File.Delete(path);
}

// --------------------------------------------------------------
// 1. 基本的な IDisposable の利用
// --------------------------------------------------------------
Console.WriteLine("1. 基本的な IDisposable の利用");
Console.WriteLine(new string('-', 40));

using (var resource = new SimpleResource("シンプルリソース"))
{
    resource.DoWork();
} // ここで Dispose

Console.WriteLine();

// --------------------------------------------------------------
// 2. 完全版 Dispose パターン（模擬ハンドル）
// --------------------------------------------------------------
Console.WriteLine("2. 完全版 Dispose パターン");
Console.WriteLine(new string('-', 40));

using (var holder = new ResourceHolder("完全版リソース"))
{
    holder.DoWork();
} // ここで Dispose

Console.WriteLine();

// --------------------------------------------------------------
// 3. 継承時の Dispose パターン
// --------------------------------------------------------------
Console.WriteLine("3. 継承時の Dispose パターン");
Console.WriteLine(new string('-', 40));

using (var derived = new DerivedResourceHolder("派生リソース"))
{
    derived.DoWork();
    derived.DoDerivedWork();
} // ここで Dispose

Console.WriteLine();

// --------------------------------------------------------------
// 4. Dispose 多重呼び出し防止
// --------------------------------------------------------------
Console.WriteLine("4. Dispose 多重呼び出し防止");
Console.WriteLine(new string('-', 40));

var resource2 = new SimpleResource("破棄対象リソース");
resource2.Dispose();
resource2.Dispose(); // 2 回目の呼び出しでは何もしない
Console.WriteLine("Dispose の重複呼び出しでもエラーにならない\n");

// --------------------------------------------------------------
// 5. sealed クラス向け簡易 Dispose
// --------------------------------------------------------------
Console.WriteLine("5. sealed クラス向け簡易 Dispose");
Console.WriteLine(new string('-', 40));

using (
    var sealedResource = new SimpleSealedResource("sealed リソース"))
{
    sealedResource.DoWork();
}

Console.WriteLine("\n=== 例の終了 ===");

// ============================================================
// クラス定義
// ============================================================

/// <summary>
/// シンプルな IDisposable 実装（マネージドの破棄可能なリソースだけを所有する型向け）
/// </summary>
public class SimpleResource : IDisposable
{
    private readonly string _name;
    private bool _disposed = false;

    public SimpleResource(string name)
    {
        _name = name;
        Console.WriteLine($"  リソース生成: {_name}");
    }

    public void DoWork()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        Console.WriteLine($"  {_name} が動作中...");
    }

    public void Dispose()
    {
        if (_disposed) return;

        Console.WriteLine($"  リソース解放: {_name}");
        _disposed = true;
    }
}

/// <summary>
/// Finalizer 対応を含む完全な Dispose パターン
/// アンマネージド リソースを直接扱う型向けの完全版
/// </summary>
public class ResourceHolder : IDisposable
{
    private readonly string _name;
    private bool _disposed = false;

    // マネージド リソースの模擬例
    private SimpleResource? _managedResource;

    // 模擬アンマネージド ハンドル（実際のネイティブ ハンドルではない）
    private IntPtr _unmanagedHandle = new IntPtr(12345);

    public ResourceHolder(string name)
    {
        _name = name;
        _managedResource =
            new SimpleResource($"{name} の内部リソース");
        Console.WriteLine($"  ResourceHolder を生成: {_name}");
    }

    public void DoWork()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        Console.WriteLine($"  {_name} が動作中...");
    }

    // 公開 Dispose（オーバーライド不可）
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);  // ファイナライザーの実行が不要であることを GC に通知
    }

    // 継承先でオーバーライド可能
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;

        if (disposing)
        {
            // マネージド リソースの解放
            _managedResource?.Dispose();
            _managedResource = null;
            Console.WriteLine($"  {_name}: 管理リソースを解放");
        }

        // アンマネージド リソース解放
        if (_unmanagedHandle != IntPtr.Zero)
        {
            if (disposing)
            {
                Console.WriteLine($"  {_name}: アンマネージリソースを解放（Handle: {_unmanagedHandle}）");
            }
            _unmanagedHandle = IntPtr.Zero;
        }

        _disposed = true;
    }

    // Dispose 忘れの保険
    // 実運用コードでは、ここで Console I/O やログ出力などは避ける。
    ~ResourceHolder()
    {
        Dispose(disposing: false);
    }
}

/// <summary>
/// 継承先での Dispose パターン実装例
/// Dispose 後のメンバー利用も防ぐ
/// </summary>
public class DerivedResourceHolder : ResourceHolder
{
    private bool _disposed = false;
    private SimpleResource? _derivedResource;

    public DerivedResourceHolder(string name) : base(name)
    {
        _derivedResource =
            new SimpleResource($"{name} の派生内部リソース");
    }

    public void DoDerivedWork()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        Console.WriteLine("  派生クラスの処理を実行...");
    }

    protected override void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _derivedResource?.Dispose();
                _derivedResource = null;
                Console.WriteLine(
                    "  派生クラス: 独自管理リソースを解放");
            }

            _disposed = true;
        }

        base.Dispose(disposing);
    }
}

/// <summary>
/// sealed クラス向けの簡易 Dispose
/// </summary>
public sealed class SimpleSealedResource : IDisposable
{
    private readonly string _name;
    private bool _disposed = false;

    public SimpleSealedResource(string name)
    {
        _name = name;
        Console.WriteLine($"  sealed リソース生成: {_name}");
    }

    public void DoWork()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        Console.WriteLine($"  {_name} が動作中...");
    }

    public void Dispose()
    {
        if (_disposed) return;

        Console.WriteLine($"  sealed リソース解放: {_name}");
        _disposed = true;
    }
}

public sealed class TextFileReader : IDisposable
{
    private StreamReader? _reader;

    public TextFileReader(string path)
    {
        _reader = new StreamReader(path);
    }

    public string ReadAll()
    {
        var reader = _reader
            ?? throw new ObjectDisposedException(
                nameof(TextFileReader));
        return reader.ReadToEnd();
    }

    public void Dispose()
    {
        var reader = _reader;
        _reader = null;
        reader?.Dispose();
    }
}
