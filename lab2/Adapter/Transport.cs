namespace Lab2.Adapter;

public interface IRoad
{
    string SurfaceType { get; }
}

public class PavedRoad : IRoad { public string SurfaceType => "асфальт"; }
public class DirtRoad : IRoad { public string SurfaceType => "грунт"; }

public interface ITransport
{
    void Go(IRoad road);
}

public class Car : ITransport
{
    public void Go(IRoad road)
        => Console.WriteLine($"Машина едет по дороге ({road.SurfaceType}).");
}

// Несовместимый класс — не реализует ITransport
public class Donkey
{
    public string Name { get; } = "Осёл";
    public void Eat() => Console.WriteLine($"{Name} жуёт сено...");
    public void Walk(string surface) => Console.WriteLine($"{Name} идёт по {surface}.");
}

// Адаптер: делает из Donkey транспорт через «седло»
public class Saddle(Donkey donkey) : ITransport
{
    private readonly Donkey _donkey = donkey;

    public void Go(IRoad road)
    {
        Console.Write("Седло оседлало осла. ");
        _donkey.Walk(road.SurfaceType);
    }
}

/*
 * Насколько адекватно задача притянута к паттерну Adapter?
 *
 * Формально — да, Adapter. Donkey не реализует ITransport, Saddle
 * оборачивает его и приводит к нужному интерфейсу.
 *
 * Семантически — притянуто: «седло» — это скорее Equipment/Accessory,
 * а не адаптер в программном смысле. Adapter обычно нужен, когда нельзя
 * изменить существующий класс (сторонняя библиотека, legacy-код).
 * Здесь оба класса написаны с нуля, поэтому можно было просто добавить
 * ITransport прямо в Donkey. Пример искусственный, но учебно показателен.
 */
