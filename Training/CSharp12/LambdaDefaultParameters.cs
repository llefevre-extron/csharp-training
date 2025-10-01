namespace Training.CSharp12;

public class LambdaDefaultParameters
{
    public void Example()
    {
        var greet = (string name = "World") => Console.WriteLine($"Hello, {name}!");
        greet();       // Hello, World!
        greet("Alice"); // Hello, Alice!
    }
}