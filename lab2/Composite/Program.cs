using Lab2.Composite;

var book = new Product("Книга C# in Depth", 29.99m);
var pen = new Product("Ручка", 1.50m);
var notebook = new Product("Блокнот", 4.99m);
var usb = new Product("USB-хаб", 15.00m);

var smallBox = new Box("Маленькая коробка");
smallBox.Add(pen);
smallBox.Add(notebook);

var bigBox = new Box("Большая коробка");
bigBox.Add(book);
bigBox.Add(usb);
bigBox.Add(smallBox);

var order = new Order("2025-001");
order.Add(bigBox);
order.Add(new Product("Наушники", 49.99m));

order.Print();
