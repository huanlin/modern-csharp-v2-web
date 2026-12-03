// 此專案啟用 runtime-async=on；呼叫方式仍是 async/await。
using var cts = new CancellationTokenSource();
Console.WriteLine(await GetMessageAsync(cts.Token));

static async Task<string> GetMessageAsync(CancellationToken token)
{
    string prefix = "Hello";
    await Task.Delay(20, token);
    return prefix + " World";
}
