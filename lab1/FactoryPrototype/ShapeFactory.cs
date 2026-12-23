namespace Lab1.FactoryPrototype;

// Factory Method
public abstract class ShapeFactory
{
    public abstract Shape Create();

    // случайный выбор фигуры через конкретные фабрики
    public static Shape CreateRandom(Random? rng = null)
    {
        rng ??= Random.Shared;

        ShapeFactory[] factories =
        [
            new SquareFactory(),
            new LShapeFactory(),
            new TShapeFactory()
        ];

        var factory = factories[rng.Next(factories.Length)];
        var shape = factory.Create();

        // 30% шанс получить супер-фигуру
        if (rng.NextDouble() < 0.3)
            return new SuperShape(shape, rng.Next(2, 8));

        return shape;
    }
}

public class SquareFactory : ShapeFactory
{
    public override Shape Create() => new Square();
}

public class LShapeFactory : ShapeFactory
{
    public override Shape Create() => new LShape();
}

public class TShapeFactory : ShapeFactory
{
    public override Shape Create() => new TShape();
}
