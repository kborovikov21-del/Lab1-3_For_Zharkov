namespace Lab2.Bridge;

// Implementor
public interface ILogWriter
{
    void Write(string level, string message);
}

public class ConsoleLogWriter : ILogWriter
{
    public void Write(string level, string message)
        => Console.WriteLine($"[{level.ToUpper()}] {DateTime.Now:HH:mm:ss} | {message}");
}

public class FileLogWriter(string path) : ILogWriter
{
    private readonly string _path = path;

    public void Write(string level, string message)
        => File.AppendAllText(_path, $"[{level}] {DateTime.Now:O} | {message}{Environment.NewLine}");
}

// Abstraction
public abstract class Logger(ILogWriter writer)
{
    protected readonly ILogWriter Writer = writer;

    public abstract void Info(string msg);
    public abstract void Warn(string msg);
    public abstract void Error(string msg);
}

// Refined abstraction — логгер интернет-магазина
public class ShopLogger(ILogWriter writer) : Logger(writer)
{
    public override void Info(string msg) => Writer.Write("info", msg);
    public override void Warn(string msg) => Writer.Write("warn", $"⚠ {msg}");
    public override void Error(string msg) => Writer.Write("error", $"✖ {msg}");

    public void OrderPlaced(int orderId)
        => Info($"Заказ #{orderId} оформлен.");

    public void PaymentFailed(int orderId, string reason)
        => Error($"Оплата заказа #{orderId} не прошла: {reason}");

    public void StockLow(string product, int qty)
        => Warn($"Товар '{product}' заканчивается, осталось: {qty} шт.");
}
