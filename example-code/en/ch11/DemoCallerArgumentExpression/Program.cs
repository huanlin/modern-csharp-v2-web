using System.Runtime.CompilerServices;

Console.WriteLine("=== Argument validation (CallerArgumentExpression)===\n");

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

Console.WriteLine("\nExplanation:");
Console.WriteLine("The caller need not pass nameof(age) explicitly.");
Console.WriteLine("The compiler supplies the original expression as the exception parameter name.");

public static class GuardExtensions
{
    public static void ValidateAge(
        this int value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value is < 0 or > 120)
        {
            throw new ArgumentOutOfRangeException(paramName, "Age must be between 0 and 120");
        }
    }
}
