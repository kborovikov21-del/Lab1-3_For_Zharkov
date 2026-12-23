/*
 * Как добавить новый метод оплаты (например, криптовалюту):
 *
 * 1. Создать новый класс, наследующий PaymentStrategy:
 *
 *    public class CryptoPayment(string walletAddress) : PaymentStrategy
 *    {
 *        public override void ProcessPayment(decimal amount)
 *        {
 *            // конвертация в BTC/ETH по курсу + вызов API кошелька
 *            Console.WriteLine($"[Crypto] Оплата {amount:C} на кошелёк {walletAddress}");
 *        }
 *    }
 *
 * 2. Нигде больше ничего менять не нужно — ни Order, ни другие стратегии.
 *    Это и есть смысл паттерна: код открыт для расширения, закрыт для изменений (OCP).
 *
 * 3. Использование:
 *    order.SetPaymentStrategy(new CryptoPayment("0xABCD1234..."));
 *    order.Pay();
 */

using Lab3.Strategy;

var order = new Order(101, 4990m);

order.SetPaymentStrategy(new CreditCardPayment("4276123456789012", "Ivan Petrov"));
order.Pay();

Console.WriteLine();
order.SetPaymentStrategy(new PayPalPayment("ivan@example.com"));
order.Pay();

Console.WriteLine();
order.SetPaymentStrategy(new CashOnDelivery());
order.Pay();

Console.WriteLine();
order.SetPaymentStrategy(new SberbankOnlinePayment("+79001234567"));
order.Pay();
