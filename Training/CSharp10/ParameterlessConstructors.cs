namespace Training.CSharp10;

public class ParameterlessConstructors
{
    public void Example()
    {
        var c = new Counter();
        Console.WriteLine(c.Value); // 42
    }

    struct Counter
    {
        public int Value { get; set; } = 10; // field initializer

        public Counter() => Value = 42; // parameterless constructor

        public void Increment() => Value++;
    }
}