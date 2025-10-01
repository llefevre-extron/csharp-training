#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
namespace Training.CSharp9;

public class InitOnlyProperties
{
    public void Example()
    {
        var car = new Car { Make = "Tesla", Model = "Model 3" };
        // car.Model = "Other"; // ❌ compile error
        Console.WriteLine($"{car.Make} {car.Model}");
    }

    private class Car
    {
        public string Make { get; init; }
        public string Model { get; init; }
    }
}

// - Init-only properties use 'init' accessors: public string Name { get; init; }.
// - Settable only during object initialization
// - Immutable after construction; attempts to set later cause compile-time errors.

// Need to define `IsExternalInit` for init to work. This is because this method is not available
// in older .NET versions.
// Alternatively, can use a package to do this:
// - https://www.nuget.org/packages/IsExternalInit/
// - https://www.nuget.org/packages/PolySharp/