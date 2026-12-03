// Zip 依位置配對；Join 則依鍵值尋找配對。
Product[] products = [new(1, "鍵盤", 10), new(2, "滑鼠", 99)];
Category[] categories = [new(10, "周邊"), new(20, "軟體")];

Console.WriteLine("=== Join：只保留配對成功的資料 ===");
foreach (var (product, category) in products.Join(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine($"{product.Name}：{category.Name}");

Console.WriteLine("=== LeftJoin：保留全部商品 ===");
foreach (var (product, category) in products.LeftJoin(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine($"{product.Name}：{category?.Name ?? "未分類"}");

Console.WriteLine("=== RightJoin：保留全部分類 ===");
foreach (var (product, category) in products.RightJoin(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine($"{product?.Name ?? "無商品"}：{category.Name}");

Console.WriteLine("=== FullJoin：兩邊未配對的資料也保留 ===");
foreach (var (product, category) in products.FullJoin(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine(
        $"{product?.Name ?? "無商品"}：{category?.Name ?? "未分類"}");

Console.WriteLine("=== GroupJoin：每個分類連同其商品群組 ===");
foreach (var group in categories.GroupJoin(
    products, c => c.Id, p => p.CategoryId))
    Console.WriteLine($"{group.Key?.Name}：{group.Count()} 件商品");

// 依名稱忽略大小寫判定相等，供多個集合重用。
var oldByName = EqualityComparer<Product>.Create(
    (a, b) => StringComparer.OrdinalIgnoreCase.Equals(a?.Name, b?.Name),
    p => p.Name is null ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(p.Name));
var byName = EqualityComparer<Product>.Create(
    p => p?.Name, StringComparer.OrdinalIgnoreCase);
HashSet<Product> unique = new(byName)
{
    new(3, "USB", 10), new(4, "usb", 20)
};
Console.WriteLine($"依名稱去重後：{unique.Count} 件商品");
HashSet<Product> oldUnique = new(oldByName)
{
    new(3, "USB", 10), new(4, "usb", 20)
};
if (unique.Count != 1 || oldUnique.Count != 1 ||
    !unique.Contains(new Product(9, "UsB", 99)) ||
    !oldUnique.Contains(new Product(9, "UsB", 99)))
    throw new InvalidOperationException("新舊比較器結果不符預期。");

public sealed record Product(int Id, string Name, int CategoryId);
public sealed record Category(int Id, string Name);
