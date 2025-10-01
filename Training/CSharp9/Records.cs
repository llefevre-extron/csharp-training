// ReSharper disable RedundantExplicitPositionalPropertyDeclaration
namespace Training.CSharp9;

public class Records
{
    public void Example()
    {
        var p1 = new Person("Alice", "Smith");
        var p2 = new Person("Alice", "Smith");

        // Value equality
        Console.WriteLine(p1 == p2); // True

        // With-expression cloning
        var p3 = p1 with { LastName = "Jones" };
        Console.WriteLine(p3);
    }

    private record Person(string FirstName, string LastName)
    {
        public string FirstName { get; init; } = FirstName;
        public string LastName { get; init; } = LastName;

        // With records, these are auto-generated
        // public virtual bool Equals(Person? other)
        // {
        //     return other != null &&
        //            FirstName == other.FirstName &&
        //            LastName == other.LastName;
        // }
        //
        // public override int GetHashCode()
        // {
        //     return HashCode.Combine(FirstName, LastName);
        // }
    }
}

// - Records are reference types (record) or value types (record struct) with built-in value equality.
// - Provide concise syntax for immutable data; records are immutable by default.
// - Equality compares contained state (properties/fields) rather than object identity by default.
// - Auto-generate: value-based Equals/GetHashCode, Deconstruct, ToString, and equality operators.
// - Support positional parameters and init-only properties; can be sealed or inherit from other records.