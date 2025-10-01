// ReSharper disable ConvertToPrimaryConstructor
namespace Training.CSharp12;

public class PrimaryConstructors
{
    public void Example()
    {
        var p1 = new Person("Alice", 30);
        var p2 = new Person("Bob", 32);
    }

    // Primary constructor (new method)
    private class Person(string name, int age) : BasePerson(name)
    {
        public string Name { get; } = name;
        public int Age { get; } = age;
    }

    // Explicit constructor (old method)
    private class Person2 : BasePerson
    {
        public Person2(string name, int age) : base(name)
        {
            Name = name;
            Age = age;
        }

        public string Name { get; }
        public int Age { get; }
    }

    private abstract class BasePerson(string name);
}

// - Primary constructors declare parameters in the type header: class Person(string name, int age) { ... }.
// - Parameters are in scope throughout the type; use to initialize properties/fields/base class.
// - Can combine parameters with properties using = parameter syntax.
// - Supported for classes, structs, and records; access modifiers/attributes allowed on parameters.
// - When inheriting, parameters are passed straight to the type instead of using the explicit constructor.