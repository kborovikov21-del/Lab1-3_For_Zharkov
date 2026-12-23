using Lab3.Visitor;

var laptop  = new Product("Ноутбук Dell", 110000m, 2.1);
var mouse   = new Product("Мышь Logitech", 2500m, 0.15);
var charger = new Product("Зарядка USB-C", 1800m, 0.2);

var innerBox = new Box("Малая коробка");
innerBox.Add(mouse);
innerBox.Add(charger);

var outerBox = new Box("Большая коробка");
outerBox.Add(laptop);
outerBox.Add(innerBox);

Console.WriteLine("=== Расчёт доставки ===");
var delivery = new DeliveryCostCalculator();
outerBox.Accept(delivery);
Console.WriteLine($"Итого доставка: {delivery.TotalDelivery:C}");

Console.WriteLine("\n=== Расчёт налогов ===");
var tax = new TaxCalculator();
outerBox.Accept(tax);
Console.WriteLine($"Итого НДС: {tax.TotalTax:C}");

Console.WriteLine("\n=== Расчёт скидки 10% ===");
var discount = new DiscountCalculator(0.10m);
outerBox.Accept(discount);
Console.WriteLine($"Итого скидка: {discount.TotalDiscount:C}");
