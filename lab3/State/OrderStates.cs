namespace Lab3.State;

// контекст
public class Order
{
    public int Id { get; }
    internal OrderState State { get; set; }

    public Order(int id)
    {
        Id    = id;
        State = new NewOrderState(this);
    }

    public string GetStatus() => State.GetStatus();

    public void Process()  => State.ProcessOrder();
    public void Ship()     => State.Ship();
    public void Deliver()  => State.Deliver();
    public void Cancel()   => State.Cancel();
}

// абстрактное состояние
public abstract class OrderState(Order order)
{
    protected readonly Order _order = order;

    public abstract string GetStatus();
    public abstract void ProcessOrder();
    public abstract void Ship();
    public abstract void Deliver();

    public virtual void Cancel()
    {
        Console.WriteLine($"[Заказ #{_order.Id}] Отменён.");
        _order.State = new CancelledState(_order);
    }

    protected void Reject(string action)
        => Console.WriteLine($"[Заказ #{_order.Id}] Нельзя: {action} в статусе «{GetStatus()}».");
}

public class NewOrderState(Order order) : OrderState(order)
{
    public override string GetStatus() => "Новый";
    public override void ProcessOrder()
    {
        Console.WriteLine($"[Заказ #{_order.Id}] Принят в обработку.");
        _order.State = new ProcessingState(_order);
    }
    public override void Ship()    => Reject("отправить");
    public override void Deliver() => Reject("доставить");
}

public class ProcessingState(Order order) : OrderState(order)
{
    public override string GetStatus() => "В обработке";
    public override void ProcessOrder() => Reject("повторно обработать");
    public override void Ship()
    {
        Console.WriteLine($"[Заказ #{_order.Id}] Передан в службу доставки.");
        _order.State = new ShippedState(_order);
    }
    public override void Deliver() => Reject("доставить минуя отправку");
}

public class ShippedState(Order order) : OrderState(order)
{
    public override string GetStatus() => "Отправлен";
    public override void ProcessOrder() => Reject("вернуть в обработку");
    public override void Ship()         => Reject("отправить повторно");
    public override void Deliver()
    {
        Console.WriteLine($"[Заказ #{_order.Id}] Доставлен получателю.");
        _order.State = new DeliveredState(_order);
    }
}

public class DeliveredState(Order order) : OrderState(order)
{
    public override string GetStatus() => "Доставлен";
    public override void ProcessOrder() => Reject("вернуть в обработку");
    public override void Ship()         => Reject("отправить снова");
    public override void Deliver()      => Reject("доставить повторно");

    /*
     * Вопрос: как обеспечить корректность переходов?
     * Каждое состояние само знает, куда можно перейти — переопределяет
     * только допустимые методы, а остальные вызывают Reject().
     * Из «Доставлен» отменить нельзя (переопределяем Cancel тоже):
     */
    public override void Cancel() => Reject("отменить уже доставленный заказ");
}

public class CancelledState(Order order) : OrderState(order)
{
    public override string GetStatus() => "Отменён";
    public override void ProcessOrder() => Reject("обработать отменённый заказ");
    public override void Ship()         => Reject("отправить отменённый заказ");
    public override void Deliver()      => Reject("доставить отменённый заказ");
    public override void Cancel()       => Reject("отменить повторно");
}
