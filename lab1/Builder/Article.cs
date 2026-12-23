using System.Security.Cryptography;
using System.Text;

namespace Lab1.Builder;

public class Article
{
    public string Title { get; set; } = "";
    public List<string> Authors { get; set; } = new();
    public string Body { get; set; } = "";
    public string Hash { get; set; } = "";

    public string ComputeHash()
    {
        var bytes = Encoding.UTF8.GetBytes(Body);
        var hash = MD5.HashData(bytes);
        return Convert.ToHexString(hash).ToLower();
    }

    public bool IsHashValid() => Hash == ComputeHash();
}
