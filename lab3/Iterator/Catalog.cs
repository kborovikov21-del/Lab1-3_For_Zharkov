namespace Lab3.Iterator;

public class Product(string name, string category, decimal price, int popularity)
{
    public string Name       { get; } = name;
    public string Category   { get; } = category;
    public decimal Price     { get; } = price;
    public int Popularity    { get; } = popularity;  // рейтинг 1–100

    public override string ToString()
        => $"{Name} | {Category} | {Price:C} | ★{Popularity}";
}

public interface ICatalogIterator
{
    bool HasNext();
    Product Next();
    // получить следующие count элементов (или меньше, если кончились)
    List<Product> GetNext(int count);
    void Reset();
}

// базовый итератор — хранит отсортированный список
public abstract class BaseIterator(IEnumerable<Product> source) : ICatalogIterator
{
    protected readonly List<Product> _items = [.. source];
    private int _index = 0;

    public bool HasNext() => _index < _items.Count;

    public Product Next()
    {
        if (!HasNext())
            throw new InvalidOperationException("Элементы закончились.");
        return _items[_index++];
    }

    public List<Product> GetNext(int count)
    {
        var result = new List<Product>();
        for (int i = 0; i < count && HasNext(); i++)
            result.Add(Next());
        return result;
    }

    public void Reset() => _index = 0;
}

public class CategoryIterator(IEnumerable<Product> source, string category)
    : BaseIterator(source.Where(p => p.Category == category)
                         .OrderBy(p => p.Name))
{
}

public class PriceIterator(IEnumerable<Product> source, bool ascending = true)
    : BaseIterator(ascending
        ? source.OrderBy(p => p.Price)
        : source.OrderByDescending(p => p.Price))
{
}

public class PopularityIterator(IEnumerable<Product> source)
    : BaseIterator(source.OrderByDescending(p => p.Popularity))
{
}

public class Catalog(List<Product> products)
{
    private readonly List<Product> _products = products;
    private ICatalogIterator? _iterator;

    public void SetIterator(ICatalogIterator iterator)
    {
        _iterator = iterator;
        _iterator.Reset();
    }

    public void PrintAll()
    {
        if (_iterator is null) throw new InvalidOperationException("Итератор не установлен.");

        /*
         * Вопрос: что делать, если товаров нет?
         * Итератор просто не войдёт в цикл — HasNext() сразу false.
         * Дополнительно: можно бросить исключение или вернуть
         * специальный NullIterator, который всегда возвращает false.
         * Здесь обработка через простую проверку перед выводом.
         */
        if (!_iterator.HasNext())
        {
            Console.WriteLine("  (нет товаров по данному критерию)");
            return;
        }

        while (_iterator.HasNext())
            Console.WriteLine("  " + _iterator.Next());
    }
}
