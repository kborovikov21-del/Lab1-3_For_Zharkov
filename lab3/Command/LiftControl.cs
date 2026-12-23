namespace Lab3.Command;

public class CommandHistory
{
    private readonly List<Command> _history = [];

    public void SaveCommand(Command command) => _history.Add(command);

    public Command GetCommand(int index) => _history[index];

    public void ClearHistory() => _history.Clear();

    public int Count => _history.Count;

    public Command? PopLast()
    {
        if (_history.Count == 0) return null;
        var last = _history[^1];
        _history.RemoveAt(_history.Count - 1);
        return last;
    }

    public void Print()
    {
        Console.WriteLine($"История команд ({_history.Count}):");
        for (int i = 0; i < _history.Count; i++)
            Console.WriteLine($"  [{i}] {_history[i].GetType().Name}");
    }
}

public class LiftControl(Lift lift)
{
    private readonly Lift _lift = lift;
    private readonly CommandHistory _history = new();

    public void Execute(Command cmd)
    {
        cmd.Execute();
        _history.SaveCommand(cmd);
    }

    // отмена одной последней команды
    public void Undo()
    {
        var cmd = _history.PopLast();
        if (cmd is null) { Console.WriteLine("[Control] История пуста."); return; }
        Console.Write("[Undo] ");
        cmd.Undo();
    }

    // отмена нескольких команд подряд
    public void Undo(int count)
    {
        for (int i = 0; i < count; i++) Undo();
    }

    public void PrintHistory() => _history.Print();
}

/*
 * Вопрос: как отменить несколько команд?
 *   Реализовано через Undo(int count) — вызывает Undo() нужное число раз.
 *   Каждый PopLast() снимает команду со стека и вызывает её Undo().
 *
 * Ограничения системы:
 * 1. Физическая невозможность отмены — если лифт уже на 1 этаже, MoveDown.Undo()
 *    вызовет MoveUp, что даёт неверный результат. Нужна валидация состояния.
 * 2. Команды не атомарны — если OpenDoor + MoveUp выполнялись вместе,
 *    раздельная отмена может оставить систему в некорректном состоянии.
 *    Решение: MacroCommand, группирующий команды в одну транзакцию.
 * 3. Глубина отмены — история растёт неограниченно. Стоит добавить MaxSize.
 */
