using Lab3.Observer;

var order = new Order(202);

var client    = new ClientNotification("Иван");
var manager   = new ManagerNotification("Алексей");
var analytics = new AnalyticsSystem();

order.AddObserver(client);
order.AddObserver(manager);
order.AddObserver(analytics);

Console.WriteLine("--- Заказ оформлен ---");
order.SetStatus(OrderStatus.Processing);

Console.WriteLine("\n--- Передан на склад ---");
order.SetStatus(OrderStatus.Shipped);

// менеджер больше не нужен
order.RemoveObserver(manager);

Console.WriteLine("\n--- Курьер доставил ---");
order.SetStatus(OrderStatus.Delivered);

Console.WriteLine("\n--- Клиент проверил ---");
order.SetStatus(OrderStatus.Verified);
