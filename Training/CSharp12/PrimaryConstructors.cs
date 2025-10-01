namespace Training.CSharp12;

public class PrimaryConstructors
{
    public void Example()
    {
        var p = new Person("Alice", 30);
        Console.WriteLine($"{p.Name}, {p.Age}");
    }

    // Primary constructor (new method)
    private class Person(string name, int age)
    {
        public string Name { get; } = name;
        public int Age { get; } = age;
    }

    // Explicit constructor (old method)
    private class Person2
    {
        public Person2(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public string Name { get; }
        public int Age { get; }
    }
}
