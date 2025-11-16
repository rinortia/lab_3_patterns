using System;

public class Computer
{
    public string CPU { get; set; }
    public string RAM { get; set; }
    
    public void Display()
    {
        Console.WriteLine($"Компьютер: {CPU}, {RAM}");
    }
}

public class ComputerBuilder
{
    private Computer _computer = new Computer();
    
    public ComputerBuilder SetCPU(string cpu)
    {
        _computer.CPU = cpu;
        return this;
    }
    
    public ComputerBuilder SetRAM(string ram)
    {
        _computer.RAM = ram;
        return this;
    }
    
    public Computer Build()
    {
        return _computer;
    }
}
