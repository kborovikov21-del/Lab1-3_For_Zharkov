using Lab2.Proxy;

Console.WriteLine("=== Lazy Proxy ===");
IReportService lazy = new LazyReportProxy();
Console.WriteLine("Прокси создан, реальный сервис ещё не запущен.");
Console.WriteLine(lazy.GetReport("Продажи Q1"));
Console.WriteLine(lazy.GetReport("Продажи Q2")); // переинициализации нет

Console.WriteLine("\n=== Access Control Proxy ===");
var real = new ReportService();

IReportService adminProxy = new AccessControlProxy(real, "admin");
Console.WriteLine(adminProxy.GetReport("Прибыль 2025"));

IReportService guestProxy = new AccessControlProxy(real, "guest");
Console.WriteLine(guestProxy.GetReport("Прибыль 2025"));
