namespace Lab3.Observer;

public enum OrderStatus
{
    Placed,
    Processing,
    Shipped,
    Delivered,
    Verified
}

public interface IOrderObserver
{
    void OnStatusChanged(int orderId, OrderStatus status);
}

public class ClientNotification(string clientName) : IOrderObserver
{
    public void OnStatusChanged(int orderId, OrderStatus status)
        => Console.WriteLine($"[Клиент:{clientName}] Заказ #{orderId} → {Localize(status)}");

    private static string Localize(OrderStatus s) => s switch
    {
        OrderStatus.Placed     => "Оформлен",
        OrderStatus.Processing => "В обработке",
        OrderStatus.Shipped    => "Отправлен",
        OrderStatus.Delivered  => "Доставлен",
        OrderStatus.Verified   => "Проверен",
        _ => s.ToString()
    };
}

public class ManagerNotification(string managerName) : IOrderObserver
{
    public void OnStatusChanged(int orderId, OrderStatus status)
        => Console.WriteLine($"[Менеджер:{managerName}] Заказ #{orderId} сменил статус на {status}");
}

public class AnalyticsSystem : IOrderObserver
{
    private readonly Dictionary<OrderStatus, int> _counters = [];

    public void OnStatusChanged(int orderId, OrderStatus status)
    {
        _counters[status] = _counters.GetValueOrDefault(status) + 1;
        Console.WriteLine($"[Аналитика] Статус {status} встречается {_counters[status]} раз(а)");
    }
}

/*
 * Вопрос: нужна ли дополнительная безопасность?
 *
 * Да, минимально стоит рассмотреть:
 * 1. Контроль доступа при подписке — не любой объект должен иметь право
 *    вызвать AddObserver(). Решение: принимать токен доступа или ограничить
 *    видимость метода через internal / специальный фасад.
 * 2. Защита от дубликатов — один наблюдатель подписывается дважды.
 *    Решение: хранить в HashSet<IOrderObserver> вместо List.
 * 3. Исключения в наблюдателях — один упавший Observer не должен ломать
 *    уведомление остальных. Решение: try/catch внутри NotifyObservers().
 * 4. Утечки памяти — если наблюдатель забыл отписаться, Order держит
 *    на него ссылку. Решение: WeakReference<IOrderObserver> или явный
 *    вызов RemoveObserver() в Dispose.
 */
