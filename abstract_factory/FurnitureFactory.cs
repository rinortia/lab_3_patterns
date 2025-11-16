using System;

public interface IChair
{
    void SitOn();
}

public interface ITable
{
    void PutOn();
}

public class WoodenChair : IChair
{
    public void SitOn() => Console.WriteLine("Сидим на деревянном стуле");
}

public class WoodenTable : ITable
{
    public void PutOn() => Console.WriteLine("Ставим на деревянный стол");
}

public class MetalChair : IChair
{
    public void SitOn() => Console.WriteLine("Сидим на металлическом стуле");
}

public class MetalTable : ITable
{
    public void PutOn() => Console.WriteLine("Ставим на металлический стол");
}

public interface IFurnitureFactory
{
    IChair CreateChair();
    ITable CreateTable();
}

public class WoodenFactory : IFurnitureFactory
{
    public IChair CreateChair() => new WoodenChair();
    public ITable CreateTable() => new WoodenTable();
}

public class MetalFactory : IFurnitureFactory
{
    public IChair CreateChair() => new MetalChair();
    public ITable CreateTable() => new MetalTable();
}
