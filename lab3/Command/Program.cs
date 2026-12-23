using Lab3.Command;

var lift    = new Lift();
var control = new LiftControl(lift);

control.Execute(new CloseDoorCommand(lift));
control.Execute(new MoveUpCommand(lift));
control.Execute(new MoveUpCommand(lift));
control.Execute(new MoveUpCommand(lift));
control.Execute(new OpenDoorCommand(lift));

Console.WriteLine($"\nЛифт на этаже: {lift.Floor}");
control.PrintHistory();

Console.WriteLine("\n--- Отменяем 2 последних ---");
control.Undo(2);
Console.WriteLine($"Лифт на этаже: {lift.Floor}");
