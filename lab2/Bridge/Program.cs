using Lab2.Bridge;

// легко переключаем реализацию (консоль / файл) без изменения логики
var consoleLogger = new ShopLogger(new ConsoleLogWriter());
consoleLogger.OrderPlaced(1001);
consoleLogger.PaymentFailed(1002, "недостаточно средств");
consoleLogger.StockLow("iPhone 15", 3);

// тот же магазинный логгер, но теперь пишет в файл
var fileLogger = new ShopLogger(new FileLogWriter("/tmp/shop.log"));
fileLogger.OrderPlaced(1003);
fileLogger.StockLow("AirPods Pro", 1);

Console.WriteLine("\n-- Содержимое shop.log --");
Console.WriteLine(File.ReadAllText("/tmp/shop.log"));
