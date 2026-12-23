using Lab3.TemplateMethod;

var items = new List<OrderItem>
{
    new("Ноутбук Dell", 85000m),
    new("Мышь Logitech", 2500m),
};

Console.WriteLine("=== Стандартный заказ ===");
new StandardOrderProcessing().ProcessOrder(items);

Console.WriteLine("\n=== Экспресс-заказ ===");
new ExpressOrderProcessing().ProcessOrder(items);
