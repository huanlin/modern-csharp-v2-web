// デモ: 生文字列リテラル（C# 11+）

var legacyJson = @"{
    ""name"": ""Michael"",
    ""age"": 50,
    ""path"": ""C:\\Windows\\System32""
}";

var json = """
    {
        "name": "Michael",
        "age": 50,
        "path": "C:\\Windows\\System32"
    }
    """;
Console.WriteLine(
    $"2 つの文字列の内容は同じ: {legacyJson == json}");
if (legacyJson != json)
    throw new InvalidOperationException(
        "2 つの JSON 文字列の内容が一致しません。");
Console.WriteLine("生文字列リテラル（JSON）:");
Console.WriteLine(json);

// 生文字列 + 補間
var userName = "Michael";
var jsonWithInterpolation = $$"""
    {
        "name": "{{userName}}",
        "timestamp": "{{DateTime.Now:yyyy-MM-dd HH:mm:ss}}"
    }
    """;
Console.WriteLine("\n生文字列 + 補間:");
Console.WriteLine(jsonWithInterpolation);

// CSS 例
var color = "#3498db";
var css = $$"""
    .button {
        background-color: {{color}};
        border-radius: 4px;
    }
    """;
Console.WriteLine("\nCSS 例:");
Console.WriteLine(css);
