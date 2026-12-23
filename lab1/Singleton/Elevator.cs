namespace Lab1.Singleton;

public sealed class Elevator
{
    private static Elevator? _instance;
    private static readonly object _lock = new();

    private int _currentFloor = 1;

    private Elevator() { }

    public static Elevator Instance
    {
        get
        {
            if (_instance is null)
                lock (_lock)
                    _instance ??= new Elevator();
            return _instance;
        }
    }

    public int CurrentFloor => _currentFloor;

    public void MoveTo(int floor)
    {
        if (floor == _currentFloor)
        {
            Console.WriteLine($"Лифт уже на {floor} этаже.");
            return;
        }

        var dir = floor > _currentFloor ? "вверх" : "вниз";
        Console.WriteLine($"Лифт едет {dir}: {_currentFloor} → {floor}");
        _currentFloor = floor;
    }
}
