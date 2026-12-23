using Lab2.Decorator;

int orderId = 5050;
decimal orderTotal = 1500m;

DeliverySystem[] methods =
[
    new CourierDelivery(),
    new PostalDelivery(),
    new PickupDelivery(),
    new ExpressDeliveryDecorator(new CourierDelivery()),
    new ExpressDeliveryDecorator(new PostalDelivery()),
];

foreach (var method in methods)
{
    Console.WriteLine(new string('-', 45));
    method.Describe(orderId, orderTotal);
    Console.WriteLine();
}
