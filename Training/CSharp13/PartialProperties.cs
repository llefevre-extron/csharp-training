namespace Training.CSharp13;

public class PartialProperties
{
    public void Example()
    {
        Console.WriteLine(new MyClass().Value);
    }

    partial class MyClass
    {
        public partial int Value { get; }
    }

    partial class MyClass
    {
        // Removing this will cause error above.
        public partial int Value => 42;
    }
}

// - Partial properties split a property’s declaration/implementation across partial type parts.
// - Mark the property as 'partial' and provide partial accessor implementations elsewhere.
// - Useful to generate one part (e.g., source generators) and hand-write another.
// - Must resolve to a complete property (get/set/indexers) at compile time; signatures must match.