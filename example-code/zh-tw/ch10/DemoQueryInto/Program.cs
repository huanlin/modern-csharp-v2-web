// 比較相同投影及篩選的查詢組合方式
string[] names = [" Tom ", " Al ", "Harry", " Mary ", "Jay"];

var query1 = from n in names
             select n.Trim();
query1 = from n in query1
         where n.Length > 2
         orderby n
         select n;

var query2 = from n in names
             select n.Trim()
             into trimmed
             where trimmed.Length > 2
             orderby trimmed
             select trimmed;

if (!query1.SequenceEqual(query2))
    throw new InvalidOperationException("查詢結果不一致。");
Console.WriteLine(string.Join(", ", query2));
