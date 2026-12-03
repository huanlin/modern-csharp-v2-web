using System.Diagnostics.CodeAnalysis;

// Demo: Custom Generic Classes

Console.WriteLine("=== Custom Generic Classes ===\n");

// --------------------------------------------------------------
// 1. Using Custom Generic List
// --------------------------------------------------------------
Console.WriteLine("1. Using Custom Generic List");
Console.WriteLine(new string('-', 40));

var intList = new MyGenericList<int>(5);
intList.Add(100);
intList.Add(200);
intList.Add(300);

Console.WriteLine($"intList[0] = {intList[0]}");
Console.WriteLine($"intList[1] = {intList[1]}");
Console.WriteLine($"Count = {intList.Count}");

var empList = new MyGenericList<Employee>(5);
empList.Add(new Employee("A001", "John Smith"));
empList.Add(new Employee("A002", "Jane Doe"));

Console.WriteLine($"\nEmployee: {empList[0]}");
Console.WriteLine($"Employee: {empList[1]}");

// --------------------------------------------------------------
// 2. Using Default Values
// --------------------------------------------------------------
Console.WriteLine("\n2. Using Default Values (default)");
Console.WriteLine(new string('-', 40));

Console.WriteLine($"GetValueOrDefault(intList, 0) = {GetValueOrDefault(intList, 0)}");
Console.WriteLine($"GetValueOrDefault(intList, 99) = {GetValueOrDefault(intList, 99)}");

var strList = new MyGenericList<string>(3);
strList.Add("Hello");

Console.WriteLine($"GetValueOrDefault(strList, 0) = {GetValueOrDefault(strList, 0)}");
Console.WriteLine($"GetValueOrDefault(strList, 99) = {GetValueOrDefault(strList, 99) ?? "(null)"}");

// --------------------------------------------------------------
// 3. Generic Methods
// --------------------------------------------------------------
Console.WriteLine("\n3. Generic Methods");
Console.WriteLine(new string('-', 40));

var util = new Utility();
util.Print(100);           // Inferred as Print<int>
util.Print("Hello");       // Inferred as Print<string>
util.Print(3.14);          // Inferred as Print<double>

// --------------------------------------------------------------
// 4. Clearing an Array (Zap)
// --------------------------------------------------------------
Console.WriteLine("\n4. Clearing an Array (Zap)");
Console.WriteLine(new string('-', 40));

int[] numbers = { 1, 2, 3, 4, 5 };
Console.WriteLine($"Before Zap: {string.Join(", ", numbers)}");
Zap<int>(numbers);  // All elements become 0
Console.WriteLine($"After Zap: {string.Join(", ", numbers)}");

string?[] names = { "Alice", "Bob", "Charlie" };
Console.WriteLine($"\nBefore Zap: {string.Join(", ", names)}");
Zap<string>(names);  // All elements become null
foreach (string? name in names)
    Console.WriteLine(name ?? "(null)");

var scores = new MyGenericList<int>();
scores.Add(0);
if (GetValueOrDefault(scores, 0) != 0 ||
    GetValueOrDefault(scores, 99) != 0 ||
    !TryGetValue(scores, 0, out int score) || score != 0 ||
    TryGetValue(scores, 99, out _) ||
    !TryGetValue(strList, 0, out string? text) || text != "Hello" ||
    TryGetValue(strList, 99, out string? missing) || missing is not null)
    throw new InvalidOperationException("Unexpected default or Try results.");
var nullableList = new MyGenericList<string?>();
nullableList.Add(null);
if (!TryGetValue(nullableList, 0, out var present) || present is not null)
    throw new InvalidOperationException("A retrieved element may be null.");
foreach (int number in numbers)
    if (number != 0)
        throw new InvalidOperationException("Integer array was not cleared.");
foreach (string? name in names)
    if (name is not null)
        throw new InvalidOperationException("String array was not cleared.");

Console.WriteLine("\n=== Example End ===");

// ============================================================
// Helper Methods
// ============================================================

static T? GetValueOrDefault<T>(MyGenericList<T> list, int index)
{
    if (index < 0 || index >= list.Count)
        return default;  // default(T) can be shortened to default since C# 7.1

    return list[index];
}

static bool TryGetValue<T>(MyGenericList<T> list, int index,
    [MaybeNullWhen(false)] out T value)
{
    if (index < 0 || index >= list.Count)
    {
        value = default;
        return false;
    }

    value = list[index];
    return true;
}

static void Zap<T>(T?[] array)
{
    for (int i = 0; i < array.Length; i++)
        array[i] = default;
}

// ============================================================
// Data Classes
// ============================================================

public class MyGenericList<T>
{
    private readonly List<T> _elements;

    public MyGenericList(int capacity = 0)
    {
        _elements = new List<T>(capacity);
    }

    public int Count => _elements.Count;
    public void Add(T item) => _elements.Add(item);

    public T this[int index]
    {
        get => _elements[index];
        set => _elements[index] = value;
    }
}

public record Employee(string Id, string Name);

public class Utility
{
    public void Print<T>(T obj)
    {
        Console.WriteLine($"Type: {typeof(T).Name}, Value: {obj}");
    }
}
