namespace Lab3.TemplateMethod;

public class OrderItem(string name, decimal price)
{
    public string Name  { get; } = name;
    public decimal Price { get; } = price;
}

// шаблонный метод
public abstract class OrderProcessing
{
    // неизменяемый алгоритм
    public void ProcessOrder(List<OrderItem> items)
    {
        SelectItems(items);
        ConfirmOrder(items);
        ProcessPayment(items);
        ArrangeDelivery();
    }

    protected virtual void SelectItems(List<OrderItem> items)
    {
        Console.WriteLine("Товары в заказе:");
        foreach (var i in items)
            Console.WriteLine($"  - {i.Name}: {i.Price:C}");
        Console.WriteLine($"  Итого: {items.Sum(i => i.Price):C}");
    }

    protected virtual void ConfirmOrder(List<OrderItem> items)
        => Console.WriteLine("Заказ подтверждён.");

    protected virtual void ProcessPayment(List<OrderItem> items)
        => Console.WriteLine($"Оплата: {items.Sum(i => i.Price):C}");

    // переопределяется в подклассах
    protected abstract void ArrangeDelivery();
}

public class StandardOrderProcessing : OrderProcessing
{
    protected override void ArrangeDelivery()
        => Console.WriteLine("Доставка: стандартная, 3–5 рабочих дней.");
}

public class ExpressOrderProcessing : OrderProcessing
{
    protected override void ArrangeDelivery()
        => Console.WriteLine("Доставка: экспресс, курьер сегодня до 20:00. Доп. стоимость: 500 руб.");
}

/*
 * Вопрос: как добавить заказ с предоплатой?
 *
 * Создаём подкласс PrepaidOrderProcessing и переопределяем ProcessPayment():
 *
 *   public class PrepaidOrderProcessing : OrderProcessing
 *   {
 *       private readonly string _invoiceNumber;
 *
 *       public PrepaidOrderProcessing(string invoiceNumber)
 *           => _invoiceNumber = invoiceNumber;
 *
 *       protected override void ProcessPayment(List<OrderItem> items)
 *       {
 *           Console.WriteLine($"Предоплата по счёту {_invoiceNumber} уже получена.");
 *           Console.WriteLine($"Сумма: {items.Sum(i => i.Price):C} — подтверждено.");
 *       }
 *
 *       protected override void ArrangeDelivery()
 *           => Console.WriteLine("Доставка после зачисления предоплаты.");
 *   }
 *
 * Изменения в коде: только новый класс. Базовый ProcessOrder() не трогается.
 */
