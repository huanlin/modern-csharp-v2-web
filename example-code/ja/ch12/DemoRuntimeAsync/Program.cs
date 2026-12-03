// runtime-async=on を有効にしたプロジェクト。呼び出し方は async/await
// のまま。
using var cts = new CancellationTokenSource();
Console.WriteLine(await GetMessageAsync(cts.Token));

static async Task<string> GetMessageAsync(CancellationToken token)
{
    string prefix = "Hello";
    await Task.Delay(20, token);
    return prefix + " World";
}
