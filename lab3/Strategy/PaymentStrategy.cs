namespace Lab3.Strategy;

public abstract class PaymentStrategy
{
    public abstract void ProcessPayment(decimal amount);
}

public class CreditCardPayment(string cardNumber, string holder) : PaymentStrategy
{
    private readonly string _last4 = cardNumber[^4..];
    private readonly string _holder = holder;

    public override void ProcessPayment(decimal amount)
        => Console.WriteLine($"[CreditCard] Списание {amount:C} с карты *{_last4} ({_holder})");
}

public class PayPalPayment(string email) : PaymentStrategy
{
    private readonly string _email = email;

    public override void ProcessPayment(decimal amount)
        => Console.WriteLine($"[PayPal] Перевод {amount:C} через аккаунт {_email}");
}

public class CashOnDelivery : PaymentStrategy
{
    public override void ProcessPayment(decimal amount)
        => Console.WriteLine($"[Наличные] Оплата {amount:C} при получении заказа");
}

// интеграция с внешним API — здесь только заглушка
public class SberbankOnlinePayment(string phone) : PaymentStrategy
{
    private readonly string _phone = phone;

    public override void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"[СбербанкОнлайн] Запрос к Sberbank API для номера {_phone}...");
        // В реальном коде здесь был бы HTTP-вызов:
        // var client = new SberbankApiClient(apiKey);
        // client.ChargeAsync(phone, amount).GetAwaiter().GetResult();
        Console.WriteLine($"[СбербанкОнлайн] Успешно списано {amount:C}");
    }
}
