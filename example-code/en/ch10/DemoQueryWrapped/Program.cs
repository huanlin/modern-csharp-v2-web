// Compare query composition with the same projection and filter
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
    throw new InvalidOperationException("Query results differ.");
Console.WriteLine(string.Join(", ", wrappedQuery));
