namespace Lab2.Flyweight;

// Разделяемое состояние (intrinsic) — тип дерева одинаков для тысяч экземпляров
public class TreeType(string name, string color, string texture)
{
    public string Name { get; } = name;
    public string Color { get; } = color;
    public string Texture { get; } = texture;

    public void Draw(int x, int y)
        => Console.WriteLine($"  [{Name}] цвет={Color} текстура={Texture} @ ({x},{y})");
}

// Фабрика-кэш: возвращает существующий объект или создаёт новый
public class TreeTypeFactory
{
    private readonly Dictionary<string, TreeType> _cache = [];

    public TreeType Get(string name, string color, string texture)
    {
        var key = $"{name}_{color}_{texture}";
        if (!_cache.TryGetValue(key, out var type))
        {
            type = new TreeType(name, color, texture);
            _cache[key] = type;
            Console.WriteLine($"  [Factory] Создан новый TreeType: {key}");
        }
        return type;
    }

    public int CachedCount => _cache.Count;
}

// Уникальное состояние (extrinsic) — координаты каждого дерева
public class Tree(int x, int y, TreeType type)
{
    public int X { get; } = x;
    public int Y { get; } = y;
    private readonly TreeType _type = type;

    public void Draw() => _type.Draw(X, Y);
}

public class Forest
{
    private readonly List<Tree> _trees = [];
    private readonly TreeTypeFactory _factory = new();

    public void PlantTree(int x, int y, string name, string color, string texture)
    {
        var type = _factory.Get(name, color, texture);
        _trees.Add(new Tree(x, y, type));
    }

    public void DrawAll()
    {
        Console.WriteLine($"Лес: {_trees.Count} деревьев, уникальных типов: {_factory.CachedCount}");
        foreach (var t in _trees)
            t.Draw();
    }
}
