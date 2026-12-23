namespace Lab2.Composite;

public interface IOrderItem
{
    string Name { get; }
    decimal TotalPrice();
    void Print(int indent = 0);
}

public class Product(string name, decimal price) : IOrderItem
{
    public string Name { get; } = name;
    private readonly decimal _price = price;

    public decimal TotalPrice() => _price;

    public void Print(int indent = 0)
        => Console.WriteLine($"{new string(' ', indent * 2)}- {Name}: {_price:C}");
}

public class Box(string label) : IOrderItem
{
    public string Name { get; } = label;
    private readonly List<IOrderItem> _items = [];

    public void Add(IOrderItem item) => _items.Add(item);

    public decimal TotalPrice() => _items.Sum(i => i.TotalPrice());

    public void Print(int indent = 0)
    {
        Console.WriteLine($"{new string(' ', indent * 2)}[{Name}] итого: {TotalPrice():C}");
        foreach (var item in _items)
            item.Print(indent + 1);
    }
}

public class Order(string id)
{
    public string Id { get; } = id;
    private readonly List<IOrderItem> _items = [];

    public void Add(IOrderItem item) => _items.Add(item);

    public decimal TotalPrice() => _items.Sum(i => i.TotalPrice());

    public void Print()
    {
        Console.WriteLine($"Заказ #{Id}  — итого: {TotalPrice():C}");
        foreach (var item in _items)
            item.Print(1);
    }
}
