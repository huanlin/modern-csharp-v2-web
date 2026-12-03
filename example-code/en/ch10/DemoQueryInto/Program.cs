// Compare query composition with the same projection and filter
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
    throw new InvalidOperationException("Query results differ.");
Console.WriteLine(string.Join(", ", query2));
