// Span<T> のゼロコピー スライスの例

Console.WriteLine("=== ゼロコピー スライス ===\n");

int[] array = { 1, 2, 3, 4, 5 };
int[] copy = array.Skip(1).Take(3).ToArray();
copy[0] = 99;
if (array[1] != 2)
    throw new InvalidOperationException(
        "コピーは入力を変更してはいけません");

Span<int> span = array.AsSpan();
Span<int> slice = span.Slice(1, 3); // [2, 3, 4] を参照

Console.WriteLine($"元の配列[1]: {array[1]}"); // 2

// Span への書き込みは元の配列を変更する
slice[0] = 99;
Console.WriteLine(
    $"slice[0] を 99 に変更後、元の配列[1]: {array[1]}");  // 99

if (array[1] != 99) throw new InvalidOperationException(
        "ビューは入力を変更するはずです");
