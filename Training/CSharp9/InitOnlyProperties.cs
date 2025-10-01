namespace Training.CSharp9;

public class InitOnlyProperties
{
    public void Example()
    {
        var car = new Car { Make = "Tesla", Model = "Model 3" };
        // car.Model = "Other"; // ❌ compile error
        Console.WriteLine($"{car.Make} {car.Model}");
    }
}

class Car
{
    public string Make { get; init; }
    public string Model { get; init; }
}

// Need to define `IsExternalInit` for init to work. This is because this method is not available
// in older .NET versions.
// Alternatively, can use a package to do this:
// - https://www.nuget.org/packages/IsExternalInit/
// - https://www.nuget.org/packages/PolySharp/