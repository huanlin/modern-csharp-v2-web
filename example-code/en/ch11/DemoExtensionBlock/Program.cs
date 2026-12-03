// C# 14: same method logic plus an extension property
string text = "hello";
Console.WriteLine(text.ReverseAscii());
Console.WriteLine(text.IsEmpty);
if (text.ReverseAscii() != "olleh" || text.IsEmpty || !string.Empty.IsEmpty)
    throw new InvalidOperationException("Unexpected extension member result.");

public static class StringExtensions
{
    extension(string s)
    {
        public bool IsEmpty => s.Length == 0;

        public string ReverseAscii()
        {
            ArgumentNullException.ThrowIfNull(s);
            if (s.Any(c => c > 127))
                throw new ArgumentException("ASCII characters only", nameof(s));

            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }
    }
}
