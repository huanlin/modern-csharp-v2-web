// Zip は位置で組にし、Join はキーで対応する要素を探す。
Product[] products = [new(1, "キーボード", 10), new(2, "マウス", 99)];
Category[] categories = [new(10, "周辺機器"),
    new(20, "ソフトウェア")];

Console.WriteLine("=== Join: 一致した組のみ ===");
foreach (var (product, category) in products.Join(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine($"{product.Name}: {category.Name}");

Console.WriteLine("=== LeftJoin: すべての商品を保持 ===");
foreach (var (product, category) in products.LeftJoin(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine(
        $"{product.Name}: {category?.Name ?? "未分類"}");

Console.WriteLine("=== RightJoin: すべての分類を保持 ===");
foreach (var (product, category) in products.RightJoin(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine(
        $"{product?.Name ?? "商品なし"}: {category.Name}");

Console.WriteLine("=== FullJoin: 両側の未一致データも保持 ===");
foreach (var (product, category) in products.FullJoin(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine(
        $"{product?.Name ?? "商品なし"}: {category?.Name ?? "未分類"}");

Console.WriteLine(
    "=== GroupJoin: 各分類と対応する商品のグループ ===");
foreach (var group in categories.GroupJoin(
    products, c => c.Id, p => p.CategoryId))
    Console.WriteLine($"{group.Key?.Name}: {group.Count()} 件の商品");

// 大文字小文字を区別しない名前の等価性を複数の集合で再利用する。
var oldByName = EqualityComparer<Product>.Create(
    (a, b) => StringComparer.OrdinalIgnoreCase.Equals(a?.Name,
        b?.Name),
    p => p.Name is null ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(p.Name));
var byName = EqualityComparer<Product>.Create(
    p => p?.Name, StringComparer.OrdinalIgnoreCase);
HashSet<Product> unique = new(byName)
{
    new(3, "USB", 10), new(4, "usb", 20)
};
Console.WriteLine($"名前で重複を除いた商品: {unique.Count} 件の商品");

HashSet<Product> oldUnique = new(oldByName)
{
    new(3, "USB", 10), new(4, "usb", 20)
};
if (unique.Count != 1 || oldUnique.Count != 1 ||
    !unique.Contains(new Product(9, "UsB", 99)) ||
    !oldUnique.Contains(new Product(9, "UsB", 99)))
    throw new InvalidOperationException(
        "比較子の結果が予想と異なります。");

public sealed record Product(int Id, string Name, int CategoryId);
public sealed record Category(int Id, string Name);
