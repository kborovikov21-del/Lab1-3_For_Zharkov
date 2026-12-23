namespace Lab2.Proxy;

// Интерфейс реального сервиса
public interface IReportService
{
    string GetReport(string name);
}

// «Тяжёлый» реальный сервис (долгая инициализация)
public class ReportService : IReportService
{
    public ReportService()
    {
        Console.WriteLine("[ReportService] Подключение к БД... (имитация задержки)");
        Thread.Sleep(300);
        Console.WriteLine("[ReportService] Готов.");
    }

    public string GetReport(string name)
        => $"Данные отчёта '{name}' от {DateTime.Now:dd.MM.yyyy HH:mm}";
}

// 1. Proxy с ленивой инициализацией — не создаём реальный объект до первого обращения
public class LazyReportProxy : IReportService
{
    private ReportService? _real;
    private ReportService Real => _real ??= new ReportService();

    public string GetReport(string name)
    {
        Console.WriteLine("[LazyProxy] Запрос отчёта...");
        return Real.GetReport(name);
    }
}

// 2. Proxy с контролем доступа — проверяем роль пользователя
public class AccessControlProxy(IReportService inner, string userRole) : IReportService
{
    private readonly IReportService _inner = inner;
    private readonly string _role = userRole;
    private static readonly HashSet<string> _allowed = ["admin", "manager"];

    public string GetReport(string name)
    {
        if (!_allowed.Contains(_role))
        {
            Console.WriteLine($"[AccessProxy] Доступ запрещён для роли '{_role}'.");
            return "";
        }
        Console.WriteLine($"[AccessProxy] Доступ разрешён для '{_role}'.");
        return _inner.GetReport(name);
    }
}

/*
 * Примеры Proxy-библиотек в .NET, которые используются в университетских курсах:
 *
 * 1. Castle DynamicProxy (Castle.Core) — самый распространённый.
 *    Используется в NHibernate для lazy-load сущностей и в Moq/NSubstitute
 *    для создания тест-дублей (mock-объектов).
 *
 * 2. DispatchProxy (System.Reflection) — встроен в .NET. Позволяет на лету
 *    генерировать прокси для любого интерфейса. Часто демонстрируется
 *    на курсах по рефлексии и AOP.
 *
 * 3. Entity Framework Core — использует прокси для lazy loading навигационных
 *    свойств. Подключается через UseProxies() в UseLazyLoadingProxies().
 *
 * 4. WCF ChannelFactory<T> — генерирует прокси для WCF-сервисов.
 *    Классически изучается в курсах по распределённым приложениям.
 */
