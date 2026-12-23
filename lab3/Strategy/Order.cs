namespace Lab3.Strategy;

public class Order(int id, decimal total)
{
    public int Id { get; } = id;
    public decimal Total { get; } = total;

    private PaymentStrategy? _payment;

    public void SetPaymentStrategy(PaymentStrategy strategy)
        => _payment = strategy;

    public void Pay()
    {
        if (_payment is null)
            throw new InvalidOperationException("Метод оплаты не выбран.");

        Console.WriteLine($"Заказ #{Id} на сумму {Total:C}:");
        _payment.ProcessPayment(Total);
    }
}
