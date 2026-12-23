namespace Lab3.Mediator;

public abstract class Mediator
{
    public abstract void Notify(Component sender, string eventName, string? data = null);
}

// базовый компонент
public abstract class Component(string name)
{
    public string Name { get; } = name;
    protected Mediator? _mediator;

    public void SetMediator(Mediator mediator) => _mediator = mediator;

    protected void Send(string eventName, string? data = null)
        => _mediator?.Notify(this, eventName, data);
}

public class Client(string name) : Component(name)
{
    public void PlaceOrder(string item)
    {
        Console.WriteLine($"[Клиент:{Name}] Оформляю заказ: {item}");
        Send("order_placed", item);
    }

    public void Receive(string message)
        => Console.WriteLine($"[Клиент:{Name}] Получил уведомление: {message}");
}

public class Manager(string name) : Component(name)
{
    public void Approve(string item)
    {
        Console.WriteLine($"[Менеджер:{Name}] Подтверждаю: {item}");
        Send("order_approved", item);
    }

    public void Reject(string item, string reason)
    {
        Console.WriteLine($"[Менеджер:{Name}] Отклоняю «{item}»: {reason}");
        Send("order_rejected", $"{item}|{reason}");
    }

    public void OnOrderReceived(string item)
        => Console.WriteLine($"[Менеджер:{Name}] Новый заказ для проверки: {item}");
}

public class Warehouse(string name) : Component(name)
{
    private readonly Dictionary<string, int> _stock = new()
    {
        { "iPhone 15", 5 },
        { "AirPods Pro", 2 },
        { "MacBook Air", 0 },
    };

    public void CheckAndReserve(string item)
    {
        if (!_stock.TryGetValue(item, out var qty) || qty == 0)
        {
            Console.WriteLine($"[Склад:{Name}] «{item}» — нет в наличии.");
            Send("stock_missing", item);
            return;
        }
        _stock[item]--;
        Console.WriteLine($"[Склад:{Name}] «{item}» зарезервирован. Остаток: {_stock[item]}");
        Send("stock_reserved", item);
    }
}

public class OrderMediator : Mediator
{
    private Client?    _client;
    private Manager?   _manager;
    private Warehouse? _warehouse;

    public void Register(Client c, Manager m, Warehouse w)
    {
        _client    = c;
        _manager   = m;
        _warehouse = w;
        c.SetMediator(this);
        m.SetMediator(this);
        w.SetMediator(this);
    }

    public override void Notify(Component sender, string eventName, string? data = null)
    {
        // простая валидация — не реагируем на пустые события
        if (string.IsNullOrWhiteSpace(eventName)) return;

        switch (eventName)
        {
            case "order_placed":
                _manager?.OnOrderReceived(data ?? "");
                _manager?.Approve(data ?? "");
                break;

            case "order_approved":
                _warehouse?.CheckAndReserve(data ?? "");
                break;

            case "stock_reserved":
                _client?.Receive($"Заказ «{data}» подтверждён и зарезервирован.");
                break;

            case "stock_missing":
                _client?.Receive($"К сожалению, «{data}» нет на складе.");
                break;

            case "order_rejected":
                var parts  = (data ?? "|").Split('|');
                var item   = parts[0];
                var reason = parts.Length > 1 ? parts[1] : "";
                _client?.Receive($"Заказ «{item}» отклонён. Причина: {reason}");
                break;
        }
    }
}


