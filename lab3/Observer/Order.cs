namespace Lab3.Observer;

public class Order(int id)
{
    public int Id { get; } = id;
    public OrderStatus Status { get; private set; } = OrderStatus.Placed;

    private readonly List<IOrderObserver> _observers = [];

    public void AddObserver(IOrderObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void RemoveObserver(IOrderObserver observer)
        => _observers.Remove(observer);

    private void NotifyObservers()
    {
        foreach (var obs in _observers)
        {
            try { obs.OnStatusChanged(Id, Status); }
            catch (Exception ex)
            {
                Console.WriteLine($"[Order] Ошибка в наблюдателе {obs.GetType().Name}: {ex.Message}");
            }
        }
    }

    public void SetStatus(OrderStatus newStatus)
    {
        Status = newStatus;
        NotifyObservers();
    }
}
