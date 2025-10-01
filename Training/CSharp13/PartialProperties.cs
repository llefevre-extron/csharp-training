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
        public partial int Value => 42;
    }
}