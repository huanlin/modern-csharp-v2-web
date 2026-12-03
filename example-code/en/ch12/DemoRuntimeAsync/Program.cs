// This project enables runtime-async=on; callers still use async/await.
using var cts = new CancellationTokenSource();
Console.WriteLine(await GetMessageAsync(cts.Token));

static async Task<string> GetMessageAsync(CancellationToken token)
{
    string prefix = "Hello";
    await Task.Delay(20, token);
    return prefix + " World";
}
