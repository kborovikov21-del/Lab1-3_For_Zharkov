using Lab1.FactoryPrototype;

var rng = new Random(42);

Console.WriteLine("=== Случайные фигуры ===");
var shapes = Enumerable.Range(0, 8).Select(_ => ShapeFactory.CreateRandom(rng)).ToList();
foreach (var s in shapes)
    Console.WriteLine(s);

// клонируем первую фигуру
Console.WriteLine("\n=== Клонирование ===");
var original = shapes[0];
var copy = original.Clone();
Console.WriteLine($"Оригинал : {original} | {original.GetType().Name}");
Console.WriteLine($"Копия    : {copy} | {copy.GetType().Name}");
Console.WriteLine($"Это один объект? {ReferenceEquals(original, copy)}");
