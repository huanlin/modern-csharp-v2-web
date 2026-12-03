// C# 14：相同方法邏輯，另提供擴充屬性
string text = "hello";
Console.WriteLine(text.ReverseAscii());
Console.WriteLine(text.IsEmpty);
if (text.ReverseAscii() != "olleh" || text.IsEmpty || !string.Empty.IsEmpty)
    throw new InvalidOperationException("擴充成員結果不符預期。");

public static class StringExtensions
{
    extension(string s)
    {
        public bool IsEmpty => s.Length == 0;

        public string ReverseAscii()
        {
            ArgumentNullException.ThrowIfNull(s);
            if (s.Any(c => c > 127))
                throw new ArgumentException("僅接受 ASCII 字元", nameof(s));

            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }
    }
}
