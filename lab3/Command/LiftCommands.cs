namespace Lab3.Command;

// receiver
public class Lift
{
    public int Floor { get; private set; } = 1;
    public bool DoorOpen { get; private set; } = false;

    public void MoveUp()
    {
        Floor++;
        Console.WriteLine($"[Лифт] Поднялся → этаж {Floor}");
    }

    public void MoveDown()
    {
        if (Floor <= 1) { Console.WriteLine("[Лифт] Уже на первом этаже."); return; }
        Floor--;
        Console.WriteLine($"[Лифт] Опустился → этаж {Floor}");
    }

    public void OpenDoor()
    {
        DoorOpen = true;
        Console.WriteLine("[Лифт] Двери открыты");
    }

    public void CloseDoor()
    {
        DoorOpen = false;
        Console.WriteLine("[Лифт] Двери закрыты");
    }
}

// абстрактная команда
public abstract class Command
{
    public abstract void Execute();
    public abstract void Undo();
}

public class MoveUpCommand(Lift lift) : Command
{
    public override void Execute() => lift.MoveUp();
    public override void Undo()    => lift.MoveDown();
}

public class MoveDownCommand(Lift lift) : Command
{
    public override void Execute() => lift.MoveDown();
    public override void Undo()    => lift.MoveUp();
}

public class OpenDoorCommand(Lift lift) : Command
{
    public override void Execute() => lift.OpenDoor();
    public override void Undo()    => lift.CloseDoor();
}

public class CloseDoorCommand(Lift lift) : Command
{
    public override void Execute() => lift.CloseDoor();
    public override void Undo()    => lift.OpenDoor();
}
