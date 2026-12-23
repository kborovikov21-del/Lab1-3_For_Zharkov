namespace Lab3.Memento;

public record CartItem(string Name, decimal Price, int Qty);

// снимок состояния
public class CartMemento(List<CartItem> items)
{
    // глубокая копия, чтобы изменения корзины не влияли на снимок
    public IReadOnlyList<CartItem> Items { get; } = items.ToList();
    public DateTime SavedAt { get; } = DateTime.Now;
}

public class ShoppingCart
{
    private readonly List<CartItem> _items = [];

    public IReadOnlyList<CartItem> Items => _items;

    public void Add(string name, decimal price, int qty = 1)
    {
        var existing = _items.FirstOrDefault(i => i.Name == name);
        if (existing is not null)
        {
            _items.Remove(existing);
            _items.Add(existing with { Qty = existing.Qty + qty });
        }
        else
        {
            _items.Add(new CartItem(name, price, qty));
        }
        Console.WriteLine($"[Корзина] Добавлено: {name} x{qty}");
    }

    public void Remove(string name)
    {
        var item = _items.FirstOrDefault(i => i.Name == name);
        if (item is null) { Console.WriteLine($"[Корзина] «{name}» не найден."); return; }
        _items.Remove(item);
        Console.WriteLine($"[Корзина] Удалено: {name}");
    }

    public decimal Total() => _items.Sum(i => i.Price * i.Qty);

    public CartMemento Save() => new(_items);

    public void Restore(CartMemento memento)
    {
        _items.Clear();
        _items.AddRange(memento.Items);
        Console.WriteLine($"[Корзина] Восстановлено состояние от {memento.SavedAt:HH:mm:ss}");
    }

    public void Print()
    {
        if (_items.Count == 0) { Console.WriteLine("  (корзина пуста)"); return; }
        foreach (var i in _items)
            Console.WriteLine($"  {i.Name} x{i.Qty} = {i.Price * i.Qty:C}");
        Console.WriteLine($"  Итого: {Total():C}");
    }
}

// хранитель снимков
public class Caretaker(int maxHistory = 10)
{
    private readonly Stack<CartMemento> _history = new();
    private readonly int _maxHistory = maxHistory;

    public void Save(CartMemento memento)
    {
        if (_history.Count >= _maxHistory)
        {
            // ограничиваем глубину истории — убираем самый старый снимок
            var temp = _history.ToList();
            temp.RemoveAt(temp.Count - 1);
            _history.Clear();
            foreach (var m in Enumerable.Reverse(temp)) _history.Push(m);
        }
        _history.Push(memento);
        Console.WriteLine($"[Caretaker] Снимок сохранён. В истории: {_history.Count}");
    }

    public CartMemento? Pop()
    {
        if (_history.Count == 0) return null;
        return _history.Pop();
    }

    public int HistoryDepth => _history.Count;
}

/*
 * Вопрос: хранение нескольких точек сохранения?
 * Caretaker использует Stack<CartMemento>. Каждый вызов Save() кладёт снимок.
 * Undo() делает Pop() и передаёт снимок в Restore().
 *
 * Ограничения:
 * 1. Память — при больших корзинах и частых сохранениях стек занимает много RAM.
 *    Решение: maxHistory ограничивает глубину (здесь 10 по умолчанию).
 * 2. Нельзя «повторить» отменённое (redo) без отдельного стека redo.
 * 3. Снимки не персистентны — при перезапуске приложения история теряется.
 *    Решение: сериализовать CartMemento в БД или файл.
 */
