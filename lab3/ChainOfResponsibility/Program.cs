using Lab3.ChainOfResponsibility;

// сборка цепочки
var manager    = new ManagerHandler();
var supervisor = new SupervisorHandler();
var support    = new SupportHandler();
var fallback   = new FallbackHandler();

manager.SetNext(supervisor).SetNext(support).SetNext(fallback);

var requests = new[]
{
    new ReturnRequest(1, 1500m,   ReturnReason.WrongItem),    // менеджер
    new ReturnRequest(2, 12000m,  ReturnReason.Defective),    // руководитель
    new ReturnRequest(3, 75000m,  ReturnReason.ChangedMind),  // поддержка
    new ReturnRequest(4, 3000m,   ReturnReason.Fraud),        // поддержка → безопасность
};

foreach (var req in requests)
{
    Console.WriteLine($"\n--- {req} ---");
    manager.HandleRequest(req);
}
