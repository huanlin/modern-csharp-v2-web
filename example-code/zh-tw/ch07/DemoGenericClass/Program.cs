using System.Diagnostics.CodeAnalysis;

// 示範自訂泛型類別

Console.WriteLine("=== 自訂泛型類別 ===\n");

// --------------------------------------------------------------
// 1. 使用自訂泛型串列
// --------------------------------------------------------------
Console.WriteLine("1. 使用自訂泛型串列");
Console.WriteLine(new string('-', 40));

var intList = new MyGenericList<int>(5);
intList.Add(100);
intList.Add(200);
intList.Add(300);

Console.WriteLine($"intList[0] = {intList[0]}");
Console.WriteLine($"intList[1] = {intList[1]}");
Console.WriteLine($"Count = {intList.Count}");

var empList = new MyGenericList<Employee>(5);
empList.Add(new Employee("A001", "王曉明"));
empList.Add(new Employee("A002", "李大同"));

Console.WriteLine($"\nEmployee: {empList[0]}");
Console.WriteLine($"Employee: {empList[1]}");

// --------------------------------------------------------------
// 2. 預設值的使用
// --------------------------------------------------------------
Console.WriteLine("\n2. 預設值的使用（default）");
Console.WriteLine(new string('-', 40));

Console.WriteLine($"GetValueOrDefault(intList, 0) = {GetValueOrDefault(intList, 0)}");
Console.WriteLine($"GetValueOrDefault(intList, 99) = {GetValueOrDefault(intList, 99)}");

var strList = new MyGenericList<string>(3);
strList.Add("Hello");

Console.WriteLine($"GetValueOrDefault(strList, 0) = {GetValueOrDefault(strList, 0)}");
Console.WriteLine($"GetValueOrDefault(strList, 99) = {GetValueOrDefault(strList, 99) ?? "(null)"}");

// --------------------------------------------------------------
// 3. 泛型方法
// --------------------------------------------------------------
Console.WriteLine("\n3. 泛型方法");
Console.WriteLine(new string('-', 40));

var util = new Utility();
util.Print(100);           // 型別推斷為 Print<int>
util.Print("Hello");       // 型別推斷為 Print<string>
util.Print(3.14);          // 型別推斷為 Print<double>

// --------------------------------------------------------------
// 4. 清空陣列（Zap）
// --------------------------------------------------------------
Console.WriteLine("\n4. 清空陣列（Zap）");
Console.WriteLine(new string('-', 40));

int[] numbers = { 1, 2, 3, 4, 5 };
Console.WriteLine($"清空前：{string.Join(", ", numbers)}");
Zap<int>(numbers);  // 全部變成 0
Console.WriteLine($"清空後：{string.Join(", ", numbers)}");

string?[] names = { "Alice", "Bob", "Charlie" };
Console.WriteLine($"\n清空前：{string.Join(", ", names)}");
Zap<string>(names);  // 全部變成 null
foreach (string? name in names)
    Console.WriteLine(name ?? "(null)");

var scores = new MyGenericList<int>();
scores.Add(0);
if (GetValueOrDefault(scores, 0) != 0 || GetValueOrDefault(scores, 99) != 0 ||
    !TryGetValue(scores, 0, out int score) || score != 0 ||
    TryGetValue(scores, 99, out _) ||
    !TryGetValue(strList, 0, out string? text) || text != "Hello" ||
    TryGetValue(strList, 99, out string? missing) || missing is not null)
    throw new InvalidOperationException("default 與 Try 模式的結果不符預期。");
var nullableList = new MyGenericList<string?>();
nullableList.Add(null);
if (!TryGetValue(nullableList, 0, out var present) || present is not null)
    throw new InvalidOperationException("成功取得的元素可以是 null。");
foreach (int number in numbers)
    if (number != 0) throw new InvalidOperationException("整數陣列未清空。");
foreach (string? name in names)
    if (name is not null) throw new InvalidOperationException("字串陣列未清空。");

Console.WriteLine("\n=== 範例結束 ===");

// ============================================================
// 輔助方法
// ============================================================

static T? GetValueOrDefault<T>(MyGenericList<T> list, int index)
{
    if (index < 0 || index >= list.Count)
        return default;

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
// 輔助類別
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
