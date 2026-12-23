namespace Lab1.Builder;

public interface IArticleBuilder
{
    IArticleBuilder SetTitle(string title);
    IArticleBuilder SetAuthors(IEnumerable<string> authors);
    IArticleBuilder SetBody(string body);
    IArticleBuilder SetHash(string hash);
    Article Build();
}

public class ArticleBuilder : IArticleBuilder
{
    private readonly Article _article = new();

    public IArticleBuilder SetTitle(string title)
    {
        _article.Title = title;
        return this;
    }

    public IArticleBuilder SetAuthors(IEnumerable<string> authors)
    {
        _article.Authors = authors.ToList();
        return this;
    }

    public IArticleBuilder SetBody(string body)
    {
        _article.Body = body;
        return this;
    }

    public IArticleBuilder SetHash(string hash)
    {
        _article.Hash = hash;
        return this;
    }

    public Article Build() => _article;
}
