namespace Lab2.Facade;

// --- первый контекст: заказы ---
public class OrdersDbContext
{
    private readonly Dictionary<int, string> _orders = new()
    {
        { 1, "Заказ: ноутбук" },
        { 2, "Заказ: мышь + клавиатура" },
    };

    public string? GetOrder(int id)
        => _orders.TryGetValue(id, out var v) ? v : null;

    public void SaveOrder(int id, string description)
    {
        _orders[id] = description;
        Console.WriteLine($"[OrdersDB] Сохранён заказ #{id}");
    }
}

// --- второй контекст: пользователи ---
public class UsersDbContext
{
    private readonly Dictionary<int, string> _users = new()
    {
        { 1, "Иван Иванов" },
        { 2, "Анна Смирнова" },
    };

    public string? GetUser(int id)
        => _users.TryGetValue(id, out var v) ? v : null;

    public void SaveUser(int id, string name)
    {
        _users[id] = name;
        Console.WriteLine($"[UsersDB] Сохранён пользователь #{id}");
    }
}

// --- фасад --- скрывает оба контекста
public class DataGateway
{
    private readonly OrdersDbContext _orders = new();
    private readonly UsersDbContext _users = new();

    public void PlaceOrder(int userId, int orderId, string description)
    {
        var user = _users.GetUser(userId)
            ?? throw new InvalidOperationException($"Пользователь #{userId} не найден.");

        _orders.SaveOrder(orderId, description);
        Console.WriteLine($"[Facade] {user} оформил заказ #{orderId}: {description}");
    }

    public void RegisterUser(int userId, string name)
        => _users.SaveUser(userId, name);

    public void PrintOrderInfo(int orderId)
    {
        var info = _orders.GetOrder(orderId) ?? "не найден";
        Console.WriteLine($"[Facade] Заказ #{orderId}: {info}");
    }
}
