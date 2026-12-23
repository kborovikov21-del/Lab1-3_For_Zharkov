using Lab1.Singleton;

var floors = Enumerable.Range(1, 5).Select(i => new Floor(i,
[
    new Room($"Офис {i}A"),
    new Room($"Офис {i}B"),
]));

var building = Building.Initialize("ул. Ленина, 42", floors);

Console.WriteLine($"Здание: {building.Address}, этажей: {building.Floors.Count}");

var elevator = Elevator.Instance;
Console.WriteLine($"Лифт стартует на этаже: {elevator.CurrentFloor}");

elevator.MoveTo(3);
elevator.MoveTo(5);
elevator.MoveTo(5);
elevator.MoveTo(2);

// Убедимся, что синглтоны одинаковые
var e2 = Elevator.Instance;
Console.WriteLine($"\nОдин и тот же лифт? {ReferenceEquals(elevator, e2)}");

var b2 = Building.Initialize("другой адрес", []);
Console.WriteLine($"Одно и то же здание? {ReferenceEquals(building, b2)}");
Console.WriteLine($"Адрес остался: {b2.Address}");
