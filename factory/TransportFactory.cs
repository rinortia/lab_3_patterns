using System;

public interface ITransport
{
    void Deliver();
}

public class Car : ITransport
{
    public void Deliver() => Console.WriteLine("Доставляем на машине");
}

public class Bike : ITransport
{
    public void Deliver() => Console.WriteLine("Доставляем на велосипеде");
}

public class TransportFactory
{
    public ITransport CreateTransport(string type)
    {
        if (type == "car") return new Car();
        if (type == "bike") return new Bike();
        return null;
    }
}
