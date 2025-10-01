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
    }
}