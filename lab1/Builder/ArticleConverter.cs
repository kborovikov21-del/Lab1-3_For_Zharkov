using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lab1.Builder;

// формат TXT:
// TITLE: <заголовок>
// AUTHORS: Иванов И.И., Петров П.П.
// BODY:
// <текст статьи...>
// HASH: <md5>
public static class TxtParser
{
    public static Article Parse(string txt)
    {
        var lines = txt.Split('\n').Select(l => l.TrimEnd()).ToArray();
        var builder = new ArticleBuilder();

        string? title = null;
        List<string>? authors = null;
        string? hash = null;
        var bodyLines = new List<string>();

        bool inBody = false;

        foreach (var line in lines)
        {
            if (!inBody && line.StartsWith("TITLE:"))
            {
                title = line["TITLE:".Length..].Trim();
            }
            else if (!inBody && line.StartsWith("AUTHORS:"))
            {
                var raw = line["AUTHORS:".Length..].Trim();
                authors = raw.Split(',').Select(a => a.Trim()).ToList();
            }
            else if (!inBody && line.StartsWith("HASH:"))
            {
                hash = line["HASH:".Length..].Trim();
            }
            else if (!inBody && line.TrimStart().Equals("BODY:", StringComparison.OrdinalIgnoreCase))
            {
                inBody = true;
            }
            else if (inBody && line.StartsWith("HASH:"))
            {
                // HASH может идти после BODY
                hash = line["HASH:".Length..].Trim();
                inBody = false;
            }
            else if (inBody)
            {
                bodyLines.Add(line);
            }
        }

        builder
            .SetTitle(title ?? "")
            .SetAuthors(authors ?? [])
            .SetBody(string.Join("\n", bodyLines).Trim())
            .SetHash(hash ?? "");

        return builder.Build();
    }
}

public static class JsonConverter
{
    private static readonly JsonSerializerOptions _opts = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string ToJson(Article article)
    {
        var dto = new
        {
            title = article.Title,
            authors = article.Authors,
            body = article.Body,
            hash = article.Hash,
            hash_valid = article.IsHashValid()
        };
        return JsonSerializer.Serialize(dto, _opts);
    }
}
