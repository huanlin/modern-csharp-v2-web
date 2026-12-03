// Zip pairs by position; Join matches by key.
Product[] products = [new(1, "Keyboard", 10), new(2, "Mouse", 99)];
Category[] categories = [new(10, "Accessories"), new(20, "Software")];

Console.WriteLine("=== Join: matching pairs only ===");
foreach (var (product, category) in products.Join(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine($"{product.Name}: {category.Name}");

Console.WriteLine("=== LeftJoin: preserve all products ===");
foreach (var (product, category) in products.LeftJoin(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine($"{product.Name}: {category?.Name ?? "Uncategorized"}");

Console.WriteLine("=== RightJoin: preserve all categories ===");
foreach (var (product, category) in products.RightJoin(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine($"{product?.Name ?? "No product"}: {category.Name}");

Console.WriteLine("=== FullJoin: also preserve unmatched items on both sides ===");
foreach (var (product, category) in products.FullJoin(
    categories, p => p.CategoryId, c => c.Id))
    Console.WriteLine(
        $"{product?.Name ?? "No product"}: {category?.Name ?? "Uncategorized"}");

Console.WriteLine("=== GroupJoin: each category with its matching products ===");
foreach (var group in categories.GroupJoin(
    products, c => c.Id, p => p.CategoryId))
    Console.WriteLine($"{group.Key?.Name}: {group.Count()} products");

// Reuse case-insensitive name equality across collections.
var oldByName = EqualityComparer<Product>.Create(
    (a, b) => StringComparer.OrdinalIgnoreCase.Equals(a?.Name, b?.Name),
    p => p.Name is null ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(p.Name));
var byName = EqualityComparer<Product>.Create(
    p => p?.Name, StringComparer.OrdinalIgnoreCase);
HashSet<Product> unique = new(byName)
{
    new(3, "USB", 10), new(4, "usb", 20)
};
Console.WriteLine($"Unique products by name: {unique.Count} products");

HashSet<Product> oldUnique = new(oldByName)
{
    new(3, "USB", 10), new(4, "usb", 20)
};
if (unique.Count != 1 || oldUnique.Count != 1 ||
    !unique.Contains(new Product(9, "UsB", 99)) ||
    !oldUnique.Contains(new Product(9, "UsB", 99)))
    throw new InvalidOperationException("Unexpected comparer result.");

public sealed record Product(int Id, string Name, int CategoryId);
public sealed record Category(int Id, string Name);
