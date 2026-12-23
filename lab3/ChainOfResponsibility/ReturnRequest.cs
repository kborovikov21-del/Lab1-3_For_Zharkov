namespace Lab3.ChainOfResponsibility;

public enum ReturnReason { Defective, WrongItem, ChangedMind, Fraud }

public class ReturnRequest(int orderId, decimal amount, ReturnReason reason)
{
    public int OrderId       { get; } = orderId;
    public decimal Amount    { get; } = amount;
    public ReturnReason Reason { get; } = reason;

    public override string ToString()
        => $"Возврат #{OrderId} | {Amount:C} | Причина: {Reason}";
}

public abstract class Handler
{
    private Handler? _next;

    public Handler SetNext(Handler next)
    {
        _next = next;
        return next;        // цепочка через fluent: a.SetNext(b).SetNext(c)
    }

    public virtual void HandleRequest(ReturnRequest request)
    {
        if (_next is not null)
            _next.HandleRequest(request);
        else
        {
            /*
             * Вопрос: что делать, если запрос никто не обработал?
             *
             * Вариант 1 (здесь): последний обработчик в цепи выводит сообщение
             *   и логирует необработанный запрос.
             * Вариант 2: бросать исключение UnhandledRequestException.
             * Вариант 3: добавить «мусорный» обработчик FallbackHandler в конец
             *   цепи — он всегда обрабатывает любой запрос как «отказ».
             *
             * Здесь FallbackHandler добавлен явно в Program.cs.
             */
            Console.WriteLine($"[!] Запрос не обработан ни одним звеном: {request}");
        }
    }
}

// менеджер: небольшие суммы, стандартные причины
public class ManagerHandler : Handler
{
    private const decimal Limit = 5000m;

    public override void HandleRequest(ReturnRequest request)
    {
        if (request.Amount <= Limit && request.Reason != ReturnReason.Fraud)
        {
            Console.WriteLine($"[Менеджер] Одобрен возврат #{request.OrderId} на {request.Amount:C}");
            return;
        }
        Console.WriteLine($"[Менеджер] Не могу одобрить, передаю выше.");
        base.HandleRequest(request);
    }
}

// руководитель: суммы до 50 000, не мошенничество
public class SupervisorHandler : Handler
{
    private const decimal Limit = 50_000m;

    public override void HandleRequest(ReturnRequest request)
    {
        if (request.Amount <= Limit && request.Reason != ReturnReason.Fraud)
        {
            Console.WriteLine($"[Руководитель] Одобрен возврат #{request.OrderId} на {request.Amount:C}");
            return;
        }
        Console.WriteLine($"[Руководитель] Не могу одобрить, передаю в поддержку.");
        base.HandleRequest(request);
    }
}

// служба поддержки: любые суммы, но мошенничество — в безопасность
public class SupportHandler : Handler
{
    public override void HandleRequest(ReturnRequest request)
    {
        if (request.Reason == ReturnReason.Fraud)
        {
            Console.WriteLine($"[Поддержка] Подозрение на мошенничество #{request.OrderId}. Передаём в службу безопасности.");
            return;
        }
        Console.WriteLine($"[Поддержка] Одобрен возврат #{request.OrderId} на {request.Amount:C} (нестандартный случай)");
    }
}

// fallback — если цепочка не настроена до конца
public class FallbackHandler : Handler
{
    public override void HandleRequest(ReturnRequest request)
        => Console.WriteLine($"[Fallback] Запрос #{request.OrderId} отклонён: не нашли ответственного.");
}
