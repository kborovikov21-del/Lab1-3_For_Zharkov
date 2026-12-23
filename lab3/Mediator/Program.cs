using Lab3.Mediator;

var client    = new Client("Иван");
var manager   = new Manager("Алексей");
var warehouse = new Warehouse("Склад-1");

var mediator = new OrderMediator();
mediator.Register(client, manager, warehouse);

Console.WriteLine("=== Заказ 1: есть на складе ===");
client.PlaceOrder("iPhone 15");

Console.WriteLine("\n=== Заказ 2: нет на складе ===");
client.PlaceOrder("MacBook Air");
