using Lab2.Adapter;

IRoad road = new PavedRoad();

ITransport car = new Car();
car.Go(road);

var donkey = new Donkey();
donkey.Eat();

// Сам осёл не может ехать по дороге — нужен адаптер
ITransport saddledDonkey = new Saddle(donkey);
saddledDonkey.Go(road);
saddledDonkey.Go(new DirtRoad());
