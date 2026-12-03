// Observe projected values, repeated enumeration and materialization
List<int> numbers = [1, 2, 3];
int calls = 0;
var query = numbers.Select(n =>
{
    calls++;  // Diagnostic counter only
    return n * 10;
});

foreach (int value in query)
    Console.Write($"{value} ");
Console.WriteLine($"| Calls: {calls}");

numbers.Add(4);

foreach (int value in query)
    Console.Write($"{value} ");
Console.WriteLine($"| Calls: {calls}");
if (calls != 7)
    throw new InvalidOperationException("Unexpected re-enumeration result.");

var results = query.ToList();
numbers.Add(5);

foreach (int value in results)
    Console.Write($"{value} ");
Console.WriteLine($"| Calls: {calls}");
if (calls != 11 || !results.SequenceEqual(new[] { 10, 20, 30, 40 }))
    throw new InvalidOperationException("Unexpected materialization result.");

// Count may get the count directly; selector calls are not guaranteed.
int beforeCount = calls;
Console.WriteLine($"Count: {query.Count()}, additional calls: {calls - beforeCount}");
