namespace Lab1.Singleton;

public class Room(string name)
{
    public string Name { get; } = name;
}

public class Floor(int number, IEnumerable<Room> rooms)
{
    public int Number { get; } = number;
    public IReadOnlyList<Room> Rooms { get; } = rooms.ToList();
    // у каждого этажа доступ к единственному лифту
    public Elevator Elevator => Elevator.Instance;
}

public sealed class Building
{
    private static Building? _instance;
    private static readonly object _lock = new();

    public string Address { get; }
    public IReadOnlyList<Floor> Floors { get; }

    private Building(string address, IEnumerable<Floor> floors)
    {
        Address = address;
        Floors = floors.ToList();
    }

    public static Building Instance => _instance
        ?? throw new InvalidOperationException("Здание не инициализировано. Вызовите Initialize сначала.");

    public static Building Initialize(string address, IEnumerable<Floor> floors)
    {
        if (_instance is null)
            lock (_lock)
                _instance ??= new Building(address, floors);
        return _instance;
    }
}
