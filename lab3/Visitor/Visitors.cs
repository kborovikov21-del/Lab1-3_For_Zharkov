namespace Lab3.Visitor;

public interface IVisitor
{
    void VisitProduct(Product product);
    void VisitBox(Box box);
    void VisitDiscount(Product product);
    void VisitTax(Product product);
}

// посетитель по умолчанию — пустые методы, чтобы конкретные не обязаны реализовывать всё
public abstract class BaseVisitor : IVisitor
{
    public virtual void VisitProduct(Product product) { }
    public virtual void VisitBox(Box box) { }
    public virtual void VisitDiscount(Product product) { }
    public virtual void VisitTax(Product product) { }
}

// расчёт стоимости доставки
public class DeliveryCostCalculator : BaseVisitor
{
    private const double RatePerKg      = 150.0;  // руб/кг
    private const double BoxSurcharge   = 200.0;  // упаковка коробки

    public decimal TotalDelivery { get; private set; }

    public override void VisitProduct(Product product)
    {
        var cost = (decimal)(product.WeightKg * RatePerKg);
        TotalDelivery += cost;
        Console.WriteLine($"  [Доставка] {product.Name}: {cost:C} ({product.WeightKg} кг)");
    }

    public override void VisitBox(Box box)
    {
        TotalDelivery += (decimal)BoxSurcharge;
        Console.WriteLine($"  [Доставка] Упаковка «{box.Name}»: {BoxSurcharge:C}");
    }
}

// расчёт налогов (НДС 20%)
public class TaxCalculator : BaseVisitor
{
    private const decimal VatRate = 0.20m;

    public decimal TotalTax { get; private set; }

    public override void VisitProduct(Product product)
    {
        var tax = product.Price * VatRate;
        TotalTax += tax;
        Console.WriteLine($"  [Налог] {product.Name}: НДС {tax:C} ({VatRate:P0} от {product.Price:C})");
    }

    public override void VisitBox(Box box)
        => Console.WriteLine($"  [Налог] Коробка «{box.Name}» — налог не облагается");
}

// расчёт скидок — пример расширения без изменения существующих посетителей
public class DiscountCalculator : BaseVisitor
{
    private readonly decimal _discountRate;
    public decimal TotalDiscount { get; private set; }

    public DiscountCalculator(decimal discountRate) => _discountRate = discountRate;

    public override void VisitProduct(Product product)
    {
        var discount = product.Price * _discountRate;
        TotalDiscount += discount;
        Console.WriteLine($"  [Скидка] {product.Name}: -{discount:C} ({_discountRate:P0})");
    }

    public override void VisitDiscount(Product product)
        => VisitProduct(product);
}

/*
 * Вопрос: как добавить новый тип расчёта (скидки)?
 *
 * Добавляем новый класс DiscountCalculator (см. выше).
 * Изменения в существующем коде: ноль.
 * Product/Box и другие посетители не трогаются.
 *
 * Это главное преимущество Visitor: новые операции добавляются без
 * модификации иерархии элементов. Платим за это тем, что добавление
 * нового типа элемента (например, Pallet) требует изменения всех
 * существующих посетителей.
 */
