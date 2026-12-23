using Lab3.Memento;

var cart      = new ShoppingCart();
var caretaker = new Caretaker();

cart.Add("iPhone 15", 99000m);
cart.Add("Чехол", 1500m);
caretaker.Save(cart.Save());

cart.Add("AirPods Pro", 25000m);
caretaker.Save(cart.Save());

cart.Remove("Чехол");
cart.Add("MagSafe зарядка", 4500m);

Console.WriteLine("\n--- Текущая корзина ---");
cart.Print();

Console.WriteLine("\n--- Отмена (undo) ---");
var snap = caretaker.Pop();
if (snap is not null) cart.Restore(snap);
cart.Print();

Console.WriteLine("\n--- Ещё одна отмена ---");
snap = caretaker.Pop();
if (snap is not null) cart.Restore(snap);
cart.Print();

Console.WriteLine("\n--- История пуста ---");
snap = caretaker.Pop();
Console.WriteLine(snap is null ? "Снимков больше нет." : "Снимок найден.");
