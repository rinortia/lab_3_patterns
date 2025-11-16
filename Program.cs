using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Singleton ===");
        var settings1 = GameSettings.GetInstance();
        var settings2 = GameSettings.GetInstance();
        Console.WriteLine($"Один и тот же объект? {settings1 == settings2}");
        
        Console.WriteLine("\n=== Factory Method ===");
        var factory = new TransportFactory();
        var car = factory.CreateTransport("car");
        var bike = factory.CreateTransport("bike");
        car.Deliver();
        bike.Deliver();
        
        Console.WriteLine("\n=== Abstract Factory ===");
        IFurnitureFactory woodenFactory = new WoodenFactory();
        var woodenChair = woodenFactory.CreateChair();
        var woodenTable = woodenFactory.CreateTable();
        woodenChair.SitOn();
        woodenTable.PutOn();
        
        Console.WriteLine("\n=== Builder ===");
        var computer = new ComputerBuilder()
            .SetCPU("Intel i5")
            .SetRAM("8GB")
            .Build();
        computer.Display();
    }
}
