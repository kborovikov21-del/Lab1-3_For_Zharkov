using Lab1.Builder;
using System.Security.Cryptography;
using System.Text;

// Генерируем тестовый TXT
var body = "Данная статья посвящена исследованию паттернов проектирования.\n" +
           "Рассматриваются порождающие паттерны на практических примерах.";

var bodyHash = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(body))).ToLower();

var sampleTxt = $"""
TITLE: Паттерны проектирования в современной разработке
AUTHORS: Иванов И.И., Петрова А.С., Сидоров В.М.
BODY:
{body}
HASH: {bodyHash}
""";

Console.WriteLine("=== Исходный TXT ===");
Console.WriteLine(sampleTxt);

var article = TxtParser.Parse(sampleTxt);
var json = JsonConverter.ToJson(article);

Console.WriteLine("\n=== Результат (JSON) ===");
Console.WriteLine(json);

// Тест с битым хешом
Console.WriteLine("\n=== Тест с неверным хешом ===");
var badTxt = sampleTxt.Replace(bodyHash, "000000000000000000000000deadbeef");
var badArticle = TxtParser.Parse(badTxt);
Console.WriteLine(JsonConverter.ToJson(badArticle));
