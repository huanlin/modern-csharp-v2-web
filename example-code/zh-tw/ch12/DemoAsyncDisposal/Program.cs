string path = Path.GetTempFileName();
try
{
    await using (var writer = new TextFileWriter(path))
    {
        await writer.WriteLineAsync("Hello");
        await writer.DisposeAsync();
        await writer.DisposeAsync();
        bool rejected = false;
        try { await writer.WriteLineAsync("Too late"); }
        catch (ObjectDisposedException) { rejected = true; }
        if (!rejected)
            throw new InvalidOperationException("處置後應拒絕寫入");
    }

    if ((await File.ReadAllTextAsync(path)).TrimEnd() != "Hello")
        throw new InvalidOperationException("清理後的檔案內容不符預期");
}
finally
{
    File.Delete(path);
}

public sealed class TextFileWriter : IAsyncDisposable
{
    private StreamWriter? _writer;

    public TextFileWriter(string path)
    {
        _writer = new StreamWriter(path);
    }

    public Task WriteLineAsync(string text)
    {
        var writer = _writer
            ?? throw new ObjectDisposedException(nameof(TextFileWriter));
        return writer.WriteLineAsync(text);
    }

    public async ValueTask DisposeAsync()
    {
        var writer = _writer;
        _writer = null;
        if (writer is not null)
            await writer.DisposeAsync().ConfigureAwait(false);
    }
}
