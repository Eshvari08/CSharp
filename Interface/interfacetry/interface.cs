
namespace interfacetry;
public interface IVehicle
{
    void start();
    void stop();
}

public class Car :IVehicle
{
    public void start()
    {
        Console.WriteLine("Car started");

    }
    public void stop()
    {
        Console.WriteLine("Car stopped");
    }
}

public class Bike : IVehicle
{
    public void start()
    {
        Console.WriteLine("Bike started");
    
    }
    public void stop()
    {
        Console.WriteLine("Bike stopped");
    }
}