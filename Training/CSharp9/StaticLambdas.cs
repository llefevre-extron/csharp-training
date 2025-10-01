namespace Training.CSharp9;

public class StaticLambdas
{
    public void Example()
    {
        Func<int, int> doubler = static x => x * 2; // no closure capture
        Console.WriteLine(doubler(10));
    }
}