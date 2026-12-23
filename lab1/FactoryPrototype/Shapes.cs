namespace Lab1.FactoryPrototype;

// Prototype
public abstract class Shape : ICloneable
{
    public abstract string Name { get; }
    public abstract int Cells { get; }   // количество клеток

    public abstract Shape Clone();
    object ICloneable.Clone() => Clone();

    public override string ToString() => $"{Name} ({Cells} кл.)";
}

// обычные фигуры
public class Square() : Shape
{
    public override string Name => "Квадрат";
    public override int Cells => 4;
    public override Shape Clone() => new Square();
}

public class LShape() : Shape
{
    public override string Name => "Г-образная";
    public override int Cells => 4;
    public override Shape Clone() => new LShape();
}

public class TShape() : Shape
{
    public override string Name => "Т-образная";
    public override int Cells => 4;
    public override Shape Clone() => new TShape();
}

// супер-фигура: оборачивает обычную и увеличивает кол-во клеток
public class SuperShape(Shape inner, int extraCells = 4) : Shape
{
    private readonly Shape _inner = inner;

    public override string Name => $"Супер-{_inner.Name}";
    public override int Cells => _inner.Cells + extraCells;

    public override Shape Clone() => new SuperShape((Shape)_inner.Clone(), extraCells);
}
