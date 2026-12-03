// C# 14: 同じメソッドに拡張プロパティを追加
string text = "hello";
Console.WriteLine(text.ReverseAscii());
Console.WriteLine(text.IsEmpty);
if (text.ReverseAscii() != "olleh" || text.IsEmpty ||
    !string.Empty.IsEmpty)
    throw new InvalidOperationException(
        "拡張メンバーの結果が予想と異なります。");

public static class StringExtensions
{
    extension(string s)
    {
        public bool IsEmpty => s.Length == 0;

        public string ReverseAscii()
        {
            ArgumentNullException.ThrowIfNull(s);
            if (s.Any(c => c > 127))
                throw new ArgumentException(
                    "ASCII 文字のみ受け付けます", nameof(s));

            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }
    }
}
