using System.Diagnostics.CodeAnalysis;

// デモ: カスタムジェネリッククラス

Console.WriteLine("=== カスタムジェネリッククラス ===\n");

// --------------------------------------------------------------
// 1. カスタムジェネリックリスト利用
// --------------------------------------------------------------
Console.WriteLine("1. カスタムジェネリックリスト利用");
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
// 2. 既定値（default）
// --------------------------------------------------------------
Console.WriteLine("\n2. 既定値（default）");
Console.WriteLine(new string('-', 40));

Console.WriteLine($"GetValueOrDefault(intList, 0) = {GetValueOrDefault(intList, 0)}");
Console.WriteLine($"GetValueOrDefault(intList, 99) = {GetValueOrDefault(intList, 99)}");

var strList = new MyGenericList<string>(3);
strList.Add("こんにちは");

Console.WriteLine($"GetValueOrDefault(strList, 0) = {GetValueOrDefault(strList, 0)}");
Console.WriteLine($"GetValueOrDefault(strList, 99) = {GetValueOrDefault(strList, 99) ?? "(null)"}");

// --------------------------------------------------------------
// 3. ジェネリックメソッド
// --------------------------------------------------------------
Console.WriteLine("\n3. ジェネリックメソッド");
Console.WriteLine(new string('-', 40));

var util = new Utility();
util.Print(100);
util.Print("こんにちは");
util.Print(3.14);

// --------------------------------------------------------------
// 4. 配列クリア（Zap）
// --------------------------------------------------------------
Console.WriteLine("\n4. 配列クリア（Zap）");
Console.WriteLine(new string('-', 40));

int[] numbers = { 1, 2, 3, 4, 5 };
Console.WriteLine($"Zap 前: {string.Join(", ", numbers)}");
Zap<int>(numbers);
Console.WriteLine($"Zap 後: {string.Join(", ", numbers)}");

string?[] names = { "Alice", "Bob", "Charlie" };
Console.WriteLine($"\nZap 前: {string.Join(", ", names)}");
Zap<string>(names);
foreach (string? name in names)
    Console.WriteLine(name ?? "(null)");

var scores = new MyGenericList<int>();
scores.Add(0);
if (GetValueOrDefault(scores, 0) != 0 ||
    GetValueOrDefault(scores, 99) != 0 ||
    !TryGetValue(scores, 0, out int score) || score != 0 ||
    TryGetValue(scores, 99, out _) ||
    !TryGetValue(strList, 0, out string? text) ||
        text != "こんにちは" ||
    TryGetValue(strList, 99, out string? missing) ||
        missing is not null)
    throw new InvalidOperationException(
        "default または Try の結果が予想と異なります。");
var nullableList = new MyGenericList<string?>();
nullableList.Add(null);
if (!TryGetValue(nullableList, 0, out var present) ||
    present is not null)
    throw new InvalidOperationException(
        "取得に成功しても要素は null の場合があります。");
foreach (int number in numbers)
    if (number != 0)
        throw new InvalidOperationException(
            "整数配列がクリアされていません。");
foreach (string? name in names)
    if (name is not null)
        throw new InvalidOperationException(
            "文字列配列がクリアされていません。");

Console.WriteLine("\n=== 例の終了 ===");

// ============================================================
// ヘルパーメソッド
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
// データクラス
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
        Console.WriteLine($"型: {typeof(T).Name}, 値: {obj}");
    }
}
