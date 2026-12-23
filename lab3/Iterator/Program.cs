using Lab3.Iterator;

var products = new List<Product>
{
    new("iPhone 15",    "Телефоны",    99000m, 95),
    new("Galaxy S24",   "Телефоны",    89000m, 88),
    new("MacBook Air",  "Ноутбуки",   120000m, 90),
    new("Dell XPS 13",  "Ноутбуки",   110000m, 75),
    new("AirPods Pro",  "Аксессуары",  25000m, 92),
    new("USB-хаб",      "Аксессуары",   1500m, 60),
};

var catalog = new Catalog(products);

Console.WriteLine("=== По категории «Телефоны» ===");
catalog.SetIterator(new CategoryIterator(products, "Телефоны"));
catalog.PrintAll();

Console.WriteLine("\n=== По категории «Планшеты» (пусто) ===");
catalog.SetIterator(new CategoryIterator(products, "Планшеты"));
catalog.PrintAll();

Console.WriteLine("\n=== По цене (дешевле → дороже) ===");
catalog.SetIterator(new PriceIterator(products));
catalog.PrintAll();

Console.WriteLine("\n=== По популярности, первые 3 ===");
var popIter = new PopularityIterator(products);
var top3 = popIter.GetNext(3);
top3.ForEach(p => Console.WriteLine("  " + p));
