namespace Lab2.Decorator;

public abstract class DeliverySystem
{
    public abstract string MethodName { get; }
    public abstract decimal CalculateCost(decimal orderTotal);
    public abstract string TrackStatus(int orderId);
    public abstract int EstimatedDays { get; }

    public void Describe(int orderId, decimal orderTotal)
    {
        Console.WriteLine($"Способ доставки : {MethodName}");
        Console.WriteLine($"Стоимость       : {CalculateCost(orderTotal):C}");
        Console.WriteLine($"Статус          : {TrackStatus(orderId)}");
        Console.WriteLine($"Срок            : ~{EstimatedDays} дн.");
    }
}

// --- конкретные виды доставки ---
public class CourierDelivery : DeliverySystem
{
    public override string MethodName => "Курьерская доставка";
    public override int EstimatedDays => 3;

    public override decimal CalculateCost(decimal orderTotal)
        => orderTotal > 2000 ? 0 : 199m;

    public override string TrackStatus(int orderId)
        => $"Курьер принял заказ #{orderId}, ожидайте звонка.";
}

public class PostalDelivery : DeliverySystem
{
    public override string MethodName => "Почтовая доставка";
    public override int EstimatedDays => 7;

    public override decimal CalculateCost(decimal orderTotal) => 99m;

    public override string TrackStatus(int orderId)
        => $"Заказ #{orderId} передан в Почту России, трек: RU{orderId:D9}";
}

public class PickupDelivery : DeliverySystem
{
    public override string MethodName => "Самовывоз";
    public override int EstimatedDays => 1;

    public override decimal CalculateCost(decimal orderTotal) => 0m;

    public override string TrackStatus(int orderId)
        => $"Заказ #{orderId} готов к выдаче в пункте.";
}

// --- Декоратор: экспресс-доставка поверх любого базового метода ---
public class ExpressDeliveryDecorator(DeliverySystem inner) : DeliverySystem
{
    private readonly DeliverySystem _inner = inner;
    private const decimal ExpressSurcharge = 500m;

    public override string MethodName => $"Экспресс + {_inner.MethodName}";
    public override int EstimatedDays => 1;

    public override decimal CalculateCost(decimal orderTotal)
        => _inner.CalculateCost(orderTotal) + ExpressSurcharge;

    public override string TrackStatus(int orderId)
        => CallExpressApi(orderId) ?? _inner.TrackStatus(orderId);

    // заглушка внешнего API курьерской службы
    private static string? CallExpressApi(int orderId)
    {
        Console.WriteLine($"  [ExpressAPI] Запрос статуса для #{orderId}...");
        return $"Экспресс-курьер забрал посылку #{orderId}, доставка сегодня до 20:00.";
    }
}
