using Lab3.State;

var order = new Order(303);
Console.WriteLine($"Статус: {order.GetStatus()}");

order.Process();
Console.WriteLine($"Статус: {order.GetStatus()}");

order.Ship();
Console.WriteLine($"Статус: {order.GetStatus()}");

// нельзя вернуть назад
order.Process();

order.Deliver();
Console.WriteLine($"Статус: {order.GetStatus()}");

// нельзя отменить доставленный
order.Cancel();

Console.WriteLine("\n--- Демонстрация отмены ---");
var order2 = new Order(304);
order2.Process();
order2.Cancel();
Console.WriteLine($"Статус: {order2.GetStatus()}");
order2.Ship(); // заблокировано
