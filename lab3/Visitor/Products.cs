namespace Lab3.Visitor;

// элементы иерархии
public interface IOrderElement
{
    void Accept(IVisitor visitor);
    string Name { get; }
}

public class Product(string name, decimal price, double weightKg) : IOrderElement
{
    public string Name      { get; } = name;
    public decimal Price    { get; } = price;
    public double WeightKg  { get; } = weightKg;

    public void Accept(IVisitor visitor) => visitor.VisitProduct(this);
}

public class Box(string label) : IOrderElement
{
    public string Name { get; } = label;
    private readonly List<IOrderElement> _items = [];

    public void Add(IOrderElement item) => _items.Add(item);
    public IReadOnlyList<IOrderElement> Items => _items;

    public void Accept(IVisitor visitor)
    {
        visitor.VisitBox(this);
        foreach (var item in _items)
            item.Accept(visitor);
    }
}
