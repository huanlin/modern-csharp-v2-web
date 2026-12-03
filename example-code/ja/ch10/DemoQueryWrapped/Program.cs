// 同じ射影とフィルタリングのクエリ構成を比較する
string[] names = [" Tom ", " Al ", "Harry", " Mary ", "Jay"];

var wrappedQuery = from n1 in
            (from n2 in names select n2.Trim())
            where n1.Length > 2
            orderby n1
            select n1;

var fluentQuery = names
    .Select(n => n.Trim())
    .Where(n => n.Length > 2)
    .OrderBy(n => n);

if (!wrappedQuery.SequenceEqual(fluentQuery))
    throw new InvalidOperationException(
        "クエリ結果が一致しません。");
Console.WriteLine(string.Join(", ", wrappedQuery));
