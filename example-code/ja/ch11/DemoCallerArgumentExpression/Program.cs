using System.Runtime.CompilerServices;

Console.WriteLine("=== 引数検証 (CallerArgumentExpression)===\n");

int age = -5;

try
{
    age.ValidateAge();
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.Message);
    if (ex.ParamName != "age") throw;
}

Console.WriteLine("\n説明:");
Console.WriteLine("呼び出し側は nameof(age) を明示する必要がありません。");
Console.WriteLine("コンパイラは元の式を例外のパラメーター名に補います。");

public static class GuardExtensions
{
    public static void ValidateAge(
        this int value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value is < 0 or > 120)
        {
            throw new ArgumentOutOfRangeException(paramName, "年齢は 0～120 でなければなりません");
        }
    }
}
