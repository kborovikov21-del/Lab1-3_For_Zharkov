using Lab2.Facade;

var gateway = new DataGateway();

gateway.RegisterUser(3, "Пётр Петров");
gateway.PlaceOrder(1, 100, "MacBook Pro 16\"");
gateway.PlaceOrder(3, 101, "iPad Air");
gateway.PrintOrderInfo(100);
gateway.PrintOrderInfo(999);
